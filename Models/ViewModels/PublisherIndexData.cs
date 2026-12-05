using Bozga_Marius_Lab2.Models;

namespace Bozga_Marius_Lab2.Models.ViewModels
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; } = default!;
        public IEnumerable<Book>? Books { get; set; }
    }
}