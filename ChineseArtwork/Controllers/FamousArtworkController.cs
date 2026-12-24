using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>知名作品（公開查詢，只回傳展示中的作品）</summary>
[Route("api/[controller]")]
[ApiController]
public class FamousArtworkController : ControllerBase
{
    private readonly ChineseArtworkContext _context;

    public FamousArtworkController(ChineseArtworkContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ResponseCache(Duration = 60)]
    public async Task<IActionResult> GetArtworks()
    {
        var artworks = await _context.FamousArtworks.AsNoTracking()
            .Where(a => a.FmsAwStatus == 1)
            .OrderBy(a => a.FmsAwId)
            .Select(a => new
            {
                Id = a.FmsAwId,
                Title = a.FmsAwTitle,
                Category = a.Cat.CatCode,
                CategoryName = a.Cat.CatName,
                Creator = a.FmsAwCreator ?? (a.FmsArt != null ? a.FmsArt.FmsArtName : "佚名"),
                Era = a.FmsAwEra,
                Medium = a.FmsAwMedium,
                Dimension = a.FmsAwDimension,
                Collection = a.FmsAwCollection,
                ImageUrl = a.FamousArtworkPics.OrderBy(p => p.FmsAwPicSort).Select(p => p.FmsAwPicture).FirstOrDefault()
            })
            .ToListAsync();
        return Ok(artworks);
    }
}
