using System;
using System.Linq;
using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Pages.Titles
{
    public class IndexModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public IndexModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        public PagedList<Title> Titles { get; set; } = default!;

        public string CurrentSort { get; set; } = string.Empty;
        public string NameSort { get; set; } = string.Empty;
        public string RatingSort { get; set; } = string.Empty;
        public string CurrentFilter { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        public async Task OnGetAsync(string sortOrder, string currentFilter, string searchString, int? pageIndex)
        {
            CurrentSort = sortOrder;
            NameSort = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            RatingSort = sortOrder == "rating" ? "rating_desc" : "rating";

            if (searchString != null)
            {
                pageIndex = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            CurrentFilter = searchString ?? string.Empty;

            var titlesIQ = _context.Titles
                .Include(t => t.Author)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                titlesIQ = titlesIQ.Where(t =>
                    t.BookName.Contains(searchString) ||
                    t.Author!.LastName.Contains(searchString) ||
                    t.Author.FirstName.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(StatusFilter))
            {
                if (Enum.TryParse<ReadingStatus>(StatusFilter, out var status))
                {
                    titlesIQ = titlesIQ.Where(t => t.ReadingStatus == status);
                }
            }

            titlesIQ = sortOrder switch
            {
                "name_desc" => titlesIQ.OrderByDescending(t => t.BookName),
                "rating" => titlesIQ.OrderBy(t => t.Rating),
                "rating_desc" => titlesIQ.OrderByDescending(t => t.Rating),
                _ => titlesIQ.OrderBy(t => t.BookName),
            };

            int pageSize = 10;
            Titles = await PagedList<Title>.CreateAsync(
                titlesIQ.AsNoTracking(), pageIndex ?? 1, pageSize);
        }
    }
}
