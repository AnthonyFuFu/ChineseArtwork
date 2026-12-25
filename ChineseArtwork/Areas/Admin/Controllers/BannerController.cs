using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>首頁輪播；對應的消息上架時才會顯示</summary>
    [Authorize(Roles = Permissions.Artworks)]
    public class BannerController(ChineseArtworkContext context, IImageService images) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index() =>
            View(await Db.Banners.AsNoTracking().Include(b => b.News).OrderBy(b => b.BanId).ToListAsync());

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Banner { BanAlignment = "left" } : await Db.Banners.FindAsync(id);
            if (entity == null) return NotFound();
            await FillNewsAsync();
            return View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Banner() : await Db.Banners.FindAsync(id);
            if (entity == null) return NotFound();
            await BindAsync(entity, "NewsId", "BanTitle", "BanSubtitle", "BanDescription", "BanButtonText", "BanAlignment");
            entity.BanPicture = await StoreImageAsync(images, "banner", entity.BanPicture);
            if (!ModelState.IsValid)
            {
                await FillNewsAsync();
                return View("Edit", entity);
            }
            entity.BanImage = Path.GetFileName(entity.BanPicture);
            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify("已儲存輪播");
            return RedirectToAction("Edit", new { id = entity.BanId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await Db.Banners.FindAsync(id);
            if (entity == null) return NotFound();
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify("已刪除輪播");
            return RedirectToAction("Index");
        }

        private async Task FillNewsAsync() =>
            ViewBag.News = new SelectList(await Db.News.OrderByDescending(n => n.NewsId).ToListAsync(), "NewsId", "NewsName");
    }
}
