using ChineseArtwork.Models;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>月份雅稱，也包含季節、每一天與節氣</summary>
    [Authorize(Roles = Permissions.Others)]
    public class MonthAliasController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? type, int? month, int? status, int page = 1)
        {
            var query = Db.MonthAliases.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(a => a.AliasName.Contains(q) || a.AliasTarget.Contains(q) || a.AliasNote!.Contains(q));
            if (!string.IsNullOrEmpty(type)) query = query.Where(a => a.AliasType == type);
            if (month != null) query = query.Where(a => a.AliasMonth == month);
            if (status != null) query = query.Where(a => a.AliasStatus == status);
            return View(await PageAsync(query
                .OrderBy(a => a.AliasType == "月份" ? 0 : a.AliasType == "季節" ? 1 : a.AliasType == "紀日" ? 2 : a.AliasType == "節氣" ? 3 : 4)
                .ThenBy(a => a.AliasMonth).ThenBy(a => a.AliasDay).ThenBy(a => a.AliasId), page));
        }

        /// <param name="type">從列表新增時，沿用正在看的類別與月份</param>
        [HttpGet]
        public async Task<IActionResult> Edit(int? id, string? type, int? month)
        {
            var entity = id == null
                ? new MonthAlias { AliasType = string.IsNullOrEmpty(type) ? "月份" : type, AliasMonth = month, AliasStatus = 1 }
                : await Db.MonthAliases.FindAsync(id);
            return entity == null ? NotFound() : View(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new MonthAlias() : await Db.MonthAliases.FindAsync(id);
            if (entity == null) return NotFound();
            await BindAsync(entity, "AliasType", "AliasMonth", "AliasDay", "AliasTarget", "AliasName", "AliasNote", "AliasStatus");
            FillTarget(entity);
            if (ModelState.IsValid)
            {
                entity.AliasTarget = entity.AliasTarget.Trim();
                entity.AliasName = entity.AliasName.Trim();
                if (await Db.MonthAliases.AnyAsync(a => a.AliasId != entity.AliasId
                        && a.AliasType == entity.AliasType && a.AliasTarget == entity.AliasTarget && a.AliasName == entity.AliasName))
                    ModelState.AddModelError("AliasName", $"{entity.AliasTarget}已經有「{entity.AliasName}」");
            }
            if (!ModelState.IsValid) return View("Edit", entity);

            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.AliasName}」（{entity.AliasTarget}）");
            return RedirectToAction("Edit", new { id = entity.AliasId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await Db.MonthAliases.FindAsync(id);
            if (entity == null) return NotFound();
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.AliasName}」（{entity.AliasTarget}）");
            return RedirectToAction("Index");
        }

        /// <summary>月份、紀日與節氣由月日決定所指的時間；季節與其他自行填寫，不分月日</summary>
        private void FillTarget(MonthAlias entity)
        {
            var hasDay = entity.AliasType == "紀日";
            if (!hasDay) entity.AliasDay = null;
            if (!hasDay && entity.AliasType is not ("月份" or "節氣"))
            {
                entity.AliasMonth = null;
                return;
            }

            ModelState.Remove("AliasTarget");
            if (entity.AliasMonth is not (>= 1 and <= 12)) ModelState.AddModelError("AliasMonth", "請選擇月份");
            else if (hasDay && entity.AliasDay is not (>= 1 and <= 30)) ModelState.AddModelError("AliasDay", "請填 1 到 30");
            else entity.AliasTarget = LunarDate.Month(entity.AliasMonth.Value) + (hasDay ? LunarDate.Day(entity.AliasDay!.Value) : "");
        }
    }
}
