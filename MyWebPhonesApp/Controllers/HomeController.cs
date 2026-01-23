using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebPhonesApp.Data;
using MyWebPhonesApp.Models;
using MyWebPhonesApp.ViewModel;

namespace MyWebPhonesApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeDashboardViewModel()
            {
                LastPhones = await _context.Phones
                        .Include(p => p.Brand)
                        .Include(p => p.Category)
                        .Where(p => p.IsAvailable)
                        .OrderByDescending(p => p.Price)
                        .Take(6)
                        .ToListAsync(),

                TotalPhones = await _context.Phones.CountAsync(),
                TotalBrands = await _context.Brands.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),

            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
