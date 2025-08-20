using System.ComponentModel.DataAnnotations;

namespace labTask06_01_Alvee.Models
{
    public class Customers
    {
        [Key]
        public int CustomerId { get; set; }

        public string? CustomerName { get; set; }

        public string? Contact { get; set; }

        public ICollection<Orders> Orders { get; set; } = new List<Orders>();

    }
}