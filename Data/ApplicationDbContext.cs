using labTask06_01_Alvee.Models;
using Microsoft.EntityFrameworkCore;

namespace labTask06_01_Alvee.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Books> Books { get; set; }
        public DbSet<Shops> Shops { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<BookShop> BookShops { get; set; }
        public DbSet<Orders> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: Fluent API for clearer relationships
            modelBuilder.Entity<BookShop>()
                .HasOne(bs => bs.Books)
                .WithMany(b => b.BookShops)
                .HasForeignKey(bs => bs.BookId);

            modelBuilder.Entity<BookShop>()
                .HasOne(bs => bs.Shops)
                .WithMany(s => s.BookShops)
                .HasForeignKey(bs => bs.ShopId);

            modelBuilder.Entity<Orders>()
                .HasOne(o => o.Customers)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<Orders>()
                .HasOne(o => o.BookShop)
                .WithMany(bs => bs.Orders)
                .HasForeignKey(o => o.BookShopId);
        }
    }
}
