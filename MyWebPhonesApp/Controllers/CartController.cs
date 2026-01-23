using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MyWebPhonesApp.Cart;
using MyWebPhonesApp.Data;
using MyWebPhonesApp.Extensions;

namespace MyWebPhonesApp.Controllers
{
    public class CartController: Controller
    {
        private const string CartKey = "CART";
        private readonly AppDbContext _context;
        public CartController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int phoneId)
        {
            var phone = await _context.Phones
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.Id == phoneId && p.IsAvailable);
            if (phone == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            var existing = cart.FirstOrDefault(x => x.PhoneId == phoneId);

            if (existing != null) existing.Quantity += 1;
            else 
            {
                cart.Add(new CartItem
                {
                    PhoneId = phone.Id,
                    Name = phone.Name,
                    Price = phone.Price,
                    Quantity = 1
                });
            }

            HttpContext.Session.SetObject(CartKey, cart);

            TempData["Success"] = $"✅ {phone.Name} добавлен в корзину";

            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public IActionResult Increase(int phoneId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            var existing = cart.FirstOrDefault(x => x.PhoneId == phoneId);

            if(existing != null) existing.Quantity += 1;

            HttpContext.Session.SetObject(CartKey, cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Decrease(int phoneId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            var existing = cart.FirstOrDefault(x => x.PhoneId == phoneId);
            if (existing != null)
            {
                existing.Quantity--;

                if (existing.Quantity <= 0)
                {
                    cart.Remove(existing);
                }

                HttpContext.Session.SetObject(CartKey, cart);
            }


            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int phoneId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            cart.RemoveAll(p => phoneId == p.PhoneId);

            HttpContext.Session.SetObject(CartKey, cart);
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
