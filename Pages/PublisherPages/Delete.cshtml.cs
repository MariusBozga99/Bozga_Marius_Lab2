using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bozga_Marius_Lab2.Models;

namespace Bozga_Marius_Lab2.Pages.PublisherPages
{
    public class DeleteModel : PageModel
    {
        private readonly Bozga_Marius_Lab2Context _context;

        public DeleteModel(Bozga_Marius_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Set<Publisher>().FindAsync(id);
            if (publisher != null)
            {
                Publisher = publisher;
                _context.Set<Publisher>().Remove(Publisher);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
