using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Pages.Categories
{
    // 作品分類用 Razor Pages 寫，後台其他頁面用 MVC，兩種寫法可以對照：
    // MVC 由一個 Controller 處理多個畫面，資料用 View(model) 傳過去；
    // Razor Pages 每個畫面各有一個 PageModel，資料放在自己的屬性，網址就是檔案的位置。
    [Authorize(Roles = Permissions.Administration)]
    public class IndexModel(ChineseArtworkContext context) : PageModel
    {
        public record Row(int Id, string Name, string? Code, int Styles, int Artworks);

        /// <summary>網址的 ?q=；GET 預設不繫結，要用 SupportsGet 開啟</summary>
        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }

        public List<Row> Rows { get; private set; } = [];

        public async Task OnGetAsync()
        {
            var query = context.Categories.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(Q)) query = query.Where(c => c.CatName.Contains(Q) || c.CatCode!.Contains(Q));
            Rows = await query.OrderBy(c => c.CatId)
                .Select(c => new Row(c.CatId, c.CatName, c.CatCode, c.Styles.Count(), c.FamousArtworks.Count()))
                .ToListAsync();
        }
    }
}
