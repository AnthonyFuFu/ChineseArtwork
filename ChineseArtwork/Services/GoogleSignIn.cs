using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;

namespace ChineseArtwork.Services
{
    /// <summary>已經由 Google 確認的身分</summary>
    public record GoogleUser(string Uid, string Email, string? Name);

    /// <summary>
    /// Google 登入（OAuth 2.0 授權碼流程與 OpenID Connect），網站與 App 共用：
    /// 前台產生亂數 verifier，帶著它的雜湊（challenge）打開 start → 使用者在 Google 同意 → Google 回到 callback →
    /// 後端向 Google 換到身分，包成加密的 ticket 交給前台 → 前台用 ticket 與 verifier 登入或註冊。
    /// 別人攔到網址裡的 ticket，沒有 verifier 也不能用。
    /// </summary>
    public class GoogleSignIn(IConfiguration configuration, IHttpClientFactory http, IDataProtectionProvider protection)
    {
        /// <summary>App 註冊的網址格式；iOS 與 Android 相同</summary>
        private const string AppReturn = "com.anthonyfu.moshanhe://google";
        private static readonly TimeSpan StateLifetime = TimeSpan.FromMinutes(15);
        /// <summary>要留時間填完註冊資料</summary>
        private static readonly TimeSpan TicketLifetime = TimeSpan.FromMinutes(60);

        private record State(bool IsApp, string Challenge, string Nonce);
        private record Ticket(GoogleUser User, string Challenge);

        private readonly IConfigurationSection _settings = configuration.GetSection("Google");
        private readonly ITimeLimitedDataProtector _states = protection.CreateProtector("GoogleSignIn.State").ToTimeLimitedDataProtector();
        private readonly ITimeLimitedDataProtector _tickets = protection.CreateProtector("GoogleSignIn.Ticket").ToTimeLimitedDataProtector();

        public bool IsReady => !string.IsNullOrEmpty(_settings["ClientId"]) && !string.IsNullOrEmpty(_settings["ClientSecret"]);

        /// <summary>Google 的同意畫面</summary>
        public string AuthorizeUrl(bool isApp, string challenge, string redirectUri)
        {
            var nonce = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(16));
            return QueryHelpers.AddQueryString(_settings["AuthorizeUrl"] ?? "https://accounts.google.com/o/oauth2/v2/auth", new Dictionary<string, string?>
            {
                ["client_id"] = _settings["ClientId"],
                ["redirect_uri"] = redirectUri,
                ["response_type"] = "code",
                ["scope"] = "openid email profile",
                ["prompt"] = "select_account",
                ["nonce"] = nonce,
                ["state"] = _states.Protect(JsonSerializer.Serialize(new State(isApp, challenge, nonce)), StateLifetime)
            });
        }

        /// <summary>Google 回來之後要前往的前台網址；state 不是我們發出的，或已經過期時為 null</summary>
        public async Task<string?> FinishAsync(string? code, string? state, string redirectUri, CancellationToken cancellation)
        {
            if (Unprotect<State>(_states, state) is not { } started) return null;
            var target = started.IsApp ? AppReturn : (configuration["Site:Url"] ?? "http://localhost:4200").TrimEnd('/') + "/register";
            if (string.IsNullOrEmpty(code)) return QueryHelpers.AddQueryString(target, "google_error", "cancelled");
            var user = await ExchangeAsync(code, started.Nonce, redirectUri, cancellation);
            return user == null
                ? QueryHelpers.AddQueryString(target, "google_error", "failed")
                : QueryHelpers.AddQueryString(target, "google", _tickets.Protect(JsonSerializer.Serialize(new Ticket(user, started.Challenge)), TicketLifetime));
        }

        /// <summary>ticket 過期，或 verifier 不是同一個前台的，回傳 null</summary>
        public GoogleUser? Open(string? ticket, string? verifier)
        {
            if (string.IsNullOrEmpty(verifier) || Unprotect<Ticket>(_tickets, ticket) is not { } opened) return null;
            var challenge = WebEncoders.Base64UrlEncode(SHA256.HashData(Encoding.UTF8.GetBytes(verifier)));
            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(challenge), Encoding.UTF8.GetBytes(opened.Challenge)) ? opened.User : null;
        }

        private async Task<GoogleUser?> ExchangeAsync(string code, string nonce, string redirectUri, CancellationToken cancellation)
        {
            using var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = code,
                ["client_id"] = _settings["ClientId"]!,
                ["client_secret"] = _settings["ClientSecret"]!,
                ["redirect_uri"] = redirectUri,
                ["grant_type"] = "authorization_code"
            });
            using var response = await http.CreateClient().PostAsync(_settings["TokenUrl"] ?? "https://oauth2.googleapis.com/token", form, cancellation);
            if (!response.IsSuccessStatusCode) return null;
            using var body = JsonDocument.Parse(await response.Content.ReadAsStreamAsync(cancellation));
            // id_token 是直接以 HTTPS 向 Google 拿的，依 OpenID Connect 規範不必再驗簽章，但內容仍要檢查
            var parts = body.RootElement.GetProperty("id_token").GetString()!.Split('.');
            using var token = JsonDocument.Parse(WebEncoders.Base64UrlDecode(parts[1]));
            var claims = token.RootElement;
            var isOurs = Text("aud") == _settings["ClientId"] && Text("nonce") == nonce
                && Text("iss") is "https://accounts.google.com" or "accounts.google.com"
                && claims.GetProperty("exp").GetInt64() > DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var isVerified = claims.TryGetProperty("email_verified", out var verified) && verified.ToString().Equals("true", StringComparison.OrdinalIgnoreCase);
            return isOurs && isVerified && Text("sub") is { } uid && Text("email") is { } email ? new GoogleUser(uid, email, Text("name")) : null;

            string? Text(string name) => claims.TryGetProperty(name, out var value) ? value.GetString() : null;
        }

        private static T? Unprotect<T>(ITimeLimitedDataProtector protector, string? value) where T : class
        {
            if (string.IsNullOrEmpty(value)) return null;
            try
            {
                return JsonSerializer.Deserialize<T>(protector.Unprotect(value));
            }
            catch (CryptographicException) // 被改過或過期
            {
                return null;
            }
        }
    }
}
