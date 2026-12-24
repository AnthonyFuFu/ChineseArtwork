using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>各朝代詩詞（公開查詢）</summary>
[Route("api/[controller]")]
[ApiController]
public class PoetryController : ControllerBase
{
    private readonly ChineseArtworkContext _context;

    public PoetryController(ChineseArtworkContext context)
    {
        _context = context;
    }

    /// <summary>朝代 → 作者 → 詩詞；沒有詩詞的朝代與作者不列出</summary>
    [HttpGet]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetPoetry()
    {
        var dynasties = await _context.Dynasties.AsNoTracking()
            .Where(d => d.Authors.Any(a => a.Poetries.Any()))
            .OrderBy(d => d.DynastySort).ThenBy(d => d.DynastyId)
            .Select(d => new
            {
                Id = d.DynastyId,
                Name = d.DynastyName,
                Description = d.DynastyDescription,
                Authors = d.Authors
                    .Where(a => a.Poetries.Any())
                    .OrderBy(a => a.AuthorId)
                    .Select(a => new
                    {
                        Id = a.AuthorId,
                        Name = a.AuthorName,
                        CourtesyName = a.AuthorCourtesyName,
                        PseudonymName = a.AuthorPseudonymName,
                        Description = a.AuthorDescription,
                        Poems = a.Poetries
                            .OrderBy(p => p.PoetryId)
                            .Select(p => new
                            {
                                Id = p.PoetryId,
                                Title = p.PoetryTitle,
                                Content = p.PoetryContent ?? "",
                                Category = p.PoetryCategory
                            })
                            .ToList()
                    })
                    .ToList()
            })
            .AsSplitQuery()
            .ToListAsync();
        return Ok(dynasties);
    }
}
