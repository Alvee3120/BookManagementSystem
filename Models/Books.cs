using System.ComponentModel.DataAnnotations;

namespace labTask06_01_Alvee.Models
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }

        public string? Title { get; set; }

        public string? Author { get; set; }

        public double Price { get; set; }

        public string ISBN { get; set; } = string.Empty;

        public ICollection<BookShop> BookShops { get; set; } = new List<BookShop>();
    }
}
