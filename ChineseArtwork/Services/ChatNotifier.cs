using System.Net.Mail;
using ChineseArtwork.Models;

namespace ChineseArtwork.Services
{
    /// <summary>有新訊息時寄信提醒對方；信裡不含訊息內容，對方還沒讀之前不會重複寄</summary>
    public class ChatNotifier(Mailer mailer, AttemptLimiter limiter, IConfiguration configuration, ILogger<ChatNotifier> logger)
    {
        /// <summary>在背景寄出，不讓傳訊息的人等待；寄不出去也不影響訊息</summary>
        public void Notify(int roomId, string sender, ISiteAccount receiver)
        {
            if (!mailer.IsReady || !limiter.TryTake($"chat-mail:{roomId}:{receiver.Kind}", 1, TimeSpan.FromMinutes(30))) return;
            var email = receiver.Email;
            var link = $"{(configuration["Site:Url"] ?? "http://localhost:4200").TrimEnd('/')}/messages?room={roomId}";
            var name = sender.ReplaceLineEndings(" ");
            _ = Task.Run(async () =>
            {
                try
                {
                    await mailer.SendAsync(email, $"墨山河：{name} 傳了訊息給你",
                        $"{name} 在墨山河傳了訊息給你，登入後就能閱讀與回覆：\n{link}\n\n也可以打開墨山河 App，從右上角的選單進入「訊息」。");
                }
                catch (Exception e) when (e is SmtpException or OperationCanceledException or FormatException)
                {
                    logger.LogWarning(e, "新訊息的提醒信寄送失敗");
                }
            });
        }
    }
}
