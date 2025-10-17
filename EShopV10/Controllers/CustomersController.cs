using Microsoft.AspNetCore.Mvc;
using EShopV10.Models;
using System.Linq;

namespace EShopV10.Controllers
{
    public class CustomersController : Controller
    {
        private readonly EShopDbContext _context;

        public CustomersController(EShopDbContext context)
        {
            _context = context;
        }

        // Hiển thị toàn bộ khách hàng
        public IActionResult Index()
        {
            var customers = _context.Customers
                                    .OrderBy(c => c.Name)
                                    .ToList();
            return View(customers);
        }

        // Lọc theo City
        public IActionResult FilterByCity(string city)
        {
            if (string.IsNullOrEmpty(city))
                city = "New York";

            var filtered = _context.Customers
                                   .Where(c => c.City == city)
                                   .ToList();
            ViewBag.City = city;
            return View(filtered);
        }

        // Nhóm theo City
        public IActionResult GroupByCity()
        {
            var groups = _context.Customers
                                 .GroupBy(c => c.City)
                                 .Select(g => new
                                 {
                                     City = g.Key,
                                     Count = g.Count()
                                 })
                                 .ToList();

            return View(groups);
        }

        // Tìm kiếm theo tên
        public IActionResult Search(string keyword)
        {
            var result = _context.Customers
                                 .Where(c => c.Name.Contains(keyword))
                                 .OrderBy(c => c.Name)
                                 .ToList();
            ViewBag.Keyword = keyword;
            return View("Index", result);
        }
    }
}
