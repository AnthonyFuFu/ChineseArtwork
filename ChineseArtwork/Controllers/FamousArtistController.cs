using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>知名藝術家（公開查詢）</summary>
[Route("api/[controller]")]
[ApiController]
public class FamousArtistController : ControllerBase
{
    private static readonly string?[] PeriodOrder = ["ancient", "modern", "contemporary"];

    private readonly ChineseArtworkContext _context;

    public FamousArtistController(ChineseArtworkContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ResponseCache(Duration = 60)]
    public async Task<IActionResult> GetArtists()
    {
        var artists = await _context.FamousArtists.AsNoTracking().OrderBy(a => a.FmsArtId).ToListAsync();
        return Ok(artists
            .OrderBy(a => Array.IndexOf(PeriodOrder, a.FmsArtPeriod))
            .Select(a => new
            {
                Id = a.FmsArtId,
                Name = a.FmsArtName,
                Period = a.FmsArtPeriod,
                Era = a.FmsArtEra,
                Field = a.FmsArtField,
                Bio = a.FmsArtDescription,
                Works = (a.FmsArtWorks ?? "").Split('、', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
                ImageUrl = a.FmsArtPicture
            }));
    }
}
