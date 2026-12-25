using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin
{
    /// <summary>後台登入者的身分與權限</summary>
    public static class SignedInArtist
    {
        private const string PasswordStamp = "PasswordStamp";

        /// <summary>依資料庫目前的資料建立身分；帳號不存在或已停用時為 null</summary>
        public static async Task<ClaimsPrincipal?> LoadAsync(ChineseArtworkContext db, int id)
        {
            var artist = await db.Artists.AsNoTracking().FirstOrDefaultAsync(a => a.ArtId == id && a.ArtStatus == 1);
            if (artist == null) return null;

            var permissions = await db.Authorities
                .Where(a => a.ArtId == id && a.AuthStatus == 1 && a.Func.FuncStatus == 1)
                .Select(a => a.Func.FuncName).ToListAsync();
            var stamp = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(artist.ArtPassword)))[..16];
            return new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                    new Claim(ClaimTypes.Name, artist.ArtName),
                    new Claim(PasswordStamp, stamp),
                    .. permissions.Select(p => new Claim(ClaimTypes.Role, p))
                ],
                CookieAuthenticationDefaults.AuthenticationScheme));
        }

        /// <summary>每次請求重新讀取權限；帳號停用或密碼換過，原本的登入立即失效</summary>
        public static async Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<ChineseArtworkContext>();
            var current = int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? await LoadAsync(db, id) : null;
            if (current != null && current.FindFirstValue(PasswordStamp) == context.Principal!.FindFirstValue(PasswordStamp))
            {
                context.ReplacePrincipal(current);
                return;
            }
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
