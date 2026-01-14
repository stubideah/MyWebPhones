using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebPhonesApp.Data;

namespace MyWebPhonesApp.Controllers
{
    public class DetailController: Controller
    {
        private readonly AppDbContext _context;
        public DetailController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Show(int id)
        {
            var phone = await _context.Phones
                        .Include(p => p.Brand)
                        .Include(p => p.Category)
                        .FirstOrDefaultAsync(p => p.Id == id);
            return View(phone);
        }
    }
}
