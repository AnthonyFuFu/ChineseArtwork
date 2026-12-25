using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Authorize(Roles = Permissions.Artworks)]
    public class NewsController(ChineseArtworkContext context, IImageService images) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? type, int? status, int page = 1)
        {
            var query = Db.News.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(n => n.NewsName.Contains(q) || n.NewsSummary!.Contains(q));
            if (!string.IsNullOrEmpty(type)) query = query.Where(n => n.NewsType == type);
            if (status != null) query = query.Where(n => n.NewsStatus == status);
            return View(await PageAsync(query.OrderByDescending(n => n.NewsStart ?? n.NewsCreateDate), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new News { NewsStatus = 1, NewsStart = DateTime.Today } : await FindAsync(id.Value);
            return entity == null ? NotFound() : View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new News() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            await BindAsync(entity, "NewsName", "NewsType", "NewsSummary", "NewsContent", "NewsLinkText", "NewsStatus", "NewsStart", "NewsEnd");
            if (entity.NewsEnd < entity.NewsStart) ModelState.AddModelError("NewsEnd", "下架時間要晚於上架時間");
            entity.NewsPicture = await StoreImageAsync(images, "news", entity.NewsPicture);
            if (!ModelState.IsValid) return View("Edit", entity);

            entity.NewsUpdateBy = UserName;
            entity.NewsUpdateDate = DateTime.Now;
            if (id == null)
            {
                entity.NewsCreateBy = UserName;
                entity.NewsCreateDate = DateTime.Now;
                Db.Add(entity);
            }
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.NewsName}」");
            return RedirectToAction("Edit", new { id = entity.NewsId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            if (entity.Banners.Count > 0)
            {
                Warn($"首頁輪播還連到「{entity.NewsName}」，請先刪除或改連其他消息");
                return RedirectToAction("Edit", new { id });
            }
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.NewsName}」");
            return RedirectToAction("Index");
        }

        private Task<News?> FindAsync(int id) => Db.News.Include(n => n.Banners).FirstOrDefaultAsync(n => n.NewsId == id);
    }
}
