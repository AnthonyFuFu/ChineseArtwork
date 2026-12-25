using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>書畫社團</summary>
    public class GroupController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? status, int page = 1)
        {
            var query = Db.GroupInfos.AsNoTracking().Include(g => g.Associations).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(g => g.GroupName.Contains(q) || g.GroupOwner!.Contains(q));
            if (status != null) query = query.Where(g => g.GroupStatus == status);
            return View(await PageAsync(query.OrderBy(g => g.GroupId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new GroupInfo { GroupStatus = 1 } : await FindAsync(id.Value);
            return entity == null ? NotFound() : View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new GroupInfo() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            if (!await BindAsync(entity, "GroupName", "GroupOwner", "GroupPhone", "GroupEmail", "GroupAddress",
                    "GroupEstablishedDate", "GroupStatus", "GroupDescription"))
                return View("Edit", entity);
            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.GroupName}」");
            return RedirectToAction("Edit", new { id = entity.GroupId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            if (entity.Associations.Count > 0)
            {
                Warn($"「{entity.GroupName}」還有 {entity.Associations.Count} 位成員，不能刪除；可以改成停用");
                return RedirectToAction("Edit", new { id });
            }
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.GroupName}」");
            return RedirectToAction("Index");
        }

        private Task<GroupInfo?> FindAsync(int id) =>
            Db.GroupInfos.Include(g => g.Associations).ThenInclude(a => a.Art).FirstOrDefaultAsync(g => g.GroupId == id);
    }
}
