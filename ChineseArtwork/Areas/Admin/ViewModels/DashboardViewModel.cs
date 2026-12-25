using ChineseArtwork.Services;

namespace ChineseArtwork.Areas.Admin.ViewModels
{
    public class DashboardViewModel
    {
        public required int Characters { get; init; }
        public required int Glyphs { get; init; }
        public required int Poems { get; init; }
        public required int Authors { get; init; }

        /// <summary>貢獻統計的天數；null 為全部</summary>
        public required int? Days { get; init; }
        public required List<Contribution> Contributors { get; init; }
        /// <summary>初始匯入的筆數，不列入排名</summary>
        public required int Imported { get; init; }

        public required List<StyleCoverage> Styles { get; init; }
        public required int WithoutDescription { get; init; }

        public required List<DynastyCount> Dynasties { get; init; }
        public required List<CategoryCount> Categories { get; init; }
        public required int WithoutTranslation { get; init; }
        public required int WithoutAnalysis { get; init; }

        /// <summary>詩詞用到的不同字數，以及其中字典還沒有的字（常用的在前）</summary>
        public required int PoemCharacters { get; init; }
        public required List<string> MissingCharacters { get; init; }
    }

    /// <summary>書體的收錄狀況：有這種書體的字數與圖片張數</summary>
    public record StyleCoverage(int Id, string Name, int Characters, int Glyphs);

    public record DynastyCount(int Id, string Name, int Authors, int Poems);

    public record CategoryCount(string Name, int Poems);
}
