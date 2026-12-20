
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BookVerse.Data;
using Microsoft.EntityFrameworkCore;

namespace BookVerse.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalBooks = await _context.Books.CountAsync();

            ViewBag.TotalCategories = await _context.Categories.CountAsync();

            ViewBag.TotalOrders = await _context.Orders.CountAsync();

            ViewBag.TotalCustomers = await _context.Users
                .CountAsync(u => u.UserName != null);

            ViewBag.PendingOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Pending");

            ViewBag.TotalSales = await _context.Orders
                .Where(o => o.OrderStatus != "Cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            return View();
        }
    }
}
