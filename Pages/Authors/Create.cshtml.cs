using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookedAndBusy.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public CreateModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; } = default!;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Authors.Add(Author);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
