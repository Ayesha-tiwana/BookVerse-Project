
using BookVerse.Data;
using BookVerse.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookVerse.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Checkout Page
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Book)
                .ToListAsync();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.CartItems = cartItems;
            ViewBag.TotalAmount = cartItems.Sum(c =>
                (c.Book?.Price ?? 0) * c.Quantity);

            return View(new Order());
        }

        // Place Order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Order order)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Book)
                .ToListAsync();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CartItems = cartItems;
                ViewBag.TotalAmount = cartItems.Sum(c =>
                    (c.Book?.Price ?? 0) * c.Quantity);

                return View(order);
            }

            // Validate stock before placing order
            foreach (var item in cartItems)
            {
                if (item.Book == null)
                {
                    ModelState.AddModelError("",
                        "A book in your cart is no longer available.");
                    break;
                }

                if (item.Quantity <= 0 ||
                    item.Book.StockQuantity < item.Quantity)
                {
                    ModelState.AddModelError("",
                        $"Insufficient stock for {item.Book.Title}. " +
                        $"Available quantity: {item.Book.StockQuantity}.");

                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CartItems = cartItems;
                ViewBag.TotalAmount = cartItems.Sum(c =>
                    (c.Book?.Price ?? 0) * c.Quantity);

                return View(order);
            }

            // Save order and reduce stock together
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            order.UserId = userId;
            order.PaymentMethod = "Cash on Delivery";
            order.OrderStatus = "Pending";
            order.OrderDate = DateTime.Now;

            order.TotalAmount = cartItems.Sum(c =>
                (c.Book?.Price ?? 0) * c.Quantity);

            order.OrderItems = cartItems.Select(c => new OrderItem
            {
                BookId = c.BookId,
                BookTitle = c.Book?.Title ?? c.Title,
                Price = c.Book?.Price ?? 0,
                Quantity = c.Quantity
            }).ToList();

            foreach (var item in cartItems)
            {
                item.Book!.StockQuantity -= item.Quantity;
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction(
                nameof(Confirmation),
                new { id = order.Id });
        }

        // Order Confirmation
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o =>
                    o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
