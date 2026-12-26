using System.ComponentModel.DataAnnotations;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

public record FeedbackRequest(
    [Required, RegularExpression("problem|suggestion|account|other")] string Type,
    [Required, MaxLength(2000)] string Content,
    [MaxLength(100)] string? Email,
    [Required, RegularExpression("web|ios|android")] string Source);

/// <summary>寄給管理員的意見回報，不需要登入；在後台的「意見回報」處理</summary>
[Route("api/feedback")]
[ApiController]
public class FeedbackController(ChineseArtworkContext context, AttemptLimiter limiter) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Send(FeedbackRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content)) return Fail(StatusCodes.Status400BadRequest, "請寫下內容");
        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        if (email != null && !new EmailAddressAttribute().IsValid(email)) return Fail(StatusCodes.Status400BadRequest, "電子郵件的格式不正確");

        // 有登入就記下帳號；Token 失效時照樣收下
        var signedIn = await HttpContext.AuthenticateSiteAsync(context);
        var sender = signedIn != null ? $"{signedIn.Kind}:{signedIn.Id}" : HttpContext.Connection.RemoteIpAddress?.ToString();
        if (!limiter.TryTake("feedback:" + sender, 5, TimeSpan.FromHours(1)) || !limiter.TryTake("feedback-all", 100, TimeSpan.FromHours(1)))
            return Fail(StatusCodes.Status429TooManyRequests, "回報次數太多，請一小時後再試");

        context.Feedbacks.Add(new Feedback
        {
            FbType = request.Type,
            FbContent = request.Content.Trim().ReplaceLineEndings("\n"),
            FbEmail = email,
            FbSource = request.Source,
            FbAccount = signedIn == null ? null : $"{signedIn.Account}（{(signedIn is Artist ? "藝術家" : "會員")}）",
            FbCreateDate = DateTime.Now
        });
        await context.SaveChangesAsync();
        return Ok(new { });
    }

    private ObjectResult Fail(int status, string message) => StatusCode(status, new { Message = message });
}
