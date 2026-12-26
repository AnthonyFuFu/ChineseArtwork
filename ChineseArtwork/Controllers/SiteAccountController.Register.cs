using System.ComponentModel.DataAnnotations;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

public record VerifyRequest(string Account, string Password, [Required, MaxLength(20)] string Code) : LoginRequest(Account, Password);

public record GoogleRequest([Required] string Ticket, [Required] string Verifier);

public class GoogleRegistration : Registration
{
    [Required]
    public string Ticket { get; set; } = null!;
    [Required]
    public string Verifier { get; set; } = null!;
}

/// <summary>會員註冊：信箱（驗證後才開通）或 Google</summary>
public partial class SiteAccountController
{
    /// <summary>目前開放的註冊方式；寄信或 Google 的設定還沒填時就不開放</summary>
    [HttpGet("options"), AllowAnonymous]
    public IActionResult Options() => Ok(new { Email = mailer.IsReady, Google = google.IsReady });

    // ---- 信箱 ----

    /// <summary>建立還沒開通的會員，並寄出驗證碼</summary>
    [HttpPost("register"), AllowAnonymous]
    public async Task<IActionResult> Register(Registration form, CancellationToken cancellation)
    {
        if (form.FindProblem() is { } problem) return Fail(StatusCodes.Status400BadRequest, problem);
        if (await ClearPendingAsync(form) is { } taken) return Fail(StatusCodes.Status409Conflict, taken);

        var member = form.ToMember(passwords.HashPassword(form.Password!));
        if (await verification.SendAsync(member, Ip, cancellation) is var (status, message)) return Fail(status, message);
        return await AddAsync(member) ? Ok(new { Email = member.MemEmail }) : Fail(StatusCodes.Status409Conflict, AccountTaken);
    }

    /// <summary>驗證碼正確就開通並登入</summary>
    [HttpPost("verify"), AllowAnonymous]
    public async Task<IActionResult> Verify(VerifyRequest request)
    {
        var (account, problem) = await FindAsync(request);
        if (account == null) return problem!;
        if (account is Member { MemVerificationStatus: not 1 } member)
        {
            if (CheckCode(member, request.Code) is { } wrong) return wrong;
            member.MemVerificationStatus = 1;
            member.MemVerificationCode = null;
            await context.SaveChangesAsync();
        }
        return SignedIn(account);
    }

    [HttpPost("verify/resend"), AllowAnonymous]
    public async Task<IActionResult> Resend(LoginRequest request, CancellationToken cancellation)
    {
        var (account, problem) = await FindAsync(request);
        if (account == null) return problem!;
        if (account is not Member { MemVerificationStatus: not 1 } member) return Fail(StatusCodes.Status400BadRequest, "這個帳號已經開通，請直接登入");
        if (await verification.SendAsync(member, Ip, cancellation) is var (status, message)) return Fail(status, message);
        await context.SaveChangesAsync();
        return Ok(new { Email = member.MemEmail });
    }

    // ---- Google ----

    /// <param name="client">web 或 app，決定完成後回到哪裡</param>
    /// <param name="challenge">verifier 的 SHA-256（base64url）</param>
    [HttpGet("google/start"), AllowAnonymous]
    public IActionResult GoogleStart(string? client, string? challenge)
    {
        if (!google.IsReady) return Fail(StatusCodes.Status503ServiceUnavailable, "目前還不能使用 Google 登入");
        if (challenge?.Length != 43) return Fail(StatusCodes.Status400BadRequest, "請從墨山河的登入頁開始");
        return Redirect(google.AuthorizeUrl(client == "app", challenge, GoogleRedirectUri));
    }

    [HttpGet("google/callback"), AllowAnonymous]
    public async Task<IActionResult> GoogleCallback(string? code, string? state, CancellationToken cancellation) =>
        await google.FinishAsync(code, state, GoogleRedirectUri, cancellation) is { } target
            ? Redirect(target)
            : Fail(StatusCodes.Status400BadRequest, "登入已經逾時，請回到墨山河再試一次");

