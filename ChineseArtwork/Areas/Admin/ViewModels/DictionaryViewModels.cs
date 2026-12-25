using ChineseArtwork.Models;

namespace ChineseArtwork.Areas.Admin.ViewModels
{
    /// <summary>文字管理的篩選條件，與網址參數同名</summary>
    public class DictionaryFilter
    {
        /// <summary>要查的字，可一次輸入多個或整句</summary>
        public string? Q { get; set; }
        public int? RadicalId { get; set; }
        public int? Strokes { get; set; }
        /// <summary>只列出缺這個書體的字</summary>
        public int? MissingStyleId { get; set; }
        public bool NoDescription { get; set; }
    }

    public class DictionaryListViewModel
    {
        public required DictionaryFilter Filter { get; init; }
        public required List<Style> Styles { get; init; }
        public required Paged<DictionaryRow> Rows { get; init; }
        /// <summary>查詢的字裡，字典還沒有的</summary>
        public required List<string> Unrecorded { get; init; }
    }

    public class DictionaryRow
    {
        public required int Id { get; init; }
        public required string Word { get; init; }
        public required string Radical { get; init; }
        public required int Strokes { get; init; }
        public required bool HasDescription { get; init; }
        public required List<GlyphItem> Glyphs { get; init; }
    }

    public record GlyphItem(int StyleId, string? Picture);

    public class DictionaryEditViewModel
    {
        public required Dictionary Word { get; init; }
        public required List<Style> Styles { get; init; }
        /// <summary>同一部首裡的前後一個字，方便連續整理</summary>
        public Dictionary? Previous { get; init; }
        public Dictionary? Next { get; init; }
    }
}
