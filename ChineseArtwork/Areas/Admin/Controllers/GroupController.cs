using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class GroupController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public GroupController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? name, string? owner, int? status)
        {
            ViewData["UserName"] = User?.Identity?.Name ?? "User";
            ViewBag.SearchName = name;
            ViewBag.SearchOwner = owner;
            ViewBag.SearchStatus = status;

            var query = _context.GroupInfos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.GroupName.Contains(name));
            if (!string.IsNullOrWhiteSpace(owner))
                query = query.Where(g => g.GroupOwner != null && g.GroupOwner.Contains(owner));
            if (status.HasValue)
                query = query.Where(g => g.GroupStatus == status.Value);

            var groups = await query.OrderBy(g => g.GroupId).ToListAsync();
            return View(groups);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GroupInfo model)
        {
            ModelState.Remove("Associations");
            if (ModelState.IsValid)
            {
                _context.GroupInfos.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.GroupInfos.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GroupInfo model)
        {
            var entity = await _context.GroupInfos.FindAsync(id);
            if (entity == null) return NotFound();

            entity.GroupName = model.GroupName;
            entity.GroupDescription = model.GroupDescription;
            entity.GroupPhone = model.GroupPhone;
            entity.GroupEmail = model.GroupEmail;
            entity.GroupAddress = model.GroupAddress;
            entity.GroupOwner = model.GroupOwner;
            entity.GroupEstablishedDate = model.GroupEstablishedDate;
            entity.GroupStatus = model.GroupStatus;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
