using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>書體（字典的字形）與風格（作品）</summary>
    [Authorize(Roles = Permissions.Dictionary)]
    public class StyleController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? catId, int? status, int page = 1)
        {
            var query = Db.Styles.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(s => s.StyleName.Contains(q));
            if (catId != null) query = query.Where(s => s.CatId == catId);
            if (status != null) query = query.Where(s => s.StyleStatus == status);

            await FillCategoriesAsync();
            return View(await PageAsync(query
                .OrderByDescending(s => s.DictionaryPics.Any()).ThenBy(s => s.DictionaryPics.Average(p => (double?)p.DictPicSort))
                .ThenBy(s => s.CatId).ThenBy(s => s.StyleId)
                .Select(s => new StyleRow(s.StyleId, s.StyleName, s.Cat.CatName, s.StyleDescription, s.DictionaryPics.Count(), s.FamousArtworks.Count(), s.StyleStatus)), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Style { StyleStatus = 1 } : await Db.Styles.FindAsync(id);
            if (entity == null) return NotFound();
            await FillCategoriesAsync();
            return View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Style() : await Db.Styles.FindAsync(id);
            if (entity == null) return NotFound();
            if (await BindAsync(entity, "StyleName", "CatId", "StyleDescription", "StyleStatus"))
            {
                entity.StyleName = entity.StyleName.Trim();
                // 名稱會成為字形圖片的資料夾與檔名
                if (entity.StyleName.IndexOfAny([.. "/\\:*?\"<>|._"]) >= 0) ModelState.AddModelError("StyleName", "不能使用 / \\ : * ? \" < > | . _ 這些符號");
                else if (await Db.Styles.AnyAsync(s => s.StyleId != entity.StyleId && s.StyleName == entity.StyleName))
                    ModelState.AddModelError("StyleName", $"已經有「{entity.StyleName}」");
                if (!await Db.Categories.AnyAsync(c => c.CatId == entity.CatId)) ModelState.AddModelError("CatId", "請選擇分類");
            }
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View("Edit", entity);
            }
            if (id == null)
            {
                entity.StyleKeyword = entity.StyleName;
                Db.Add(entity);
            }
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.StyleName}」");
            return RedirectToAction("Edit", new { id = entity.StyleId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await Db.Styles.FindAsync(id);
            if (entity == null) return NotFound();
            var glyphs = await Db.DictionaryPics.CountAsync(p => p.StyleId == id) + await Db.RadicalPics.CountAsync(p => p.StyleId == id);
            var artworks = await Db.FamousArtworks.CountAsync(a => a.StyleId == id) + await Db.Artworks.CountAsync(a => a.StyleId == id);
            if (glyphs + artworks > 0)
            {
                Warn($"「{entity.StyleName}」還有 {glyphs:N0} 張字形、{artworks:N0} 件作品，不能刪除");
                return RedirectToAction("Edit", new { id });
            }
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.StyleName}」");
            return RedirectToAction("Index");
        }

        private async Task FillCategoriesAsync() =>
            ViewBag.Categories = new SelectList(await Db.Categories.OrderBy(c => c.CatId).ToListAsync(), "CatId", "CatName");
    }
}
