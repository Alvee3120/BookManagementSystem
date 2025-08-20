using labTask06_01_Alvee.Data;
using labTask06_01_Alvee.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace labTask06_01_Alvee.Controllers
{
    public class BookShopController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BookShop
        public async Task<IActionResult> Index()
        {
            var bookShops = _context.BookShops
                .Include(bs => bs.Books)
                .Include(bs => bs.Shops);

            return View(await bookShops.ToListAsync());
        }

        // GET: BookShop/Create
        public IActionResult Create()
        {
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title");
            ViewData["ShopId"] = new SelectList(_context.Shops, "ShopId", "ShopName");
            return View();
        }

        // POST: BookShop/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookShopId,BookId,ShopId,Quantity")] BookShop bookShop)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bookShop);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", bookShop.BookId);
            ViewData["ShopId"] = new SelectList(_context.Shops, "ShopId", "ShopName", bookShop.ShopId);
            return View(bookShop);
        }
    }
}
