using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebPhonesApp.Data;
using MyWebPhonesApp.ViewModel;

namespace MyWebPhonesApp.Controllers
{
    public class CatalogController: Controller
    {
        private readonly AppDbContext _context;
        public CatalogController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new CatalogDashboardViewModel()
            {
                Phones = await _context.Phones
                        .Include(p => p.Brand)
                        .Include(p => p.Category)
                        .ToListAsync()
            };

            return View(model);
        }
    }
}
