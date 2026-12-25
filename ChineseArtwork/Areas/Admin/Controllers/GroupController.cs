using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>書畫社團</summary>
    [Authorize(Roles = Permissions.Groups)]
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

        /// <param name="id">成員資料；新增時為 null</param>
        /// <param name="groupId">新增到哪個社團</param>
        [HttpGet]
        public async Task<IActionResult> EditMember(int? id, int? groupId)
        {
            var entity = id == null ? await NewMemberAsync(groupId) : await FindMemberAsync(id.Value);
            return entity == null ? NotFound() : await MemberViewAsync(entity);
        }

        [HttpPost, ActionName("EditMember")]
        public async Task<IActionResult> SaveMember(int? id, int? groupId)
        {
            var entity = id == null ? await NewMemberAsync(groupId) : await FindMemberAsync(id.Value);
            if (entity == null) return NotFound();
            List<string> fields = ["AssocRole", "AssocStatus", "AssocJoinDate", "AssocPaymentDate", "AssocValidUntil", "AssocRemark"];
            if (id == null) fields.Add("ArtId");
            await BindAsync(entity, [.. fields]);
            if (id == null && ModelState.IsValid)
            {
                if (!await Db.Artists.AnyAsync(a => a.ArtId == entity.ArtId)) ModelState.AddModelError("ArtId", "請選擇藝術家");
                else if (entity.Group.Associations.Any(a => a != entity && a.ArtId == entity.ArtId)) ModelState.AddModelError("ArtId", "這位已經是成員");
            }
            if (entity.AssocValidUntil < entity.AssocJoinDate) ModelState.AddModelError("AssocValidUntil", "不能早於入會日期");
            if (!ModelState.IsValid) return await MemberViewAsync(entity);

            if (id == null) Db.Entry(entity).State = EntityState.Added; // 只新增成員，不含連帶讀出的社團
            await Db.SaveChangesAsync();
            Notify("已儲存成員資料");
            return RedirectToAction("Edit", new { id = entity.GroupId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var entity = await FindMemberAsync(id);
            if (entity == null) return NotFound();
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已將{entity.Art.ArtName}移出「{entity.Group.GroupName}」");
            return RedirectToAction("Edit", new { id = entity.GroupId });
        }

        private async Task<Association?> NewMemberAsync(int? groupId)
        {
            var group = groupId == null ? null : await Db.GroupInfos.AsNoTracking().Include(g => g.Associations).FirstOrDefaultAsync(g => g.GroupId == groupId);
            if (group == null) return null;
            var today = DateOnly.FromDateTime(DateTime.Today);
            return new Association { GroupId = group.GroupId, Group = group, AssocStatus = 1, AssocRole = "會員", AssocJoinDate = today };
        }

        private Task<Association?> FindMemberAsync(int id) =>
            Db.Associations.Include(a => a.Art).Include(a => a.Group).FirstOrDefaultAsync(a => a.AssocId == id);

        private async Task<IActionResult> MemberViewAsync(Association entity)
        {
            if (entity.AssocId == 0)
            {
                var joined = entity.Group.Associations.Select(a => a.ArtId).ToList();
                ViewBag.Artists = (await Db.Artists.Where(a => !joined.Contains(a.ArtId)).OrderBy(a => a.ArtId).ToListAsync())
                    .Select(a => new SelectListItem($"{a.ArtName}（{a.ArtAccount}）", a.ArtId.ToString())).ToList();
            }
            return View("EditMember", entity);
        }

        private Task<GroupInfo?> FindAsync(int id) =>
            Db.GroupInfos.Include(g => g.Associations).ThenInclude(a => a.Art).FirstOrDefaultAsync(g => g.GroupId == id);
    }
}
