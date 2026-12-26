using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>駐站藝術家（公開查詢）：在後台選擇公開的帳號與展示中的作品，不含聯絡資料</summary>
[Route("api/resident-artist")]
[ApiController]
public class ResidentArtistController(ChineseArtworkContext context) : ControllerBase
{
    [HttpGet]
    [ResponseCache(Duration = 30)]
    public async Task<IActionResult> Get() => Ok(await context.Artists.AsNoTracking()
        .Where(a => a.ArtStatus == 1 && a.ArtIsPublic == 1)
        .OrderBy(a => a.ArtId)
        .Select(a => new
        {
            Id = a.ArtId,
            Name = a.ArtName,
            CourtesyName = a.ArtCourtesyName,
            PseudonymName = a.ArtPseudonymName,
            Bio = a.ArtDescription,
            ImageUrl = a.ArtPicture,
            Works = a.Artworks.Where(w => w.AwStatus == 1 && w.AwIsDel == 0)
                .OrderByDescending(w => w.AwIsForSale == 1).ThenByDescending(w => w.AwId)
                .Select(w => new
                {
                    Id = w.AwId,
                    Title = w.AwTitle,
                    Description = w.AwDescription,
                    Category = w.Cat.CatName,
                    Style = w.Style.StyleName,
                    Dimension = w.AwDimension,
                    Year = w.AwCreated == null ? (int?)null : w.AwCreated.Value.Year,
                    // 只展示的作品不公開價格
                    Price = w.AwIsForSale == 1 ? w.AwPrice : (decimal?)null,
                    Sale = w.AwIsForSale == 1 ? "available" : w.AwIsForSale == 2 ? "sold" : "none",
                    Images = w.ArtworkPics.Where(p => p.AwPicture != null).OrderBy(p => p.AwPicSort).Select(p => p.AwPicture!).ToList()
                }).ToList()
        })
        .AsSplitQuery()
        .ToListAsync());
}
