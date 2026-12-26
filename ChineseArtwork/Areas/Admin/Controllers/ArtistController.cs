using System.Security.Claims;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>後台帳號與各帳號的權限</summary>
    [Authorize(Roles = Permissions.Administration)]
    public class ArtistController(ChineseArtworkContext context, IPasswordService passwords) : AdminController(context)
    {
        private const int MinPassword = 10;

        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? status, int page = 1)
        {
            var query = Db.Artists.AsNoTracking().Include(a => a.Authorities.Where(x => x.AuthStatus == 1)).ThenInclude(x => x.Func).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(a => a.ArtName.Contains(q) || a.ArtAccount.Contains(q) || a.ArtEmail.Contains(q));
            if (status != null) query = query.Where(a => a.ArtStatus == status);
            return View(await PageAsync(query.OrderBy(a => a.ArtId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Artist { ArtStatus = 1 } : await FindAsync(id.Value);
            return entity == null ? NotFound() : await EditViewAsync(entity, Granted(entity));
        }

        /// <param name="password">新增時必填；編輯時留空表示不修改</param>
        /// <param name="permissions">勾選的權限</param>
        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id, string? password, List<int> permissions)
        {
            var entity = id == null ? new Artist() : await FindAsync(id.Value);
            if (entity == null) return NotFound();
            var oldName = entity.ArtName;
            List<string> fields = ["ArtName", "ArtEmail", "ArtPhone", "ArtGender", "ArtStatus"];
            if (id == null) fields.Add("ArtAccount"); // 帳號建立後不能修改
            await BindAsync(entity, [.. fields]);

            var functions = await Db.Functions.Where(f => f.FuncLayer == Permissions.Layer && f.FuncStatus == 1).ToListAsync();
            if (string.IsNullOrEmpty(password))
            {
                if (id == null) ModelState.AddModelError("password", "必填");
            }
            else if (password.Length < MinPassword) ModelState.AddModelError("password", $"至少 {MinPassword} 個字");
            if (id == null && await Db.Artists.AnyAsync(a => a.ArtAccount == entity.ArtAccount))
                ModelState.AddModelError("ArtAccount", "這個帳號已經有人使用");
            if (entity.ArtName != oldName && await Db.Artists.AnyAsync(a => a.ArtId != entity.ArtId && a.ArtName == entity.ArtName))
                ModelState.AddModelError("ArtName", "已經有同名的帳號，貢獻會算在一起，請換一個名字");
            // 不能把自己鎖在外面，也因此永遠會有人能管理帳號
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id?.ToString() &&
                (entity.ArtStatus != 1 || !functions.Any(f => f.FuncName == Permissions.Administration && permissions.Contains(f.FuncId))))
                ModelState.AddModelError("permissions", "不能停用自己，也不能拿掉自己的「功能管理」權限");
            if (!ModelState.IsValid) return await EditViewAsync(entity, permissions);

            if (!string.IsNullOrEmpty(password)) entity.ArtPassword = passwords.HashPassword(password);
            foreach (var function in functions)
            {
                var authority = entity.Authorities.FirstOrDefault(a => a.FuncId == function.FuncId);
                if (authority == null) entity.Authorities.Add(authority = new Authority { FuncId = function.FuncId });
                authority.AuthStatus = permissions.Contains(function.FuncId) ? 1 : 0;
            }
            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.ArtName}」的帳號");
            return RedirectToAction("Index");
        }

        private Task<Artist?> FindAsync(int id) => Db.Artists.Include(a => a.Authorities).FirstOrDefaultAsync(a => a.ArtId == id);

        private static List<int> Granted(Artist entity) => entity.Authorities.Where(a => a.AuthStatus == 1).Select(a => a.FuncId).ToList();

        private async Task<IActionResult> EditViewAsync(Artist entity, List<int> granted)
        {
            ViewBag.Granted = granted;
            ViewBag.Functions = await Db.Functions.AsNoTracking().Where(f => f.FuncLayer == Permissions.Layer && f.FuncStatus == 1).OrderBy(f => f.FuncId).ToListAsync();
            return View("Edit", entity);
        }
    }
}
