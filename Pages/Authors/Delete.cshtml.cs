using System.Linq;
using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public DeleteModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);

            if (author == null)
                return NotFound();

            Author = author;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors
                .Include(a => a.Titles)
                .FirstOrDefaultAsync(a => a.AuthorId == id);

            if (author == null)
                return NotFound();

            if (author.Titles.Any())
            {
                ModelState.AddModelError(string.Empty, "Cannot delete an author who still has books.");
                Author = author;
                return Page();
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
