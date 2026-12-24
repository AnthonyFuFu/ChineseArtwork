using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Route("admin/[controller]")]
    public class MemberController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public MemberController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet("list")]
        public async Task<IActionResult> List(string? name, string? email, int? status)
        {
            ViewData["UserName"] = User?.Identity?.Name ?? "User";
            ViewBag.SearchName = name;
            ViewBag.SearchEmail = email;
            ViewBag.SearchStatus = status;

            var query = _context.Members.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(m => m.MemName.Contains(name));
            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(m => m.MemEmail.Contains(email));
            if (status.HasValue)
                query = query.Where(m => m.MemStatus == status.Value);

            var members = await query.OrderBy(m => m.MemId).ToListAsync();
            return View(members);
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var member = await _context.Members.FirstOrDefaultAsync(m => m.MemId == id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member model)
        {
            ModelState.Remove("Messages");
            if (ModelState.IsValid)
            {
                model.MemStatus = 1;
                model.MemVerificationStatus = 0;
                _context.Members.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View(model);
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member model)
        {
            var entity = await _context.Members.FindAsync(id);
            if (entity == null) return NotFound();

            entity.MemName = model.MemName;
            entity.MemEmail = model.MemEmail;
            entity.MemPhone = model.MemPhone;
            entity.MemGender = model.MemGender;
            entity.MemAddress = model.MemAddress;
            entity.MemBirthday = model.MemBirthday;
            entity.MemStatus = model.MemStatus;

            if (!string.IsNullOrWhiteSpace(model.MemPassword))
                entity.MemPassword = model.MemPassword;

            await _context.SaveChangesAsync();
            return RedirectToAction("List");
        }
    }
}
