using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace labTask06_01_Alvee.Models
{
    public class BookShop
    {
        [Key]
        public int BookShopId { get; set; }

        [Required]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public Books? Books { get; set; }

        [Required]
        public int ShopId { get; set; }

        [ForeignKey("ShopId")]
        public Shops? Shops { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public ICollection<Orders> Orders { get; set; } = new List<Orders>();
    }
}
