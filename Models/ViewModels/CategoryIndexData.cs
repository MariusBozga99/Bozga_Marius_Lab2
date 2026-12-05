using Bozga_Marius_Lab2.Models;

namespace Bozga_Marius_Lab2.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; } = default!;
        public IEnumerable<BookCategory>? BookCategories { get; set; }
    }
}