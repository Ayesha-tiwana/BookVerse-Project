
using BookVerse.Data;
using BookVerse.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookVerse.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string CurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // Display only current customer's cart
        public async Task<IActionResult> Index()
        {
            string userId = CurrentUserId();

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Book)
                .ToListAsync();

            return View(cartItems);
        }

        // Add Book to Cart with stock validation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int bookId, int quantity = 1)
        {
            string userId = CurrentUserId();

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null)
                return NotFound();

            if (book.StockQuantity <= 0)
            {
                TempData["Error"] = "Sorry! This book is currently out of stock.";
                return RedirectToAction(nameof(Index));
            }

            if (quantity < 1)
                quantity = 1;

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.BookId == bookId && c.UserId == userId);

            int currentQuantity = cartItem?.Quantity ?? 0;

            if (currentQuantity + quantity > book.StockQuantity)
            {
                TempData["Error"] =
                    $"Only {book.StockQuantity} copies of {book.Title} are available.";

                return RedirectToAction(nameof(Index));
            }

            if (currentQuantity + quantity > 20)
            {
                TempData["Error"] =
                    "Maximum 20 copies of a book can be added to the cart.";

                return RedirectToAction(nameof(Index));
            }

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    BookId = bookId,
                    Title = book.Title,
                    Quantity = quantity,
                    UserId = userId
                };

                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Book successfully added to your cart!";

            return RedirectToAction(nameof(Index));
        }

        // Increase Quantity with stock validation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Increase(int id)
        {
            string userId = CurrentUserId();

            var item = await _context.CartItems
                .Include(c => c.Book)
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.UserId == userId);

            if (item != null && item.Book != null)
            {
                if (item.Quantity >= item.Book.StockQuantity)
                {
                    TempData["Error"] =
                        $"Only {item.Book.StockQuantity} copies of {item.Book.Title} are available.";
                }
                else if (item.Quantity >= 20)
                {
                    TempData["Error"] =
                        "Maximum 20 copies of a book can be added to the cart.";
                }
                else
                {
                    item.Quantity++;
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cart quantity updated.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // Decrease Quantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decrease(int id)
        {
            string userId = CurrentUserId();

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.UserId == userId);

            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _context.CartItems.Remove(item);
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Remove Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            string userId = CurrentUserId();

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.UserId == userId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Book removed from your cart.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
