
using BookVerse.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookVerse.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all customer orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // Display complete order details
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Update order status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Processing",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
            {
                return BadRequest();
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // Prevent changing an already cancelled order
            if (order.OrderStatus == "Cancelled")
            {
                TempData["Error"] =
                    "This order is already cancelled. Its status cannot be changed.";

                return RedirectToAction(nameof(Details), new { id });
            }

            // Restore stock when order is cancelled
            if (status == "Cancelled")
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                foreach (var item in order.OrderItems)
                {
                    var book = await _context.Books
                        .FirstOrDefaultAsync(b => b.Id == item.BookId);

                    if (book != null)
                    {
                        book.StockQuantity += item.Quantity;
                    }
                }

                order.OrderStatus = "Cancelled";

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            else
            {
                order.OrderStatus = status;
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Order status updated successfully.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
