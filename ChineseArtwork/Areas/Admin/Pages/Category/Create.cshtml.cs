using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = Permissions.Administration)]
    public class CreateModel(ChineseArtworkContext context) : PageModel
    {
        /// <summary>送出表單時自動填入，驗證結果在 ModelState</summary>
        [BindProperty]
        public NewCategoryInput Input { get; set; } = new();

        /// <summary>下一個畫面上方顯示的訊息</summary>
        [TempData]
        public string? Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (await context.Categories.AnyAsync(c => c.CatName == Input.Name)) ModelState.AddModelError("Input.Name", $"已經有「{Input.Name}」");
            if (await context.Categories.AnyAsync(c => c.CatCode == Input.Code)) ModelState.AddModelError("Input.Code", "這個代碼已經有人使用");
            if (!ModelState.IsValid) return Page();

            context.Add(new Category { CatName = Input.Name, CatCode = Input.Code, CatKeyword = Input.Name, CatStatus = 1 });
            await context.SaveChangesAsync();
            Message = $"已新增「{Input.Name}」";
            return RedirectToPage("Index");
        }
    }
}
