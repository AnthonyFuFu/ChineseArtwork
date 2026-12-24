using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ChineseArtwork.Models;

namespace ChineseArtwork.Pages.Member
{
    public class DetailsModel : PageModel
    {
        private readonly ChineseArtwork.Models.ChineseArtworkContext _context;

        public DetailsModel(ChineseArtwork.Models.ChineseArtworkContext context)
        {
            _context = context;
        }

        public ChineseArtwork.Models.Member Member { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members.FirstOrDefaultAsync(m => m.MemId == id);
            if (member == null)
            {
                return NotFound();
            }
            else
            {
                Member = member;
            }
            return Page();
        }
    }
}
