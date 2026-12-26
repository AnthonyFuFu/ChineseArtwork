using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ChineseArtwork.Services
{
    public static class SiteAuthentication
    {
        /// <summary>不強制登入的 API 用來取得目前的帳號；沒有登入時為 null</summary>
        public static async Task<ISiteAccount?> AuthenticateSiteAsync(this HttpContext http, ChineseArtworkContext db) =>
            await http.AuthenticateAsync(SiteTokens.Scheme) is { Succeeded: true, Principal: { } user } ? await SiteTokens.FindAsync(db, user) : null;
    }

    /// <summary>前台登入的 Token：發出、以及從 Token 找回帳號。與後台的 Cookie 是分開的兩種驗證。</summary>
    public class SiteTokens(IOptionsMonitor<BearerTokenOptions> options)
    {
        public const string Scheme = "Site";
        private const string Kind = "Kind";
        private const string PasswordStamp = "PasswordStamp";
        private static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

        public string Issue(ISiteAccount account)
        {
            var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                    new Claim(Kind, account.Kind),
                    new Claim(PasswordStamp, StampOf(account))
                ],
                Scheme);
            var properties = new AuthenticationProperties { ExpiresUtc = DateTimeOffset.UtcNow.Add(Lifetime) };
            return options.Get(Scheme).BearerTokenProtector.Protect(new AuthenticationTicket(new ClaimsPrincipal(identity), properties, Scheme));
        }

        /// <summary>登入中的帳號；已停用，或登入後換過密碼時為 null</summary>
        public static async Task<ISiteAccount?> FindAsync(ChineseArtworkContext db, ClaimsPrincipal user)
        {
            if (!int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return null;
            ISiteAccount? account = user.FindFirstValue(Kind) switch
            {
                Artist.AccountKind => await db.Artists.FirstOrDefaultAsync(a => a.ArtId == id && a.ArtStatus == 1),
                Member.AccountKind => await db.Members.FirstOrDefaultAsync(m => m.MemId == id && m.MemStatus == 1),
                _ => null
            };
            return account != null && StampOf(account) == user.FindFirstValue(PasswordStamp) ? account : null;
        }

        private static string StampOf(ISiteAccount account) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(account.Password)))[..16];
    }
}
