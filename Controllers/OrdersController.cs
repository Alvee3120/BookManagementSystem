using labTask06_01_Alvee.Data;
using labTask06_01_Alvee.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace labTask06_01_Alvee.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = _context.Orders
                .Include(o => o.Customers)
                .Include(o => o.BookShop)
                    .ThenInclude(bs => bs.Books)
                .Include(o => o.BookShop)
                    .ThenInclude(bs => bs.Shops);

            return View(await orders.ToListAsync());
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName");

            var bookShops = _context.BookShops
                .Include(bs => bs.Books)
                .Include(bs => bs.Shops)
                .Select(bs => new
                {
                    bs.BookShopId,
                    DisplayName = bs.Books.Title + " - " + bs.Shops.ShopName
                }).ToList();

            ViewData["BookShopId"] = new SelectList(bookShops, "BookShopId", "DisplayName");

            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,Quantity,OrderDate,TotalPrice,CustomerId,BookShopId")] Orders order)
        {
            if (ModelState.IsValid)
            {
                // Convert OrderDate to UTC DateTimeOffset before saving
                order.OrderDate = order.OrderDate.ToUniversalTime();

                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName", order.CustomerId);

            var bookShops = _context.BookShops
                .Include(bs => bs.Books)
                .Include(bs => bs.Shops)
                .Select(bs => new
                {
                    bs.BookShopId,
                    DisplayName = bs.Books.Title + " - " + bs.Shops.ShopName
                }).ToList();

            ViewData["BookShopId"] = new SelectList(bookShops, "BookShopId", "DisplayName", order.BookShopId);

            return View(order);
        }
    }
}
