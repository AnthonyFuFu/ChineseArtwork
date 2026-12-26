using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Authorize(Roles = Permissions.Others)]
    public class DynastyController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index() => View(await Db.Dynasties
            .OrderBy(d => d.DynastySort).ThenBy(d => d.DynastyId)
            .Select(d => new DynastyRow(d.DynastyId, d.DynastyName, d.DynastySort, d.DynastyDescription,
                d.Authors.Count(), d.Authors.SelectMany(a => a.Poetries).Count()))
            .ToListAsync());

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Dynasty { DynastySort = await Db.Dynasties.CountAsync() + 1 } : await Db.Dynasties.FindAsync(id);
            return entity == null ? NotFound() : View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Dynasty() : await Db.Dynasties.FindAsync(id);
            if (entity == null) return NotFound();
            if (await BindAsync(entity, "DynastyName", "DynastySort", "DynastyDescription"))
            {
                entity.DynastyName = entity.DynastyName.Trim();
                if (await Db.Dynasties.AnyAsync(d => d.DynastyId != entity.DynastyId && d.DynastyName == entity.DynastyName))
                    ModelState.AddModelError("DynastyName", $"已經有「{entity.DynastyName}」");
            }
            if (!ModelState.IsValid) return View("Edit", entity);

            // 插到指定的位置，其他朝代依序往後排
            var ordered = await Db.Dynasties.Where(d => d.DynastyId != entity.DynastyId).OrderBy(d => d.DynastySort).ThenBy(d => d.DynastyId).ToListAsync();
            ordered.Insert(Math.Clamp((entity.DynastySort ?? int.MaxValue) - 1, 0, ordered.Count), entity);
            Renumber(ordered);

            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.DynastyName}」，排在第 {entity.DynastySort} 位");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await Db.Dynasties.FindAsync(id);
            if (entity == null) return NotFound();
            var authors = await Db.Authors.CountAsync(a => a.DynastyId == id);
            if (authors > 0)
            {
                Warn($"「{entity.DynastyName}」還有 {authors} 位作者，請先刪除或改成其他朝代");
                return RedirectToAction("Edit", new { id });
            }
            Db.Remove(entity);
            Renumber(await Db.Dynasties.Where(d => d.DynastyId != id).OrderBy(d => d.DynastySort).ThenBy(d => d.DynastyId).ToListAsync());
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.DynastyName}」");
            return RedirectToAction("Index");
        }

        private static void Renumber(List<Dynasty> ordered)
        {
            for (var i = 0; i < ordered.Count; i++) ordered[i].DynastySort = i + 1;
        }
    }
}
