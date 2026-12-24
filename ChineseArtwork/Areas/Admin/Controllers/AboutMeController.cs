using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AboutMeController : Controller
    {
        private readonly ChineseArtworkContext _context;

        public AboutMeController(ChineseArtworkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var artistIdStr = User.FindFirst("ArtistId")?.Value
                           ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(artistIdStr, out int artistId))
                return RedirectToAction("Login", "Account");

            var artist = await _context.Artists.FirstOrDefaultAsync(a => a.ArtId == artistId);
            if (artist == null)
                return RedirectToAction("Login", "Account");

            return View(artist);
        }
    }
}
