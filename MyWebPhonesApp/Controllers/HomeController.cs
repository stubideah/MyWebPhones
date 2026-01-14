using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebPhonesApp.Data;
using MyWebPhonesApp.Models;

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
            var phones = await _context.Phones
                        .Include(p => p.Brand)
                        .Include(p => p.Category)
                        .ToListAsync();

            return View(phones);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
