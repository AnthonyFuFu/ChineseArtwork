using chineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace chineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class PoetryController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public PoetryController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? title, string? authorName, int? dynastyId, string? category)
        {
            ViewData["UserName"] = User?.Identity?.Name ?? "User";
            ViewBag.SearchTitle = title;
            ViewBag.SearchAuthorName = authorName;
            ViewBag.SearchDynastyId = dynastyId;
            ViewBag.SearchCategory = category;
            ViewBag.Dynasties = await _context.Dynasties.OrderBy(d => d.DynastySort).ToListAsync();

            var query = _context.Poetries
                .Include(p => p.Author)
                    .ThenInclude(a => a.Dynasty)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(p => p.PoetryTitle.Contains(title));
            if (!string.IsNullOrWhiteSpace(authorName))
                query = query.Where(p => p.Author.AuthorName.Contains(authorName));
            if (dynastyId.HasValue)
                query = query.Where(p => p.Author.DynastyId == dynastyId.Value);
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.PoetryCategory != null && p.PoetryCategory.Contains(category));

            var poetries = await query.OrderByDescending(p => p.PoetryCreateDate).ToListAsync();
            return View(poetries);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Authors = await _context.Authors
                .Include(a => a.Dynasty)
                .OrderBy(a => a.AuthorName)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Poetry model)
        {
            ModelState.Remove("Author");
            if (ModelState.IsValid)
            {
                model.PoetryCreateBy = User?.Identity?.Name ?? "admin";
                model.PoetryCreateDate = DateTime.Now;
                model.PoetryUpdateBy = User?.Identity?.Name ?? "admin";
                model.PoetryUpdateDate = DateTime.Now;
                _context.Poetries.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Authors = await _context.Authors
                .Include(a => a.Dynasty)
                .OrderBy(a => a.AuthorName)
                .ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.Poetries.FindAsync(id);
            if (entity == null) return NotFound();
            ViewBag.Authors = await _context.Authors
                .Include(a => a.Dynasty)
                .OrderBy(a => a.AuthorName)
                .ToListAsync();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Poetry model)
        {
            var entity = await _context.Poetries.FindAsync(id);
            if (entity == null) return NotFound();

            entity.PoetryTitle = model.PoetryTitle;
            entity.AuthorId = model.AuthorId;
            entity.PoetryContent = model.PoetryContent;
            entity.PoetryTranslation = model.PoetryTranslation;
            entity.PoetryAnalysis = model.PoetryAnalysis;
            entity.PoetryCategory = model.PoetryCategory;
            entity.PoetryKeywords = model.PoetryKeywords;
            entity.PoetryWordCount = model.PoetryWordCount;
            entity.PoetryUpdateBy = User?.Identity?.Name ?? "admin";
            entity.PoetryUpdateDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
