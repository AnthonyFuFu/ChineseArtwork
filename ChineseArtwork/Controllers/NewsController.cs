using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>最新消息與首頁橫幅（公開查詢，只回傳上架中的資料）</summary>
[Route("api/[controller]")]
[ApiController]
public class NewsController : ControllerBase
{
    private readonly ChineseArtworkContext _context;

    public NewsController(ChineseArtworkContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ResponseCache(Duration = 60)]
    public async Task<IActionResult> GetNews()
    {
        var news = await Published().OrderBy(n => n.NewsId).ToListAsync();
        return Ok(news.Select(n => new
        {
            Id = n.NewsId,
            Title = n.NewsName,
            Content = n.NewsSummary ?? "",
            Type = n.NewsType ?? "news",
            Date = (n.NewsStart ?? n.NewsCreateDate)?.ToString("yyyy-MM-dd"),
            ImageUrl = n.NewsPicture,
            LinkText = n.NewsLinkText,
            // 內文每一行是一個段落
            Body = n.NewsContent.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        }));
    }

    [HttpGet("banners")]
    [ResponseCache(Duration = 60)]
    public async Task<IActionResult> GetBanners()
    {
        var banners = await Published()
            .SelectMany(n => n.Banners)
            .OrderBy(b => b.BanId)
            .Select(b => new
            {
                Id = b.BanId,
                b.NewsId,
                Title = b.BanTitle ?? b.News.NewsName,
                Subtitle = b.BanSubtitle,
                Description = b.BanDescription,
                ImageUrl = b.BanPicture,
                ButtonText = b.BanButtonText,
                Alignment = b.BanAlignment
            })
            .ToListAsync();
        return Ok(banners);
    }

    private IQueryable<News> Published()
    {
        var now = DateTime.Now;
        return _context.News.AsNoTracking().Where(n => n.NewsStatus == 1
            && (n.NewsStart == null || n.NewsStart <= now)
            && (n.NewsEnd == null || n.NewsEnd >= now));
    }
}
