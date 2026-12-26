using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>前台寄來的意見回報；內容不能修改，只記錄處理狀況</summary>
    [Authorize(Roles = Permissions.People)]
    public class FeedbackController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? type, int? status, int page = 1)
        {
            var query = Db.Feedbacks.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(f => f.FbContent.Contains(q) || f.FbEmail!.Contains(q) || f.FbAccount!.Contains(q));
            if (!string.IsNullOrEmpty(type)) query = query.Where(f => f.FbType == type);
            if (status != null) query = query.Where(f => f.FbStatus == status);
            return View(await PageAsync(query.OrderBy(f => f.FbStatus).ThenByDescending(f => f.FbId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) => await Db.Feedbacks.FindAsync(id) is { } entity ? View(entity) : NotFound();

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int id)
        {
            if (await Db.Feedbacks.FindAsync(id) is not { } entity) return NotFound();
            if (!await BindAsync(entity, "FbStatus", "FbNote")) return View("Edit", entity);
            entity.FbUpdateBy = UserName;
            entity.FbUpdateDate = DateTime.Now;
            await Db.SaveChangesAsync();
            Notify("已儲存處理狀況");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (await Db.Feedbacks.FindAsync(id) is not { } entity) return NotFound();
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify("已刪除一則回報");
            return RedirectToAction("Index");
        }
    }
}
