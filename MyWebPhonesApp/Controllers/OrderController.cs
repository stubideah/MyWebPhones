using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebPhonesApp.Cart;
using MyWebPhonesApp.Data;
using MyWebPhonesApp.Extensions;
using MyWebPhonesApp.Models;

namespace MyWebPhonesApp.Controllers
{
    public class OrderController : Controller
    {
        private AppDbContext _context;
        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("CART");

            if (cart == null || !cart.Any())
                return RedirectToAction("Index", "Cart");

            return View();
        }

        [HttpPost]
        public IActionResult Checkout(string customerName, string phone, string address)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("CART");

            if (cart == null || !cart.Any())
                return RedirectToAction("Index", "Cart");

            var order = new Order
            {
                CustomerName = customerName,
                Phone = phone,
                Address = address,
                TotalPrice = cart.Sum(x => x.Price * x.Quantity)
            };

            foreach (var item in cart)
            {
                order.Items.Add(new OrderItem()
                {
                    PhoneId = item.PhoneId,
                    PhoneName = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }
            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove("CART");

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }

        public IActionResult Success(int id)
        {
            var order = _context.Orders
                        .Include(o => o.Items)
                        .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
