using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>春聯、橫批與四字吉語（公開查詢）</summary>
[Route("api/[controller]")]
[ApiController]
public class CoupletController(ChineseArtworkContext context) : ControllerBase
{
    /// <summary>上架中的春聯；橫批與吉語只有 Upper，Lower 為 null</summary>
    [HttpGet]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetCouplets() => Ok(await context.Couplets.AsNoTracking()
        .Where(c => c.CoupletStatus == 1)
        .OrderBy(c => c.CoupletId)
        .Select(c => new
        {
            Id = c.CoupletId,
            Type = c.CoupletType,
            Upper = c.CoupletUpper,
            Lower = c.CoupletLower,
            Banner = c.CoupletBanner,
            Note = c.CoupletNote
        })
        .ToListAsync());
}
