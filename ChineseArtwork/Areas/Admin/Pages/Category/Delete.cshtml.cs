using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Pages.Categories
{
    /// <summary>先用 GET 顯示確認畫面，按下刪除才以 POST 執行</summary>
    [Authorize(Roles = Permissions.Administration)]
    public class DeleteModel(ChineseArtworkContext context) : PageModel
    {
        public Category Category { get; private set; } = null!;
        public int Styles { get; private set; }
        public int Artworks { get; private set; }
        public bool InUse => Styles + Artworks > 0;

        [TempData]
        public string? Message { get; set; }

        public async Task<IActionResult> OnGetAsync(int id) => await LoadAsync(id) ? Page() : NotFound();

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!await LoadAsync(id)) return NotFound();
            if (InUse) return Page();

            context.Remove(Category);
            await context.SaveChangesAsync();
            Message = $"已刪除「{Category.CatName}」";
            return RedirectToPage("Index", new { id = "" });
        }

        private async Task<bool> LoadAsync(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null) return false;
            Category = category;
            Styles = await context.Styles.CountAsync(s => s.CatId == id);
            Artworks = await context.FamousArtworks.CountAsync(a => a.CatId == id) + await context.Artworks.CountAsync(a => a.CatId == id);
            return true;
        }
    }
}
