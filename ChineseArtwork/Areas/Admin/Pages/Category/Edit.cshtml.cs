using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = Permissions.Administration)]
    public class EditModel(ChineseArtworkContext context) : PageModel
    {
        [BindProperty]
        public CategoryInput Input { get; set; } = new();

        /// <summary>只供顯示，不接受表單送來的值</summary>
        public string? Code { get; private set; }

        [TempData]
        public string? Message { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            Input.Name = category.CatName;
            Code = category.CatCode;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            if (await context.Categories.AnyAsync(c => c.CatId != id && c.CatName == Input.Name))
                ModelState.AddModelError("Input.Name", $"已經有「{Input.Name}」");
            if (!ModelState.IsValid)
            {
                Code = category.CatCode;
                return Page();
            }

            category.CatName = Input.Name;
            await context.SaveChangesAsync();
            Message = $"已儲存「{category.CatName}」";
            return RedirectToPage("Index", new { id = "" });
        }
    }
}
