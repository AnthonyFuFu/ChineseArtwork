using ChineseArtwork.Models;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>月份、季節、節氣與每一天的雅稱（公開查詢）</summary>
[Route("api/month-alias")]
[ApiController]
public class MonthAliasController(ChineseArtworkContext context) : ControllerBase
{
    /// <summary>同一個月裡的排列順序</summary>
    private static readonly string[] Types = ["月份", "節氣", "紀日", "季節", "其他"];

    /// <summary>啟用中的雅稱，依所指的時間分組；Period 為農曆月份，不屬於某個月的則是類別（季節、其他）</summary>
    [HttpGet]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetAliases()
    {
        var aliases = await context.MonthAliases.AsNoTracking().Where(a => a.AliasStatus == 1).OrderBy(a => a.AliasId).ToListAsync();
        return Ok(aliases
            .GroupBy(a => new { a.AliasType, a.AliasMonth, a.AliasDay, a.AliasTarget })
            .OrderBy(g => g.Key.AliasMonth ?? int.MaxValue).ThenBy(g => Array.IndexOf(Types, g.Key.AliasType)).ThenBy(g => g.Key.AliasDay)
            .Select(g => new
            {
                Period = g.Key.AliasMonth is int month ? LunarDate.Month(month) : g.Key.AliasType,
                Title = g.Key.AliasType == "節氣" ? $"{g.Key.AliasTarget}節氣" : g.Key.AliasTarget,
                Names = g.Select(a => new { Name = a.AliasName, Note = a.AliasNote })
            }));
    }
}
