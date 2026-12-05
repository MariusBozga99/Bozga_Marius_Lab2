using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bozga_Marius_Lab2.Models;

namespace Bozga_Marius_Lab2.Pages.PublisherPages
{
    public class CreateModel : PageModel
    {
        private readonly Bozga_Marius_Lab2Context _context;

        public CreateModel(Bozga_Marius_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Set<Publisher>().Add(Publisher);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
