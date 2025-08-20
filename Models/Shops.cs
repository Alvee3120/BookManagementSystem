using System.ComponentModel.DataAnnotations;

namespace labTask06_01_Alvee.Models
{
    public class Shops
    {
        [Key]
        public int ShopId { get; set; }

        public string ShopName { get; set; } = string.Empty;


        public string? Location { get; set; }

        public ICollection<BookShop> BookShops { get; set; } = new List<BookShop>();

    }
}
