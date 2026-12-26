using ChineseArtwork.Models;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Authorize(Roles = Permissions.Library)]
    public class PoetryController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? dynastyId, string? category, string? missing, int page = 1)
        {
            var query = Db.Poetries.AsNoTracking().Include(p => p.Author.Dynasty).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(p => p.PoetryTitle.Contains(q) || p.Author.AuthorName.Contains(q) || p.PoetryContent!.Contains(q));
            if (dynastyId != null) query = query.Where(p => p.Author.DynastyId == dynastyId);
            if (!string.IsNullOrEmpty(category)) query = query.Where(p => p.PoetryCategory == category);
            if (missing == "translation") query = query.Where(p => p.PoetryTranslation == null);
            if (missing == "analysis") query = query.Where(p => p.PoetryAnalysis == null);

            ViewBag.Dynasties = new SelectList(await Db.Dynasties.OrderBy(d => d.DynastySort).ToListAsync(), "DynastyId", "DynastyName", dynastyId);
            ViewBag.Categories = new SelectList(await CategoriesAsync(), category);
            return View(await PageAsync(query.OrderBy(p => p.Author.Dynasty.DynastySort).ThenBy(p => p.AuthorId).ThenBy(p => p.PoetryId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id, int? authorId)
        {
            var entity = id == null ? new Poetry { AuthorId = authorId ?? 0 } : await Db.Poetries.FindAsync(id);
            return entity == null ? NotFound() : await EditViewAsync(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Poetry() : await Db.Poetries.FindAsync(id);
            if (entity == null) return NotFound();
            if (!await BindAsync(entity, "PoetryTitle", "AuthorId", "PoetryCategory", "PoetryKeywords", "PoetryContent", "PoetryTranslation", "PoetryAnalysis"))
                return await EditViewAsync(entity);

            entity.PoetryWordCount = HanText.Characters(entity.PoetryContent).Count();
            entity.PoetryUpdateBy = UserName;
            entity.PoetryUpdateDate = DateTime.Now;
            if (id == null)
            {
                entity.PoetryCreateBy = UserName;
                entity.PoetryCreateDate = DateTime.Now;
                Db.Add(entity);
            }
            await Db.SaveChangesAsync();
            Notify($"已儲存《{entity.PoetryTitle}》");
            return RedirectToAction("Edit", new { id = entity.PoetryId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await Db.Poetries.FindAsync(id);
            if (entity == null) return NotFound();
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除《{entity.PoetryTitle}》");
            return RedirectToAction("Index");
        }

        private async Task<IActionResult> EditViewAsync(Poetry entity)
        {
            ViewBag.Authors = (await Db.Authors.AsNoTracking().Include(a => a.Dynasty)
                    .OrderBy(a => a.Dynasty.DynastySort).ThenBy(a => a.AuthorId).ToListAsync())
                .GroupBy(a => a.Dynasty.DynastyName)
                .SelectMany(g =>
                {
                    var group = new SelectListGroup { Name = g.Key };
                    return g.Select(a => new SelectListItem(a.AuthorName, a.AuthorId.ToString()) { Group = group });
                }).ToList();
            ViewBag.Categories = await CategoriesAsync();

            var characters = HanText.Characters(entity.PoetryContent).Distinct().ToList();
            var words = (await Db.Dictionaries.Where(d => characters.Contains(d.DictWord)).Select(d => d.DictWord).ToListAsync()).ToHashSet();
            ViewBag.MissingCharacters = characters.Where(c => !words.Contains(c)).ToList();
            return View("Edit", entity);
        }

        private Task<List<string>> CategoriesAsync() => Db.Poetries
            .Where(p => p.PoetryCategory != null && p.PoetryCategory != "")
            .GroupBy(p => p.PoetryCategory!).OrderByDescending(g => g.Count()).Select(g => g.Key).ToListAsync();
    }
}
