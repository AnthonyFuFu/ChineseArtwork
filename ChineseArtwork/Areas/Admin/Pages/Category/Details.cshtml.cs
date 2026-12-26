using ChineseArtwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = Permissions.Administration)]
    public class DetailsModel(ChineseArtworkContext context) : PageModel
    {
        public Category Category { get; private set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var category = await context.Categories.AsNoTracking()
                .Include(c => c.Styles).Include(c => c.FamousArtworks).AsSplitQuery()
                .FirstOrDefaultAsync(c => c.CatId == id);
            if (category == null) return NotFound();
            Category = category;
            return Page();
        }
    }
}
