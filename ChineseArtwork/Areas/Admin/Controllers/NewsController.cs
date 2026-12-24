using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class NewsController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public NewsController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? keyword, int? status)
        {
            ViewData["UserName"] = User?.Identity?.Name ?? "User";
            ViewBag.SearchKeyword = keyword;
            ViewBag.SearchStatus = status;

            var query = _context.News.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(n => n.NewsName.Contains(keyword));
            if (status.HasValue)
                query = query.Where(n => n.NewsStatus == status.Value);

            var news = await query.OrderByDescending(n => n.NewsCreateDate).ToListAsync();
            return View(news);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(News model)
        {
            ModelState.Remove("Banners");
            if (ModelState.IsValid)
            {
                model.NewsCreateBy = User?.Identity?.Name ?? "admin";
                model.NewsCreateDate = DateTime.Now;
                model.NewsUpdateBy = User?.Identity?.Name ?? "admin";
                model.NewsUpdateDate = DateTime.Now;
                _context.News.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.News.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, News model)
        {
            var entity = await _context.News.FindAsync(id);
            if (entity == null) return NotFound();

            entity.NewsName = model.NewsName;
            entity.NewsContent = model.NewsContent;
            entity.NewsStatus = model.NewsStatus;
            entity.NewsStart = model.NewsStart;
            entity.NewsEnd = model.NewsEnd;
            entity.NewsType = model.NewsType;
            entity.NewsSummary = model.NewsSummary;
            entity.NewsPicture = model.NewsPicture;
            entity.NewsLinkText = model.NewsLinkText;
            entity.NewsUpdateBy = User?.Identity?.Name ?? "admin";
            entity.NewsUpdateDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
