
using BookVerse.Data;
using BookVerse.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookVerse.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Books - Search, Filter and Sort
        public async Task<IActionResult> Index(
            string searchString,
            int? categoryId,
            string sortOrder)
        {
            var books = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                books = books.Where(b =>
                    b.Title.Contains(searchString) ||
                    b.Author.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                books = books.Where(b =>
                    b.CategoryId == categoryId.Value);
            }

            switch (sortOrder)
            {
                case "price_asc":
                    books = books.OrderBy(b => b.Price);
                    break;

                case "price_desc":
                    books = books.OrderByDescending(b => b.Price);
                    break;

                case "title":
                    books = books.OrderBy(b => b.Title);
                    break;

                default:
                    books = books.OrderBy(b => b.Id);
                    break;
            }

            ViewBag.SearchString = searchString;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortOrder = sortOrder;

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name",
                categoryId
            );

            return View(await books.ToListAsync());
        }

        // GET: Books/SearchSuggestions
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            {
                return Json(new List<object>());
            }

            term = term.Trim();

            var allBooks = await _context.Books
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author
                })
                .ToListAsync();

            var results = allBooks
                .Select(book => new
                {
                    Book = book,
                    Score = Math.Min(
                        GetMatchScore(book.Title, term),
                        GetMatchScore(book.Author, term)
                    )
                })
                .Where(x => x.Score <= 2)
                .OrderBy(x => x.Score)
                .ThenBy(x => x.Book.Title)
                .Take(6)
                .Select(x => new
                {
                    id = x.Book.Id,
                    title = x.Book.Title,
                    author = x.Book.Author
                })
                .ToList();

            return Json(results);
        }

        // Calculate approximate spelling match
        private static int GetMatchScore(string text, string search)
        {
            text = text.ToLowerInvariant();
            search = search.ToLowerInvariant();

            if (text.Contains(search))
            {
                return 0;
            }

            var words = text.Split(
                new[] { ' ', '-', ':', ',' },
                StringSplitOptions.RemoveEmptyEntries
            );

            int bestScore = int.MaxValue;

            foreach (var word in words)
            {
                int score = EditDistance(word, search);

                if (score < bestScore)
                {
                    bestScore = score;
                }
            }

            return bestScore;
        }

        // Levenshtein edit distance
        private static int EditDistance(string first, string second)
        {
            int[,] distance = new int[first.Length + 1, second.Length + 1];

            for (int i = 0; i <= first.Length; i++)
                distance[i, 0] = i;

            for (int j = 0; j <= second.Length; j++)
                distance[0, j] = j;

            for (int i = 1; i <= first.Length; i++)
            {
                for (int j = 1; j <= second.Length; j++)
                {
                    int cost = first[i - 1] == second[j - 1] ? 0 : 1;

                    distance[i, j] = Math.Min(
                        Math.Min(
                            distance[i - 1, j] + 1,
                            distance[i, j - 1] + 1
                        ),
                        distance[i - 1, j - 1] + cost
                    );
                }
            }

            return distance[first.Length, second.Length];
        }

        // GET: Books/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name"
            );

            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name",
                book.CategoryId
            );

            return View(book);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name",
                book.CategoryId
            );

            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Books.Update(book);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name",
                book.CategoryId
            );

            return View(book);
        }

        // GET: Books/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
