using System.ComponentModel.DataAnnotations;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

public record LoginRequest([Required, MaxLength(50)] string Account, [Required, MaxLength(100)] string Password);

public record ProfileRequest([MaxLength(45)] string? Name, [Required, EmailAddress] string Email);

/// <summary>前台的登入與個人資料，會員與藝術家共用；後台只有藝術家能登入（Areas/Admin）</summary>
[Route("api/account")]
[ApiController]
[Authorize(AuthenticationSchemes = SiteTokens.Scheme)]
[ResponseCache(NoStore = true)]
public partial class SiteAccountController(
    ChineseArtworkContext context, SiteTokens tokens, IPasswordService passwords, IImageService images,
    AttemptLimiter limiter, EmailVerification verification, GoogleSignIn google, Mailer mailer) : ControllerBase
{
    /// <summary>同一個帳號連續輸錯這麼多次，就要等一段時間，避免有人不停猜密碼</summary>
    private const int MaxFailures = 10;
    private static readonly TimeSpan FailureWindow = TimeSpan.FromMinutes(10);

    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var (account, problem) = await FindAsync(request);
        if (account == null) return problem!;
        if (account is Member { MemVerificationStatus: not 1 } member)
            return StatusCode(StatusCodes.Status403Forbidden, new { Message = "請先完成信箱驗證", NeedsVerification = true, Email = member.MemEmail });
        return SignedIn(account);
    }

    private OkObjectResult SignedIn(ISiteAccount account) => Ok(new { Token = tokens.Issue(account), Profile = ProfileOf(account) });

    private static string LoginKey(string account) => "login:" + account.ToLowerInvariant();

    /// <summary>以帳號密碼找出沒有停用的帳號；會員可能還沒驗證信箱</summary>
    private async Task<(ISiteAccount? Account, IActionResult? Problem)> FindAsync(LoginRequest request)
    {
        var name = request.Account.Trim();
        var key = LoginKey(name);
        if (!limiter.TryTake(key, MaxFailures, FailureWindow)) return (null, Fail(StatusCodes.Status429TooManyRequests, "輸入錯誤太多次，請 10 分鐘後再試"));

        ISiteAccount?[] candidates =
        [
            await context.Artists.FirstOrDefaultAsync(a => a.ArtAccount == name && a.ArtStatus == 1),
            await context.Members.FirstOrDefaultAsync(m => m.MemAccount == name && m.MemStatus == 1)
        ];
        var account = candidates.FirstOrDefault(c => c != null && passwords.VerifyPassword(c.Password, request.Password));
        if (account == null) return (null, Fail(StatusCodes.Status401Unauthorized, "帳號或密碼錯誤"));

        limiter.Reset(key);
        if (!account.Password.Contains(':')) // 早期的資料是明文，登入時改存雜湊
        {
            account.Password = passwords.HashPassword(request.Password);
            await context.SaveChangesAsync();
        }
        return (account, null);
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        await SiteTokens.FindAsync(context, User) is { } me ? Ok(ProfileOf(me)) : Unauthorized();

    [HttpPut]
    public async Task<IActionResult> Update(ProfileRequest request)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        var maxEmail = context.Model.FindEntityType(me.GetType())!.FindProperty(me is Artist ? nameof(Artist.ArtEmail) : nameof(Member.MemEmail))!.GetMaxLength();
        if (request.Email.Length > maxEmail) return Fail(StatusCodes.Status400BadRequest, $"電子郵件最多 {maxEmail} 個字");
        if (me.CanRename)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) return Fail(StatusCodes.Status400BadRequest, "請輸入姓名");
            me.Name = request.Name.Trim();
        }
        if (me is Member member && await context.Members.AnyAsync(m => m.MemEmail == request.Email && m.MemId != member.MemId))
            return Fail(StatusCodes.Status409Conflict, "這個電子郵件已經有人使用");
        if (me is Member { MemVerificationCode: not null } changed && changed.MemEmail != request.Email)
            changed.MemVerificationCode = null; // 重設密碼的驗證碼寄到舊信箱，換了信箱就作廢
        me.Email = request.Email;
        await context.SaveChangesAsync();
        return Ok(ProfileOf(me));
    }

    [HttpPut("images/{slot}")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(string slot, IFormFile file)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        if (!Slots.TryGetValue(slot, out var image)) return NotFound();
        if (await images.FindProblemAsync(file) is { } problem) return Fail(StatusCodes.Status400BadRequest, problem);
        return await ReplaceAsync(me, image, await images.StoreResizedAsync(file, Folder));
    }

    [HttpDelete("images/{slot}")]
    public async Task<IActionResult> RemoveImage(string slot)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        return Slots.TryGetValue(slot, out var image) ? await ReplaceAsync(me, image, null) : NotFound();
    }

    /// <summary>前台上傳的圖片放在這個資料夾，檔名是亂數，猜不到別人的</summary>
    private const string Folder = "account";

    private static readonly Dictionary<string, (Func<ISiteAccount, string?> Get, Action<ISiteAccount, string?> Set)> Slots = new()
    {
        ["avatar"] = (a => a.Avatar, (a, path) => a.Avatar = path),
        ["opening"] = (a => a.OpeningSeal, (a, path) => a.OpeningSeal = path),
        ["corner"] = (a => a.CornerSeal, (a, path) => a.CornerSeal = path),
        ["studio"] = (a => a.StudioSeal, (a, path) => a.StudioSeal = path),
        ["name"] = (a => a.NameSeal, (a, path) => a.NameSeal = path),
    };

    private async Task<IActionResult> ReplaceAsync(ISiteAccount me, (Func<ISiteAccount, string?> Get, Action<ISiteAccount, string?> Set) image, string? path)
    {
        var old = image.Get(me);
        image.Set(me, path);
        await context.SaveChangesAsync();
        images.DeleteResized(old, Folder);
        return Ok(ProfileOf(me));
    }

    private static object ProfileOf(ISiteAccount account) => new
    {
        account.Kind,
        account.Account,
        account.Name,
        account.Email,
        account.CanRename,
        AvatarUrl = account.Avatar,
        Seals = new { Opening = account.OpeningSeal, Corner = account.CornerSeal, Studio = account.StudioSeal, Name = account.NameSeal }
    };

    private ObjectResult Fail(int status, string message) => StatusCode(status, new { Message = message });
}
