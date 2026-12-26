using System.Security.Claims;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>登入者自己的作品：公開為駐站藝術家後，會員可以在前台看到並詢問</summary>
    public class MyArtworkController(ChineseArtworkContext context, IImageService images) : AdminController(context)
    {
        private const int MaxPictures = 10;

        private int MyId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? sale, int? status, int page = 1)
        {
            var query = Mine().AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(w => w.AwTitle.Contains(q) || w.AwDescription.Contains(q));
            if (sale != null) query = query.Where(w => w.AwIsForSale == sale);
            if (status != null) query = query.Where(w => w.AwStatus == status);
            ViewBag.IsPublic = await Db.Artists.AnyAsync(a => a.ArtId == MyId && a.ArtIsPublic == 1);
            return View(await PageAsync(query.OrderByDescending(w => w.AwId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Artwork { AwStatus = 1, AwIsForSale = 1 } : await FindAsync(id.Value);
            return entity == null ? NotFound() : await EditViewAsync(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Artwork { ArtId = MyId } : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            var wasSold = entity.AwIsForSale == 2;
            await BindAsync(entity, "AwTitle", "AwDescription", "CatId", "StyleId", "AwPrice", "AwCreated", "AwDimension", "AwIsForSale", "AwStatus");
            if (entity.AwPrice is < 0 or >= 100_000_000) ModelState.AddModelError("AwPrice", "請輸入 0 到 99,999,999 的金額");
            if (!ModelState.IsValid) return await EditViewAsync(entity);

            entity.AwUpdateDate = DateTime.Now;
            if (entity.AwIsForSale != 2) entity.AwSoldDate = null;
            else if (!wasSold) entity.AwSoldDate = DateTime.Now;
            if (id == null)
            {
                entity.AwCreateDate = DateTime.Now;
                Db.Add(entity);
            }
            await Db.SaveChangesAsync();
            Notify(id == null ? $"已新增〈{entity.AwTitle}〉，接著可以上傳圖片" : $"已儲存〈{entity.AwTitle}〉");
            return RedirectToAction("Edit", new { id = entity.AwId });
        }

        /// <summary>對話裡可能提到這件作品，因此只標示為刪除</summary>
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            entity.AwIsDel = 1;
            entity.AwUpdateDate = DateTime.Now;
            await Db.SaveChangesAsync();
            Notify($"已刪除〈{entity.AwTitle}〉");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddPictures(int id, List<IFormFile> files)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            if (entity.ArtworkPics.Count + files.Count > MaxPictures)
            {
                Warn($"一件作品最多 {MaxPictures} 張圖片。這次沒有上傳任何圖片");
                return RedirectToAction("Edit", new { id });
            }
            foreach (var file in files)
            {
                if (await images.FindProblemAsync(file) is not { } problem) continue;
                Warn($"{file.FileName}：{problem}。這次沒有上傳任何圖片");
                return RedirectToAction("Edit", new { id });
            }

            var sort = entity.ArtworkPics.Max(p => p.AwPicSort) ?? 0;
            foreach (var file in files)
            {
                var path = await images.StorePhotoAsync(file, "artworkPic");
                Db.Add(new ArtworkPic { AwId = id, AwPicSort = ++sort, AwPicture = path, AwCachePicture = path, AwImage = Path.GetFileName(path) });
            }
            await Db.SaveChangesAsync();
            Notify($"已上傳 {files.Count} 張圖片");
            return RedirectToAction("Edit", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePicture(int id)
        {
            var picture = await Db.ArtworkPics.FirstOrDefaultAsync(p => p.AwPicId == id && p.Aw!.ArtId == MyId);
            if (picture == null) return NotFound();
            Db.Remove(picture);
            await Db.SaveChangesAsync();
            Notify("已刪除一張圖片");
            return RedirectToAction("Edit", new { id = picture.AwId });
        }

        private IQueryable<Artwork> Mine() => Db.Artworks
            .Include(w => w.Cat).Include(w => w.ArtworkPics.OrderBy(p => p.AwPicSort))
            .Where(w => w.ArtId == MyId && w.AwIsDel == 0);

        private Task<Artwork?> FindAsync(int id) => Mine().FirstOrDefaultAsync(w => w.AwId == id);

        private async Task<IActionResult> EditViewAsync(Artwork entity)
        {
            ViewBag.Categories = new SelectList(await Db.Categories.Where(c => c.CatStatus == 1 || c.CatId == entity.CatId).ToListAsync(), "CatId", "CatName");
            ViewBag.Styles = new SelectList(await Db.Styles.Include(s => s.Cat).Where(s => s.StyleStatus == 1 || s.StyleId == entity.StyleId)
                .OrderBy(s => s.CatId).ThenBy(s => s.StyleId).ToListAsync(), "StyleId", "StyleName", null, "Cat.CatName");
            return View("Edit", entity);
        }
    }
}
