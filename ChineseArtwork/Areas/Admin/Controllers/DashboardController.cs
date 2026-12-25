using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    public class DashboardController(ChineseArtworkContext context) : AdminController(context)
    {
        [HttpGet]
        public async Task<IActionResult> Index(int? days)
        {
            var contributions = await Contributions.CountAsync(Db, days is > 0 ? DateTime.Now.AddDays(-days.Value) : null);

            var styles = await Db.Styles
                .Where(s => s.DictionaryPics.Any() || (s.Cat.CatCode == "calligraphy" && s.StyleStatus == 1))
                .Select(s => new
                {
                    s.StyleId,
                    s.StyleName,
                    Characters = s.DictionaryPics.Select(p => p.DictId).Distinct().Count(),
                    Glyphs = s.DictionaryPics.Count(),
                    // 以書體在字典裡的排列位置（甲骨 → 印篆）排序，還沒收錄的在最後
                    Order = s.DictionaryPics.Average(p => (double?)p.DictPicSort) ?? double.MaxValue
                })
                .OrderBy(s => s.Order).ThenBy(s => s.StyleId)
                .ToListAsync();

            var words = (await Db.Dictionaries.Select(d => d.DictWord).ToListAsync()).ToHashSet();
            var used = (await Db.Poetries.Select(p => p.PoetryContent).ToListAsync())
                .SelectMany(HanText.Characters)
                .GroupBy(character => character)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToList();

            return View(new DashboardViewModel
            {
                Characters = words.Count,
                Glyphs = styles.Sum(s => s.Glyphs),
                Poems = await Db.Poetries.CountAsync(),
                Authors = await Db.Authors.CountAsync(),
                Days = days,
                Contributors = contributions.Where(c => c.Name != Contributions.Import).ToList(),
                Imported = contributions.Where(c => c.Name == Contributions.Import).Sum(c => c.Total),
                Styles = styles.Select(s => new StyleCoverage(s.StyleId, s.StyleName, s.Characters, s.Glyphs)).ToList(),
                WithoutDescription = await Db.Dictionaries.CountAsync(d => d.DictDescription == null || d.DictDescription == ""),
                Dynasties = await Db.Dynasties
                    .OrderBy(d => d.DynastySort)
                    .Select(d => new DynastyCount(d.DynastyId, d.DynastyName, d.Authors.Count(), d.Authors.SelectMany(a => a.Poetries).Count()))
                    .ToListAsync(),
                Categories = (await Db.Poetries
                        .Where(p => p.PoetryCategory != null && p.PoetryCategory != "")
                        .GroupBy(p => p.PoetryCategory!)
                        .Select(g => new { g.Key, Count = g.Count() })
                        .OrderByDescending(g => g.Count).ThenBy(g => g.Key)
                        .Take(8)
                        .ToListAsync())
                    .Select(g => new CategoryCount(g.Key, g.Count)).ToList(),
                WithoutTranslation = await Db.Poetries.CountAsync(p => p.PoetryTranslation == null),
                WithoutAnalysis = await Db.Poetries.CountAsync(p => p.PoetryAnalysis == null),
                PoemCharacters = used.Count,
                MissingCharacters = used.Where(character => !words.Contains(character)).ToList()
            });
        }
    }
}
