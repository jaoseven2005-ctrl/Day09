using EShopV10;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EShopV10.Controllers
{
    public class HomeController : Controller
    {
        private readonly EShopDbContext _context;

        public HomeController(EShopDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var customers = _context.Customers.OrderBy(c => c.Name).ToList();
            return View(customers);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
