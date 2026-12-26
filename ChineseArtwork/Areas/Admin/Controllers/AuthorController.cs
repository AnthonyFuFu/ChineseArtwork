using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>詩詞作者</summary>
    [Authorize(Roles = Permissions.Library)]
    public class AuthorController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? dynastyId, int page = 1)
        {
            var query = Db.Authors.AsNoTracking().Include(a => a.Dynasty).Include(a => a.Poetries).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(a => a.AuthorName.Contains(q) || a.AuthorCourtesyName!.Contains(q) || a.AuthorPseudonymName!.Contains(q));
            if (dynastyId != null) query = query.Where(a => a.DynastyId == dynastyId);

            await FillDynastiesAsync();
            return View(await PageAsync(query.OrderBy(a => a.Dynasty.DynastySort).ThenBy(a => a.AuthorId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Author() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            await FillDynastiesAsync();
            return View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Author() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            if (!await BindAsync(entity, "AuthorName", "DynastyId", "AuthorGivenName", "AuthorCourtesyName", "AuthorPseudonymName", "AuthorDescription"))
            {
                await FillDynastiesAsync();
                return View("Edit", entity);
            }
            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.AuthorName}」");
            return RedirectToAction("Edit", new { id = entity.AuthorId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            if (entity.Poetries.Count > 0)
            {
                Warn($"「{entity.AuthorName}」還有 {entity.Poetries.Count} 首詩詞，請先刪除或改成其他作者");
                return RedirectToAction("Edit", new { id });
            }
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.AuthorName}」");
            return RedirectToAction("Index");
        }

        private Task<Author?> FindAsync(int id) => Db.Authors.Include(a => a.Poetries).FirstOrDefaultAsync(a => a.AuthorId == id);

        private async Task FillDynastiesAsync() =>
            ViewBag.Dynasties = new SelectList(await Db.Dynasties.OrderBy(d => d.DynastySort).ToListAsync(), "DynastyId", "DynastyName");
    }
}
