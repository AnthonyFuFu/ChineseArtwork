namespace ChineseArtwork.Areas.Admin
{
    /// <summary>
    /// 後台權限，名稱與 function 資料表第 1 層的 FUNC_NAME 相同；登入後以角色（Role）檢查。
    /// </summary>
    public static class Permissions
    {
        public const string Administration = "功能管理";
        public const string Library = "字典與詩詞管理";
        public const string Content = "展示內容管理";
        public const string People = "人員管理";
        public const string Others = "其他管理";

        /// <summary>權限在 function 資料表的層級；第 2 層是頁面，不能單獨授權</summary>
        public const string Layer = "1";

        /// <summary>側欄的分組與頁面，一組就是一項權限（總覽、我的作品與訊息不需要）；增減頁面時，ChineseArtworkSQL.sql 的 function 第 2 層要一起改</summary>
        public static readonly (string? Permission, (string Controller, string Label)[] Pages)[] Menu =
        [
            (null, [("Dashboard", "總覽"), ("MyArtwork", "我的作品"), ("Messages", "訊息")]),
            (Administration, [("Category", "作品分類"), ("Artist", "後台帳號")]),
            (Library, [("Poetry", "詩詞"), ("Author", "詩詞作者"), ("Dictionary", "文字管理"), ("Style", "書體與風格")]),
            (Content, [("Banner", "首頁輪播"), ("News", "最新消息"), ("FamousArtwork", "名作"), ("FamousArtist", "名家")]),
            (People, [("Group", "社團"), ("Member", "會員"), ("Feedback", "意見回報")]),
            (Others, [("Dynasty", "朝代"), ("Couplet", "春聯"), ("MonthAlias", "月份雅稱")]),
        ];

        /// <summary>這項權限可以使用的頁面，例如「社團、會員」</summary>
        public static string PagesOf(string permission) =>
            string.Join("、", Menu.Where(m => m.Permission == permission).SelectMany(m => m.Pages).Select(p => p.Label));
    }
}
