using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Authorize(Roles = Permissions.People)]
    public class MemberController(ChineseArtworkContext context, IPasswordService passwords) : AdminController(context)
    {
        private const int MinPassword = 8;

        [HttpGet]
        public async Task<IActionResult> Index(string? q, int? status, int page = 1)
        {
            var query = Db.Members.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(m => m.MemName.Contains(q) || m.MemAccount.Contains(q) || m.MemEmail.Contains(q));
            if (status != null) query = query.Where(m => m.MemStatus == status);
            return View(await PageAsync(query.OrderBy(m => m.MemId), page));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var entity = id == null ? new Member { MemStatus = 1, MemVerificationStatus = 1 } : await Db.Members.FindAsync(id);
            return entity == null ? NotFound() : View(entity);
        }

        /// <param name="password">新增時必填；編輯時留空表示不修改</param>
        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id, string? password)
        {
            var entity = id == null ? new Member() : await Db.Members.FindAsync(id);
            if (entity == null) return NotFound();
            List<string> fields = ["MemName", "MemEmail", "MemPhone", "MemGender", "MemAddress", "MemBirthday", "MemStatus", "MemVerificationStatus"];
            if (id == null) fields.Add("MemAccount"); // 帳號建立後不能修改
            await BindAsync(entity, [.. fields]);

            if (string.IsNullOrEmpty(password))
            {
                if (id == null) ModelState.AddModelError("password", "必填");
            }
            else if (password.Length < MinPassword) ModelState.AddModelError("password", $"至少 {MinPassword} 個字");
            if (id == null && await Db.Members.AnyAsync(m => m.MemAccount == entity.MemAccount))
                ModelState.AddModelError("MemAccount", "這個帳號已經有人使用");
            if (!ModelState.IsValid) return View("Edit", entity);

            if (!string.IsNullOrEmpty(password)) entity.MemPassword = passwords.HashPassword(password);
            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify($"已儲存「{entity.MemName}」");
            return RedirectToAction("Edit", new { id = entity.MemId });
        }
    }
}