    /// <summary>已經註冊過就登入；還沒有時回傳 Google 的姓名與信箱，讓前台帶進註冊表單</summary>
    [HttpPost("google"), AllowAnonymous]
    public async Task<IActionResult> GoogleSignIn(GoogleRequest request)
    {
        if (google.Open(request.Ticket, request.Verifier) is not { } user) return Fail(StatusCodes.Status400BadRequest, GoogleExpired);
        if (await context.Members.FirstOrDefaultAsync(m => m.MemGoogleUid == user.Uid) is { } member)
            return member.MemStatus == 1 ? SignedIn(member) : Fail(StatusCodes.Status403Forbidden, "這個帳號已經停用");
        if (await context.Members.AnyAsync(m => m.MemEmail == user.Email && m.MemVerificationStatus == 1))
            return Fail(StatusCodes.Status409Conflict, "這個電子郵件已經註冊過，請用帳號密碼登入");
        return Ok(new { user.Email, user.Name });
    }

    /// <summary>信箱已經由 Google 確認過，填完資料就開通並登入</summary>
    [HttpPost("google/register"), AllowAnonymous]
    public async Task<IActionResult> GoogleRegister(GoogleRegistration form)
    {
        if (google.Open(form.Ticket, form.Verifier) is not { } user) return Fail(StatusCodes.Status400BadRequest, GoogleExpired);
        form.Email = user.Email;
        if (form.FindProblem() is { } problem) return Fail(StatusCodes.Status400BadRequest, problem);
        if (await context.Members.AnyAsync(m => m.MemGoogleUid == user.Uid)) return Fail(StatusCodes.Status409Conflict, "這個 Google 帳號已經註冊過，請直接登入");
        if (await ClearPendingAsync(form) is { } taken) return Fail(StatusCodes.Status409Conflict, taken);

        var member = form.ToMember(passwords.HashPassword(form.Password!));
        member.MemGoogleUid = user.Uid;
        member.MemVerificationStatus = 1;
        return await AddAsync(member) ? SignedIn(member) : Fail(StatusCodes.Status409Conflict, AccountTaken);
    }

    // ---- 共用 ----

    /// <returns>驗證碼不能用的原因；正確時為 null</returns>
    private ObjectResult? CheckCode(Member member, string code)
    {
        if (!limiter.TryTake("verify:" + member.MemId, 10, TimeSpan.FromMinutes(EmailVerification.Minutes)))
            return Fail(StatusCodes.Status429TooManyRequests, $"輸入錯誤太多次，請 {EmailVerification.Minutes} 分鐘後再試");
        if (verification.IsExpired(member)) return Fail(StatusCodes.Status400BadRequest, "驗證碼已經過期，請重新寄送");
        return verification.Matches(member, code) ? null : Fail(StatusCodes.Status400BadRequest, "驗證碼不正確");
    }

    private const string AccountTaken = "這個帳號已經有人使用";
    private const string GoogleExpired = "Google 登入已經逾時，請再試一次";

    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();
    private string GoogleRedirectUri => $"{Request.Scheme}://{Request.Host}/api/account/google/callback";

    /// <summary>
    /// 帳號與信箱有沒有人用。還沒開通的註冊不算：同一個信箱重新註冊、同一個人改填信箱，或驗證碼已經過期，都以新的取代。
    /// </summary>
    /// <returns>不能註冊的原因；可以時為 null，舊的註冊會在存檔時刪除</returns>
    private async Task<string?> ClearPendingAsync(Registration form)
    {
        if (await context.Artists.AnyAsync(a => a.ArtAccount == form.Account)) return AccountTaken;
        foreach (var other in await context.Members.Where(m => m.MemAccount == form.Account || m.MemEmail == form.Email).ToListAsync())
        {
            var isSameEmail = string.Equals(other.MemEmail, form.Email, StringComparison.OrdinalIgnoreCase);
            var isPending = other.MemVerificationStatus != 1 && other.MemStatus == 1 && other.MemVerificationCode != null;
            if (!isPending || !(isSameEmail || verification.IsExpired(other) || passwords.VerifyPassword(other.MemPassword, form.Password!)))
                return isSameEmail ? "這個電子郵件已經註冊過，請直接登入" : AccountTaken;
            context.Members.Remove(other);
        }
        return null;
    }

    /// <returns>同時有人用同一個帳號註冊時為 false</returns>
    private async Task<bool> AddAsync(Member member)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        await context.SaveChangesAsync(); // 先刪掉被取代的註冊，帳號才不會重複
        context.Members.Add(member);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return false;
        }
        await transaction.CommitAsync();
        return true;
    }
}
