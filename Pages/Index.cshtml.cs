using BookedAndBusy.Models;
using BookedAndBusy.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace BookedAndBusy.Pages
{
    public class IndexModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public IndexModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        public int TotalBooks { get; set; }
        public int ReadBooks { get; set; }
        public int ToBeReadBooks { get; set; }
        public int CurrentlyReadingBooks { get; set; }
        public double AverageRating { get; set; }

        public void OnGet()
        {
            TotalBooks = _context.Titles.Count();
            ReadBooks = _context.Titles.Count(t => t.ReadingStatus == ReadingStatus.Read);
            ToBeReadBooks = _context.Titles.Count(t => t.ReadingStatus == ReadingStatus.ToBeRead);
            CurrentlyReadingBooks = _context.Titles.Count(t => t.ReadingStatus == ReadingStatus.CurrentlyReading);

            var ratings = _context.Titles
                .Where(t => t.Rating.HasValue)
                .Select(t => t.Rating.Value)
                .ToList();

            AverageRating = ratings.Any() ? ratings.Average() : 0.0;
        }
    }
}