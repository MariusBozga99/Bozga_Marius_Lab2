using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bozga_Marius_Lab2.Models;

namespace Bozga_Marius_Lab2.Pages.PublisherPages
{
    public class DetailsModel : PageModel
    {
        private readonly Bozga_Marius_Lab2Context _context;

        public DetailsModel(Bozga_Marius_Lab2Context context)
        {
            _context = context;
        }

        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Set<Publisher>().FirstOrDefaultAsync(m => m.ID == id);
            if (publisher == null)
            {
                return NotFound();
            }
            Publisher = publisher;
            return Page();
        }
    }
}
