using System;
using System.ComponentModel.DataAnnotations;

namespace labTask06_01_Alvee.Models
{
    public class Orders
    {
        [Key]
        public int OrderId { get; set; }

        public int Quantity { get; set; }

        public DateTimeOffset OrderDate { get; set; }  // Using DateTimeOffset for timezone-aware date/time

        public decimal TotalPrice { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public Customers? Customers { get; set; }

        [Required]
        public int BookShopId { get; set; }
        public BookShop? BookShop { get; set; }
    }
}
