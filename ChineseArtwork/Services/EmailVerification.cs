using System.Security.Cryptography;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;

namespace ChineseArtwork.Services
{
    /// <summary>信箱驗證碼：六位數，MEM_VERIFICATION_CODE 存的是「到期時間|驗證碼的雜湊」</summary>
    public class EmailVerification(IPasswordService passwords, Mailer mailer, AttemptLimiter limiter, ILogger<EmailVerification> logger)
    {
        public const int Minutes = 15;

        /// <summary>產生新的驗證碼；寄出後才由呼叫端存檔</summary>
        /// <returns>不能寄的原因；成功時為 null</returns>
        public async Task<(int Status, string Message)?> SendAsync(Member member, string? ip, CancellationToken cancellation)
        {
            if (!mailer.IsReady) return (StatusCodes.Status503ServiceUnavailable, "目前還不能用信箱註冊");
            var email = member.MemEmail.ToLowerInvariant();
            if (!limiter.TryTake("mail:" + email, 1, TimeSpan.FromSeconds(50))) return (StatusCodes.Status429TooManyRequests, "驗證碼剛寄出，請一分鐘後再試");
            if (!limiter.TryTake("mail-hour:" + email, 5, TimeSpan.FromHours(1)) || !limiter.TryTake("mail-ip:" + ip, 10, TimeSpan.FromHours(1)))
                return (StatusCodes.Status429TooManyRequests, "寄送次數太多，請一小時後再試");

            var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");
            try
            {
                await mailer.SendAsync(member.MemEmail, $"墨山河驗證碼 {code}",
                    $"你的驗證碼是 {code}，{Minutes} 分鐘內有效。\n\n回到墨山河輸入這組數字，帳號就會開通。\n如果不是你本人註冊，請忽略這封信，也不要把驗證碼告訴別人。", cancellation);
            }
            catch (Exception e) when (e is System.Net.Mail.SmtpException or OperationCanceledException)
            {
                logger.LogError(e, "驗證信寄送失敗");
                limiter.Reset("mail:" + email);
                return (StatusCodes.Status503ServiceUnavailable, "驗證信寄不出去，請確認電子郵件，或稍後再試");
            }
            member.MemVerificationCode = $"{DateTimeOffset.UtcNow.AddMinutes(Minutes).ToUnixTimeSeconds()}|{passwords.HashPassword(code)}";
            return null;
        }

        public bool IsExpired(Member member) =>
            !long.TryParse(member.MemVerificationCode?.Split('|')[0], out var expires) || DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expires;

        public bool Matches(Member member, string? code) =>
            !IsExpired(member) && !string.IsNullOrWhiteSpace(code) && passwords.VerifyPassword(member.MemVerificationCode!.Split('|')[1], code.Trim());
    }
}
