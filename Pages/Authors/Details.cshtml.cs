using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Pages.Authors
{
    public class DetailsModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public DetailsModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        public Author Author { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors
                .Include(a => a.Titles)
                .FirstOrDefaultAsync(a => a.AuthorId == id);

            if (author == null)
                return NotFound();

            Author = author;
            return Page();
        }
    }
}
