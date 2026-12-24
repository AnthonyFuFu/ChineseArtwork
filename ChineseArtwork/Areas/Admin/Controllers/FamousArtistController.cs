using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class FamousArtistController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public FamousArtistController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? name, string? gender)
        {
            ViewData["UserName"] = User?.Identity?.Name ?? "User";
            ViewBag.SearchName = name;
            ViewBag.SearchGender = gender;

            var query = _context.FamousArtists.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(a => a.FmsArtName.Contains(name)
                    || (a.FmsArtCourtesyName != null && a.FmsArtCourtesyName.Contains(name))
                    || (a.FmsArtPseudonymName != null && a.FmsArtPseudonymName.Contains(name)));
            if (!string.IsNullOrWhiteSpace(gender))
                query = query.Where(a => a.FmsArtGender == gender);

            var artists = await query.OrderBy(a => a.FmsArtId).ToListAsync();
            return View(artists);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FamousArtist model)
        {
            ModelState.Remove("FamousArtworks");
            if (ModelState.IsValid)
            {
                _context.FamousArtists.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.FamousArtists.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FamousArtist model)
        {
            var entity = await _context.FamousArtists.FindAsync(id);
            if (entity == null) return NotFound();

            entity.FmsArtName = model.FmsArtName;
            entity.FmsArtGender = model.FmsArtGender;
            entity.FmsArtGivenName = model.FmsArtGivenName;
            entity.FmsArtCourtesyName = model.FmsArtCourtesyName;
            entity.FmsArtPseudonymName = model.FmsArtPseudonymName;
            entity.FmsArtDescription = model.FmsArtDescription;
            entity.FmsArtPeriod = model.FmsArtPeriod;
            entity.FmsArtEra = model.FmsArtEra;
            entity.FmsArtField = model.FmsArtField;
            entity.FmsArtWorks = model.FmsArtWorks;
            entity.FmsArtPicture = model.FmsArtPicture;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
