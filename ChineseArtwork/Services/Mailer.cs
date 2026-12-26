using System.Net;
using System.Net.Mail;

namespace ChineseArtwork.Services
{
    /// <summary>
    /// 以 SMTP 寄信。設定 Mail:Host、Mail:Port、Mail:User、Mail:Password，例如 Gmail 是 smtp.gmail.com、587 與應用程式密碼；
    /// 沒有設定時不能用信箱註冊。
    /// </summary>
    public class Mailer(IConfiguration configuration)
    {
        private readonly IConfigurationSection _settings = configuration.GetSection("Mail");

        public bool IsReady => new[] { "Host", "User", "Password" }.All(key => !string.IsNullOrEmpty(_settings[key]));

        public async Task SendAsync(string to, string subject, string body, CancellationToken cancellation = default)
        {
            var user = _settings["User"]!;
            using var client = new SmtpClient(_settings["Host"], _settings.GetValue("Port", 587))
            {
                EnableSsl = _settings.GetValue("Ssl", true),
                Credentials = new NetworkCredential(user, _settings["Password"])
            };
            using var message = new MailMessage(new MailAddress(_settings["From"] is { Length: > 0 } from ? from : user, "墨山河"), new MailAddress(to))
            {
                Subject = subject,
                Body = body
            };
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            limit.CancelAfter(TimeSpan.FromSeconds(20));
            await client.SendMailAsync(message, limit.Token);
        }
    }
}
