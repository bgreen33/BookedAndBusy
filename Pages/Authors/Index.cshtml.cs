using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookedAndBusy.Data;
using BookedAndBusy.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly BookedAndBusyContext _context;

        public IndexModel(BookedAndBusyContext context)
        {
            _context = context;
        }

        public IList<Author> Authors { get; set; } = new List<Author>();

        public async Task OnGetAsync()
        {
            Authors = await _context.Authors
                .Include(a => a.Titles)
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToListAsync();
        }
    }
}
