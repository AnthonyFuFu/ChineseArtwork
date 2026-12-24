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
    public class IndexModel : PageModel
    {
        private readonly ChineseArtwork.Models.ChineseArtworkContext _context;

        public IndexModel(ChineseArtwork.Models.ChineseArtworkContext context)
        {
            _context = context;
        }

        public IList<ChineseArtwork.Models.Member> Member { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Member = await _context.Members.ToListAsync();
        }
    }
}
