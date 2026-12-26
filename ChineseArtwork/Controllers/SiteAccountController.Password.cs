using System.ComponentModel.DataAnnotations;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

public record ForgotRequest([Required, MaxLength(50)] string Email);

public record ResetRequest(string Email, [Required, MaxLength(20)] string Code, [Required] string Password) : ForgotRequest(Email);

/// <summary>會員忘記密碼。藝術家的帳號能登入後台，只能由管理者重設。</summary>
public partial class SiteAccountController
{
    /// <summary>把驗證碼寄到註冊時的信箱</summary>
    [HttpPost("password/forgot"), AllowAnonymous]
    public async Task<IActionResult> Forgot(ForgotRequest request, CancellationToken cancellation)
    {
        if (await FindByEmailAsync(request.Email) is not { } member) return Fail(StatusCodes.Status404NotFound, "找不到用這個電子郵件註冊的會員");
        if (await verification.SendAsync(member, Ip, cancellation) is var (status, message)) return Fail(status, message);
        await context.SaveChangesAsync();
        return Ok(new { Email = member.MemEmail });
    }

    /// <summary>驗證碼正確就換成新密碼並登入；其他裝置會因為密碼換過而登出</summary>
    [HttpPost("password/reset"), AllowAnonymous]
    public async Task<IActionResult> Reset(ResetRequest request)
    {
        if (Registration.FindPasswordProblem(request.Password) is { } problem) return Fail(StatusCodes.Status400BadRequest, problem);
        if (await FindByEmailAsync(request.Email) is not { } member) return Fail(StatusCodes.Status404NotFound, "找不到用這個電子郵件註冊的會員");
        if (CheckCode(member, request.Code) is { } wrong) return wrong;
        member.MemPassword = passwords.HashPassword(request.Password);
        member.MemVerificationCode = null;
        await context.SaveChangesAsync();
        limiter.Reset(LoginKey(member.MemAccount)); // 忘記密碼的人多半已經輸錯很多次
        return SignedIn(member);
    }

    /// <summary>已經開通、沒有停用的會員</summary>
    private Task<Member?> FindByEmailAsync(string email)
    {
        var address = email.Trim();
        return context.Members.OrderBy(m => m.MemId)
            .FirstOrDefaultAsync(m => m.MemEmail == address && m.MemStatus == 1 && m.MemVerificationStatus == 1);
    }
}
