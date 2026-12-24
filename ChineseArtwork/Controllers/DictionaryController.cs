using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

/// <summary>書法字典（公開查詢）</summary>
[Route("api/[controller]")]
[ApiController]
public class DictionaryController : ControllerBase
{
    private const int MaxCharacters = 300;

    // 資料庫預設定序會把部分罕用字視為相同，比對文字時須逐碼比對
    private const string ExactCollation = "Latin1_General_BIN2";

    private readonly ChineseArtworkContext _context;

    public DictionaryController(ChineseArtworkContext context)
    {
        _context = context;
    }

    /// <summary>查詢 q 裡每個字的字形圖片；沒有收錄的字不會出現在結果</summary>
    [HttpGet("characters")]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetCharacters([FromQuery] string? q)
    {
        var words = (q ?? "").EnumerateRunes().Select(r => r.ToString()).Distinct().ToList();
        if (words.Count > MaxCharacters)
            return BadRequest($"At most {MaxCharacters} different characters can be queried.");

        var rows = await _context.Dictionaries.AsNoTracking()
            .Where(d => words.Contains(EF.Functions.Collate(d.DictWord, ExactCollation)))
            .Select(d => new
            {
                d.DictWord,
                d.DictDescription,
                d.DictTatolStrokes,
                Pics = d.DictionaryPics
                    .Where(p => p.DictPicture != null)
                    .OrderBy(p => p.DictPicSort)
                    .Select(p => new { p.Style.StyleName, p.DictPicture })
                    .ToList()
            })
            .ToListAsync();

        return Ok(rows.Select(d => new
        {
            Character = d.DictWord,
            Description = d.DictDescription,
            Strokes = d.DictTatolStrokes,
            // 同一書體有多張圖時以編號區分，例如「甲骨 1」「甲骨 2」
            Fonts = d.Pics.GroupBy(p => p.StyleName).SelectMany(g => g.Select((p, i) => new
            {
                Category = g.Key,
                FontName = $"{g.Key} {i + 1}",
                ImageUrl = p.DictPicture
            }))
        }));
    }

    /// <summary>字典中有圖片的書體</summary>
    [HttpGet("styles")]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetStyles()
    {
        // 以書體在字典裡的排列位置（甲骨 → 印篆）排序
        var styles = await _context.DictionaryPics.AsNoTracking()
            .GroupBy(p => p.Style.StyleName)
            .Select(g => new { Name = g.Key, Order = g.Average(p => (double?)p.DictPicSort) })
            .OrderBy(s => s.Order)
            .Select(s => s.Name)
            .ToListAsync();
        return Ok(styles);
    }

    /// <summary>214 部首與所屬的字，依部首外筆畫分組</summary>
    [HttpGet("radicals")]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetRadicals()
    {
        var radicals = await _context.Radicals.AsNoTracking()
            .OrderBy(r => r.RadicalStrokes).ThenBy(r => r.RadicalSort)
            .Select(r => new { r.RadicalId, r.RadicalWord, r.RadicalStrokes })
            .ToListAsync();
        var words = (await _context.Dictionaries.AsNoTracking()
                .OrderBy(d => d.DictId)
                .Select(d => new { d.RadicalId, d.DictWord, d.DictStrokes })
                .ToListAsync())
            .ToLookup(d => d.RadicalId);

        return Ok(radicals.Select(r =>
        {
            // RADICAL_WORD 以逗號列出部首與變形，例如「水,氵,氺」；多數字型缺 Unicode 擴充區的字，只取基本區
            var forms = r.RadicalWord.Split(',').Where(f => f.Length == 1).ToArray();
            var main = forms.Length > 0 ? forms[0] : r.RadicalWord;
            return new
            {
                Radical = main,
                Variants = string.Concat(forms.Where(f => f != main)),
                Strokes = r.RadicalStrokes,
                Count = words[r.RadicalId].Count(),
                Groups = words[r.RadicalId].GroupBy(d => d.DictStrokes).OrderBy(g => g.Key).Select(g => new
                {
                    Strokes = g.Key,
                    Characters = g.Select(d => d.DictWord)
                })
            };
        }));
    }
}
