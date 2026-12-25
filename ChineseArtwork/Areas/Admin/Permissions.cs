namespace ChineseArtwork.Areas.Admin
{
    /// <summary>
    /// 後台權限，名稱與 function 資料表的 FUNC_NAME 相同；登入後以角色（Role）檢查。
    /// </summary>
    public static class Permissions
    {
        public const string Accounts = "功能管理";
        public const string Members = "會員管理";
        public const string Dictionary = "字典管理";
        public const string Artworks = "作品管理";
        public const string Groups = "藝術家管理";
        public const string Poetry = "詩詞管理";

        /// <summary>側欄的分組、頁面與所需權限</summary>
        public static readonly (string Heading, (string Controller, string Label, string? Permission)[] Items)[] Menu =
        [
            ("", [("Dashboard", "總覽", null)]),
            ("字典與詩詞",
            [
                ("Dictionary", "文字管理", Dictionary), ("Style", "書體與風格", Dictionary),
                ("Poetry", "詩詞", Poetry), ("Author", "詩詞作者", Poetry), ("Dynasty", "朝代", Poetry)
            ]),
            ("展示內容",
            [
                ("FamousArtist", "名家", Artworks), ("FamousArtwork", "名作", Artworks), ("Category", "作品分類", Artworks),
                ("News", "最新消息", Artworks), ("Banner", "首頁輪播", Artworks)
            ]),
            ("人員", [("Group", "社團", Groups), ("Member", "會員", Members), ("Artist", "後台帳號", Accounts)]),
        ];

        /// <summary>這項權限可以使用的頁面，例如「詩詞、詩詞作者、朝代」</summary>
        public static string PagesOf(string permission) =>
            string.Join("、", Menu.SelectMany(m => m.Items).Where(i => i.Permission == permission).Select(i => i.Label));
    }
}
