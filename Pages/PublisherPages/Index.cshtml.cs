using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bozga_Marius_Lab2.Models;

namespace Bozga_Marius_Lab2.Pages.PublisherPages
{
    public class IndexModel : PageModel
    {
        private readonly Bozga_Marius_Lab2Context _context;

        public IndexModel(Bozga_Marius_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Publisher = await _context.Set<Publisher>().ToListAsync();
        }
    }
}
