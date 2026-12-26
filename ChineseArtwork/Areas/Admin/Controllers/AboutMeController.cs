using System.Security.Claims;
using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>登入者自己的資料與密碼</summary>
    public class AboutMeController(ChineseArtworkContext context, IImageService images, IPasswordService passwords) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index() => await FindMeAsync() is { } me ? await PageAsync(me) : Challenge();

        [HttpPost, ActionName("Index")]
        public async Task<IActionResult> Save()
        {
            if (await FindMeAsync() is not { } me) return Challenge();
            await BindAsync(me, "ArtPhone", "ArtEmail", "ArtGender", "ArtCourtesyName", "ArtPseudonymName", "ArtBirthday", "ArtDescription", "ArtIsPublic");
            me.ArtPicture = await StoreImageAsync(images, "artist", me.ArtPicture);
            me.ArtOpeningSeal = await StoreImageAsync(images, "seal", me.ArtOpeningSeal, "openingSeal");
            me.ArtCornerSeal = await StoreImageAsync(images, "seal", me.ArtCornerSeal, "cornerSeal");
            me.ArtStudioSeal = await StoreImageAsync(images, "seal", me.ArtStudioSeal, "studioSeal");
            me.ArtNameSeal = await StoreImageAsync(images, "seal", me.ArtNameSeal, "nameSeal");
            if (!ModelState.IsValid) return await PageAsync(me);

            me.ArtImage = Path.GetFileName(me.ArtPicture);
            await Db.SaveChangesAsync();
            Notify("已儲存個人資料");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Password() => View(new PasswordViewModel());

        [HttpPost]
        public async Task<IActionResult> Password(PasswordViewModel form)
        {
            if (await FindMeAsync() is not { } me) return Challenge();
            if (ModelState.IsValid && !passwords.VerifyPassword(me.ArtPassword, form.Current))
                ModelState.AddModelError(nameof(form.Current), "目前的密碼不正確");
            if (!ModelState.IsValid) return View(form);

            me.ArtPassword = passwords.HashPassword(form.New);
            await Db.SaveChangesAsync();
            // 換密碼會讓所有裝置登出，這台重新登入以免中斷
            var session = await HttpContext.AuthenticateAsync();
            await HttpContext.SignInAsync((await SignedInArtist.LoadAsync(Db, me.ArtId))!, session.Properties);
            Notify("密碼已更新，其他裝置需要用新密碼重新登入");
            return RedirectToAction("Index");
        }

        private async Task<Artist?> FindMeAsync() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? await Db.Artists.FindAsync(id) : null;

        private async Task<IActionResult> PageAsync(Artist me)
        {
            ViewBag.Contribution = (await Contributions.CountAsync(Db, null)).Find(c => c.Name == me.ArtName);
            return View("Index", me);
        }
    }
}
