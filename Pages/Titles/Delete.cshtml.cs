using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Pages.Titles
{
    public class DeleteModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public DeleteModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Title Title { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var title = await _context.Titles
                .Include(t => t.Author)
                .FirstOrDefaultAsync(t => t.TitleId == id);

            if (title == null)
                return NotFound();

            Title = title;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var title = await _context.Titles.FindAsync(id);

            if (title != null)
            {
                _context.Titles.Remove(title);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
