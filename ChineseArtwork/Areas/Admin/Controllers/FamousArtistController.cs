using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Authorize(Roles = Permissions.Artworks)]
    public class FamousArtistController(ChineseArtworkContext context, IImageService images) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? period, int page = 1)
        {
            var query = Db.FamousArtists.AsNoTracking().Include(a => a.FamousArtworks).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(a => a.FmsArtName.Contains(q) || a.FmsArtCourtesyName!.Contains(q) || a.FmsArtPseudonymName!.Contains(q));
            if (!string.IsNullOrEmpty(period)) query = query.Where(a => a.FmsArtPeriod == period);
            return View(await PageAsync(query.OrderBy(a => a.FmsArtId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new FamousArtist() : await FindAsync(id.Value);
            return entity == null ? NotFound() : View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new FamousArtist() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            await BindAsync(entity, "FmsArtName", "FmsArtGender", "FmsArtGivenName", "FmsArtCourtesyName", "FmsArtPseudonymName",
                "FmsArtPeriod", "FmsArtEra", "FmsArtField", "FmsArtWorks", "FmsArtDescription");
            entity.FmsArtPicture = await StoreImageAsync(images, "famousArtist", entity.FmsArtPicture);
            if (!ModelState.IsValid) return View("Edit", entity);

            entity.FmsArtImage = Path.GetFileName(entity.FmsArtPicture);
            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.FmsArtName}」");
            return RedirectToAction("Edit", new { id = entity.FmsArtId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            if (entity.FamousArtworks.Count > 0)
            {
                Warn($"「{entity.FmsArtName}」還有 {entity.FamousArtworks.Count} 件名作，請先刪除或改成其他作者");
                return RedirectToAction("Edit", new { id });
            }
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.FmsArtName}」");
            return RedirectToAction("Index");
        }

        private Task<FamousArtist?> FindAsync(int id) =>
            Db.FamousArtists.Include(a => a.FamousArtworks).FirstOrDefaultAsync(a => a.FmsArtId == id);
    }
}
