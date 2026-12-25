using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>文字管理：字典的字，以及每個字的字形圖片</summary>
    [Authorize(Roles = Permissions.Dictionary)]
    public class DictionaryController(ChineseArtworkContext context, IImageService images) : AdminController(context)
    {
        // 資料庫預設定序會把部分罕用字視為相同，比對文字時須逐碼比對
        private const string ExactCollation = "Latin1_General_BIN2";

        [HttpGet]
        public async Task<IActionResult> Index(DictionaryFilter filter, int page = 1)
        {
            var query = Db.Dictionaries.AsNoTracking();
            List<string> unrecorded = [];

            var characters = HanText.Characters(filter.Q).Distinct().Take(300).ToList();
            if (!string.IsNullOrWhiteSpace(filter.Q))
            {
                query = query.Where(d => characters.Contains(EF.Functions.Collate(d.DictWord, ExactCollation)));
                unrecorded = characters.Except(await query.Select(d => d.DictWord).ToListAsync()).ToList();
            }
            if (filter.RadicalId != null) query = query.Where(d => d.RadicalId == filter.RadicalId);
            if (filter.Strokes != null) query = query.Where(d => d.DictTatolStrokes == filter.Strokes);
            if (filter.MissingStyleId != null) query = query.Where(d => d.DictionaryPics.All(p => p.StyleId != filter.MissingStyleId));
            if (filter.NoDescription) query = query.Where(d => d.DictDescription == null || d.DictDescription == "");

            await FillRadicalsAsync();
            return View(new DictionaryListViewModel
            {
                Filter = filter,
                Styles = await StylesAsync(),
                Unrecorded = unrecorded,
                Rows = await PageAsync(query
                    .OrderBy(d => d.DictTatolStrokes).ThenBy(d => d.DictId)
                    .Select(d => new DictionaryRow
                    {
                        Id = d.DictId,
                        Word = d.DictWord,
                        Radical = d.Radical.RadicalWord,
                        Strokes = d.DictTatolStrokes,
                        HasDescription = d.DictDescription != null && d.DictDescription != "",
                        Glyphs = d.DictionaryPics.OrderBy(p => p.DictPicSort).Select(p => new GlyphItem(p.StyleId, p.DictPicture)).ToList()
                    }), page)
            });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id, string? word)
        {
            var entity = id == null ? new Dictionary { DictWord = word ?? "" } : await FindAsync(id.Value);
            return entity == null ? NotFound() : await EditViewAsync(entity);
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Save(int? id)
        {
            var entity = id == null ? new Dictionary() : await FindAsync(id.Value);
            if (entity == null) return NotFound();

            var isValid = await BindAsync(entity, "DictWord", "RadicalId", "DictStrokes", "DictTatolStrokes", "DictDescription");
            var word = entity.DictWord ?? "";
            if (HanText.Characters(word).Count() != 1 || HanText.Characters(word).First() != word)
                ModelState.AddModelError("DictWord", "請輸入一個漢字");
            else if (await Db.Dictionaries.AnyAsync(d => d.DictId != entity.DictId && EF.Functions.Collate(d.DictWord, ExactCollation) == word))
                ModelState.AddModelError("DictWord", $"字典已經有「{word}」");
            if (!isValid || !ModelState.IsValid) return await EditViewAsync(entity);

            if (id == null) Db.Add(entity);
            await Db.SaveChangesAsync();
            Notify(id == null ? $"已新增「{word}」，接著可以上傳字形" : $"已儲存「{word}」");
            return RedirectToAction("Edit", new { id = entity.DictId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await FindAsync(id);
            if (entity == null) return NotFound();
            Db.RemoveRange(entity.DictionaryPics);
            Db.Remove(entity);
            await Db.SaveChangesAsync();
            Notify($"已刪除「{entity.DictWord}」與 {entity.DictionaryPics.Count} 張字形");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddGlyphs(int id, int styleId, string? author, List<IFormFile> files)
        {
            var entity = await FindAsync(id);
            var style = await Db.Styles.FindAsync(styleId);
            if (entity == null || style == null) return NotFound();

            // 全部檢查過才開始存，避免只存到一半
            foreach (var file in files)
            {
                if (await images.FindProblemAsync(file) is not { } problem) continue;
                Warn($"{file.FileName}：{problem}。這次沒有上傳任何圖片");
                return RedirectToAction("Edit", new { id });
            }

            var folder = $"dictionary/{entity.DictWord}/{style.StyleName}";
            var number = entity.DictionaryPics.Where(p => p.StyleId == styleId).Select(p => NumberOf(p.DictImage)).DefaultIfEmpty().Max();
            var sort = entity.DictionaryPics.Max(p => p.DictPicSort) ?? 0;
            foreach (var file in files)
            {
                var path = await StoreNextAsync(file);
                Db.Add(new DictionaryPic
                {
                    DictId = id,
                    StyleId = styleId,
                    DictPicSort = ++sort,
                    DictName = string.IsNullOrWhiteSpace(author) ? "佚名" : author.Trim(),
                    DictPicture = path,
                    DictCachePicture = path,
                    DictImage = Path.GetFileName(path),
                    DictCreateBy = UserName,
                    DictCreateDate = DateTime.Now,
                    DictUpdateBy = UserName,
                    DictUpdateDate = DateTime.Now
                });
            }
            await Db.SaveChangesAsync();
            Notify($"已上傳 {files.Count} 張「{entity.DictWord}」的{style.StyleName}");
            return RedirectToAction("Edit", new { id });

            // 檔名規則 {字}_{書體}_{編號}；刪除字形時保留圖檔，編號可能已被用掉，往後找下一個
            async Task<string> StoreNextAsync(IFormFile file)
            {
                while (true)
                {
                    try
                    {
                        return await images.StoreAsync(file, folder, $"{entity.DictWord}_{style.StyleName}_{++number}");
                    }
                    catch (IOException) when (number < 999)
                    {
                    }
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteGlyph(int id)
        {
            var glyph = await Db.DictionaryPics.Include(p => p.Style).FirstOrDefaultAsync(p => p.DictPicId == id);
            if (glyph == null) return NotFound();
            Db.Remove(glyph);
            await Db.SaveChangesAsync();
            Notify($"已刪除一張{glyph.Style.StyleName}字形");
            return RedirectToAction("Edit", new { id = glyph.DictId });
        }

        private static int NumberOf(string? fileName) =>
            int.TryParse(Path.GetFileNameWithoutExtension(fileName)?.Split('_').Last(), out var number) ? number : 0;

        private Task<Dictionary?> FindAsync(int id) =>
            Db.Dictionaries.Include(d => d.DictionaryPics.OrderBy(p => p.DictPicSort)).FirstOrDefaultAsync(d => d.DictId == id);

        private async Task<IActionResult> EditViewAsync(Dictionary entity)
        {
            await FillRadicalsAsync();
            var siblings = Db.Dictionaries.AsNoTracking().Where(d => d.RadicalId == entity.RadicalId && entity.DictId != 0);
            return View("Edit", new DictionaryEditViewModel
            {
                Word = entity,
                Styles = await StylesAsync(),
                Previous = await siblings.Where(d => d.DictId < entity.DictId).OrderByDescending(d => d.DictId).FirstOrDefaultAsync(),
                Next = await siblings.Where(d => d.DictId > entity.DictId).OrderBy(d => d.DictId).FirstOrDefaultAsync()
            });
        }

        /// <summary>字典使用的書體，依字典裡的排列位置（甲骨 → 印篆）</summary>
        private Task<List<Style>> StylesAsync() => Db.Styles.AsNoTracking()
            .Where(s => s.DictionaryPics.Any() || (s.Cat.CatCode == "calligraphy" && s.StyleStatus == 1))
            .OrderBy(s => s.DictionaryPics.Average(p => (double?)p.DictPicSort) ?? double.MaxValue).ThenBy(s => s.StyleId)
            .ToListAsync();

        private async Task FillRadicalsAsync() => ViewBag.Radicals = (await Db.Radicals.AsNoTracking()
                .OrderBy(r => r.RadicalStrokes).ThenBy(r => r.RadicalSort).ToListAsync())
            .GroupBy(r => r.RadicalStrokes)
            .SelectMany(g =>
            {
                var group = new SelectListGroup { Name = $"{g.Key} 畫" };
                return g.Select(r => new SelectListItem(r.RadicalWord.Replace(",", " "), r.RadicalId.ToString()) { Group = group });
            }).ToList();
    }
}
