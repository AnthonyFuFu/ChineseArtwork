using ChineseArtwork.Models;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>春聯；橫批與四字吉語只有上聯</summary>
    [Authorize(Roles = Permissions.Others)]
    public class CoupletController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? type, int? status, int page = 1)
        {
            var query = Db.Couplets.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(c => c.CoupletUpper.Contains(q) || c.CoupletLower!.Contains(q) || c.CoupletBanner!.Contains(q) || c.CoupletNote!.Contains(q));
            if (!string.IsNullOrEmpty(type)) query = query.Where(c => c.CoupletType == type);
            if (status != null) query = query.Where(c => c.CoupletStatus == status);

            ViewBag.Types = new SelectList(await TypesAsync(), type);
            return View(await PageAsync(query.OrderBy(c => c.CoupletId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Couplet { CoupletStatus = 1 } : await Db.Couplets.FindAsync(id);
            return entity == null ? NotFound() : await EditViewAsync(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Couplet() : await Db.Couplets.FindAsync(id);
            if (entity == null) return NotFound();
            if (await BindAsync(entity, "CoupletType", "CoupletUpper", "CoupletLower", "CoupletBanner", "CoupletNote", "CoupletSource", "CoupletStatus"))
            {
                entity.CoupletType = entity.CoupletType.Trim();
                entity.CoupletUpper = entity.CoupletUpper.Trim();
                entity.CoupletLower = entity.CoupletLower?.Trim();
                entity.CoupletBanner = entity.CoupletBanner?.Trim();
                CheckLengths(entity);
                if (ModelState.IsValid && await Db.Couplets.AnyAsync(c => c.CoupletId != entity.CoupletId
                        && c.CoupletType == entity.CoupletType && c.CoupletUpper == entity.CoupletUpper && c.CoupletLower == entity.CoupletLower))
                    ModelState.AddModelError("CoupletUpper", $"「{entity.CoupletType}」已經有這一則");
            }
            if (!ModelState.IsValid) return await EditViewAsync(entity);

            entity.CoupletUpdateBy = UserName;
            entity.CoupletUpdateDate = DateTime.Now;
            if (id == null)
            {
                entity.CoupletCreateBy = UserName;
                entity.CoupletCreateDate = DateTime.Now;
                Db.Add(entity);
            }
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.CoupletUpper}」");
            return RedirectToAction("Edit", new { id = entity.CoupletId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await Db.Couplets.FindAsync(id);
            if (entity == null) return NotFound();
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.CoupletUpper}」");
            return RedirectToAction("Index");
        }

        /// <summary>網站與 App 的春聯紙只有這幾種長度，字數不符會排到別的紙上</summary>
        private void CheckLengths(Couplet entity)
        {
            if (string.IsNullOrEmpty(entity.CoupletLower))
            {
                RequireHan("CoupletUpper", entity.CoupletUpper, 4);
                if (!string.IsNullOrEmpty(entity.CoupletBanner)) ModelState.AddModelError("CoupletBanner", "沒有下聯時不能搭配橫批");
                return;
            }
            RequireHan("CoupletUpper", entity.CoupletUpper, 7);
            RequireHan("CoupletLower", entity.CoupletLower, 7);
            if (!string.IsNullOrEmpty(entity.CoupletBanner)) RequireHan("CoupletBanner", entity.CoupletBanner, 4, 7);
        }

        private void RequireHan(string field, string text, params int[] lengths)
        {
            var characters = HanText.Characters(text).ToList();
            if (string.Concat(characters) != text) ModelState.AddModelError(field, "只能有漢字，不要加標點或空白");
            else if (!lengths.Contains(characters.Count)) ModelState.AddModelError(field, $"要 {string.Join(" 或 ", lengths)} 個字，現在是 {characters.Count} 個");
        }

        private async Task<IActionResult> EditViewAsync(Couplet entity)
        {
            ViewBag.Types = await TypesAsync();
            var characters = HanText.Characters(entity.CoupletUpper + entity.CoupletLower + entity.CoupletBanner).Distinct().ToList();
            var words = (await Db.Dictionaries.Where(d => characters.Contains(d.DictWord)).Select(d => d.DictWord).ToListAsync()).ToHashSet();
            ViewBag.MissingCharacters = characters.Where(c => !words.Contains(c)).ToList();
            return View("Edit", entity);
        }

        /// <summary>用過的類別，依第一次出現的順序</summary>
        private Task<List<string>> TypesAsync() => Db.Couplets
            .GroupBy(c => c.CoupletType).OrderBy(g => g.Min(c => c.CoupletId)).Select(g => g.Key).ToListAsync();
    }
}
