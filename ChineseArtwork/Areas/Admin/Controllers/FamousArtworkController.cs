using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>名作：前台「藝術品」頁的內容</summary>
    [Authorize(Roles = Permissions.Artworks)]
    public class FamousArtworkController(ChineseArtworkContext context, IImageService images) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? catId, int? status, int page = 1)
        {
            var query = Db.FamousArtworks.AsNoTracking()
                .Include(a => a.Cat).Include(a => a.FmsArt).Include(a => a.FamousArtworkPics.OrderBy(p => p.FmsAwPicSort)).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(a => a.FmsAwTitle.Contains(q) || a.FmsAwCreator!.Contains(q) || a.FmsArt!.FmsArtName.Contains(q));
            if (catId != null) query = query.Where(a => a.CatId == catId);
            if (status != null) query = query.Where(a => a.FmsAwStatus == status);

            await FillOptionsAsync();
            return View(await PageAsync(query.OrderBy(a => a.FmsAwId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new FamousArtwork { FmsAwStatus = 1 } : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            await FillOptionsAsync();
            return View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new FamousArtwork() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            if (!await BindAsync(entity, "FmsAwTitle", "FmsArtId", "FmsAwCreator", "CatId", "StyleId", "FmsAwEra",
                    "FmsAwMedium", "FmsAwDimension", "FmsAwCollection", "FmsAwStatus"))
            {
                await FillOptionsAsync();
                return View("Edit", entity);
            }

            entity.FmsAwUpdateBy = UserName;
            entity.FmsAwUpdateDate = DateTime.Now;
            if (id == null)
            {
                entity.FmsAwCreateBy = UserName;
                entity.FmsAwCreateDate = DateTime.Now;
                Db.Add(entity);
            }
            await Db.SaveChangesAsync();
            Notify(id == null ? $"已新增〈{entity.FmsAwTitle}〉，接著可以上傳圖片" : $"已儲存〈{entity.FmsAwTitle}〉");
            return RedirectToAction("Edit", new { id = entity.FmsAwId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            Db.RemoveRange(entity.FamousArtworkPics);
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除〈{entity.FmsAwTitle}〉");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddPictures(int id, List<IFormFile> files)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            foreach (var file in files)
            {
                if (await images.FindProblemAsync(file) is not { } problem) continue;
                Warn($"{file.FileName}：{problem}。這次沒有上傳任何圖片");
                return RedirectToAction("Edit", new { id });
            }

            var sort = entity.FamousArtworkPics.Max(p => p.FmsAwPicSort) ?? 0;
            foreach (var file in files)
            {
                var path = await images.StoreAsync(file, "famousArtworkPic", Guid.NewGuid().ToString("N"));
                Db.Add(new FamousArtworkPic
                {
                    FmsAwId = id,
                    FmsAwPicSort = ++sort,
                    FmsAwPicture = path,
                    FmsAwCachePicture = path,
                    FmsAwImage = Path.GetFileName(path),
                    FmsAwPicCreateBy = UserName,
                    FmsAwPicCreateDate = DateTime.Now,
                    FmsAwPicUpdateBy = UserName,
                    FmsAwPicUpdateDate = DateTime.Now
                });
            }
            await Db.SaveChangesAsync();
            Notify($"已上傳 {files.Count} 張圖片");
            return RedirectToAction("Edit", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePicture(int id)
        {
            var picture = await Db.FamousArtworkPics.FindAsync(id);
            if (picture == null) return NotFound();
            Db.Remove(picture);
            await Db.SaveChangesAsync();
            Notify("已刪除一張圖片");
            return RedirectToAction("Edit", new { id = picture.FmsAwId });
        }

        private Task<FamousArtwork?> FindAsync(int id) => Db.FamousArtworks
            .Include(a => a.FamousArtworkPics.OrderBy(p => p.FmsAwPicSort)).FirstOrDefaultAsync(a => a.FmsAwId == id);

        private async Task FillOptionsAsync()
        {
            ViewBag.Categories = new SelectList(await Db.Categories.ToListAsync(), "CatId", "CatName");
            ViewBag.Styles = new SelectList(await Db.Styles.Include(s => s.Cat).Where(s => s.StyleStatus == 1 || s.FamousArtworks.Any()).OrderBy(s => s.CatId).ThenBy(s => s.StyleId).ToListAsync(),
                "StyleId", "StyleName", null, "Cat.CatName");
            ViewBag.Artists = new SelectList(await Db.FamousArtists.OrderBy(a => a.FmsArtId).ToListAsync(), "FmsArtId", "FmsArtName");
        }
    }
}
