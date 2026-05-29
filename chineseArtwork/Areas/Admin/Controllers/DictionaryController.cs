using chineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace chineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DictionaryController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public DictionaryController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? word, int? radicalId, int? strokes)
        {
            ViewData["UserName"] = User?.Identity?.Name ?? "User";
            ViewBag.SearchWord = word;
            ViewBag.SearchRadicalId = radicalId;
            ViewBag.SearchStrokes = strokes;
            ViewBag.Radicals = await _context.Radicals.OrderBy(r => r.RadicalSort).ToListAsync();

            var query = _context.Dictionaries
                .Include(d => d.Radical)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(word))
                query = query.Where(d => d.DictWord.Contains(word));
            if (radicalId.HasValue)
                query = query.Where(d => d.RadicalId == radicalId.Value);
            if (strokes.HasValue)
                query = query.Where(d => d.DictStrokes == strokes.Value);

            var dictionaries = await query.OrderBy(d => d.DictTatolStrokes).ThenBy(d => d.DictWord).ToListAsync();
            return View(dictionaries);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Radicals = await _context.Radicals.OrderBy(r => r.RadicalSort).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.Dictionary model)
        {
            ModelState.Remove("Radical");
            ModelState.Remove("DictionaryPics");
            if (ModelState.IsValid)
            {
                _context.Dictionaries.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Radicals = await _context.Radicals.OrderBy(r => r.RadicalSort).ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.Dictionaries.FindAsync(id);
            if (entity == null) return NotFound();
            ViewBag.Radicals = await _context.Radicals.OrderBy(r => r.RadicalSort).ToListAsync();
            ViewBag.Styles = await _context.Styles
                .Where(s => s.CatId == 2 && s.StyleStatus == 1)
                .OrderBy(s => s.StyleId)
                .ToListAsync();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Models.Dictionary model)
        {
            var entity = await _context.Dictionaries.FindAsync(id);
            if (entity == null) return NotFound();

            entity.DictWord = model.DictWord;
            entity.RadicalId = model.RadicalId;
            entity.DictDescription = model.DictDescription;
            entity.DictStrokes = model.DictStrokes;
            entity.DictTatolStrokes = model.DictTatolStrokes;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
