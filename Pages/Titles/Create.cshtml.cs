using System.Linq;
using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookedAndBusy.Pages.Titles
{
    public class CreateModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public CreateModel(BookedAndBusyContext context)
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

        public void OnGet(int? authorId)
        {
            PopulateAuthorsDropDownList(authorId);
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

            _context.Titles.Add(Title);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
