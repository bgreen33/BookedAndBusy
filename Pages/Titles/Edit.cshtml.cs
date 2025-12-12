using System.Linq;
using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Pages.Titles
{
    public class EditModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public EditModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Title Title { get; set; } = default!;

        public SelectList AuthorSelectList { get; set; } = default!;

        private void PopulateAuthorsDropDownList(object? selectedAuthor = null)
        {
            var authorsQuery = _context.Authors
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .Select(a => new { a.AuthorId, Name = a.FullName });

            AuthorSelectList = new SelectList(authorsQuery, "AuthorId", "Name", selectedAuthor);
        }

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
            PopulateAuthorsDropDownList(Title.AuthorId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Title.ReadingStatus == ReadingStatus.Read && !Title.Rating.HasValue)
            {
                ModelState.AddModelError("Title.Rating", "Please provide a rating for books you have read.");
            }

            if (!ModelState.IsValid)
            {
                PopulateAuthorsDropDownList(Title.AuthorId);
                return Page();
            }

            _context.Attach(Title).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Titles.Any(e => e.TitleId == Title.TitleId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("Index");
        }
    }
}
