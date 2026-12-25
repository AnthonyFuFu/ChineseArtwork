using ChineseArtwork.Models;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Services
{
    /// <summary>某個人建立的資料筆數</summary>
    public record Contribution(string Name, int Glyphs, int Poems, int Artworks, int News)
    {
        public int Total => Glyphs + Poems + Artworks + News;
    }

    /// <summary>依各資料表的「建立人」統計貢獻；修改不另外計算</summary>
    public static class Contributions
    {
        /// <summary>初始資料的建立人，不是真的人，不列入排名</summary>
        public const string Import = "系統匯入";

        /// <param name="since">只算這個時間之後建立的；null 為全部</param>
        public static async Task<List<Contribution>> CountAsync(ChineseArtworkContext db, DateTime? since)
        {
            var glyphs = await CountByAsync(db.DictionaryPics.Where(p => since == null || p.DictCreateDate >= since).Select(p => p.DictCreateBy));
            var poems = await CountByAsync(db.Poetries.Where(p => since == null || p.PoetryCreateDate >= since).Select(p => p.PoetryCreateBy));
            var artworks = await CountByAsync(db.FamousArtworks.Where(a => since == null || a.FmsAwCreateDate >= since).Select(a => a.FmsAwCreateBy));
            var news = await CountByAsync(db.News.Where(n => since == null || n.NewsCreateDate >= since).Select(n => n.NewsCreateBy));

            return new[] { glyphs, poems, artworks, news }.SelectMany(counts => counts.Keys).Distinct()
                .Select(name => new Contribution(
                    name,
                    glyphs.GetValueOrDefault(name), poems.GetValueOrDefault(name),
                    artworks.GetValueOrDefault(name), news.GetValueOrDefault(name)))
                .OrderByDescending(c => c.Total).ToList();
        }

        private static Task<Dictionary<string, int>> CountByAsync(IQueryable<string> names) =>
            names.GroupBy(name => name).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count);
    }
}
