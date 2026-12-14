using BookJourney.Data;
using BookJourney.Enums;
using BookJourney.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookJourney.Controllers
{
    [Authorize(Roles = "Reader")]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var myReviews = await _context.Reviews
                .Where(r => r.UserId == userId)
                .Include(r => r.Book)
                .OrderByDescending(r => r.PublishedOn)
                .ToListAsync();

            return View(myReviews);
        }

        // GET: Reviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var review = await _context.Reviews
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (review == null) return NotFound();

            return View(review);
        }

        // GET: Reviews/Create
        public async Task<IActionResult> Create(int? bookId)
        {
            var userId = _userManager.GetUserId(User);

            var finishedBooks = await _context.Books
                .Where(b => b.UserId == userId && b.Status == ReadingStatus.Finished)
                .OrderBy(b => b.Title)
                .ToListAsync();

            ViewData["HasFinishedBooks"] = finishedBooks.Any();

            // 🔹 подаваме избраната книга, ако има bookId
            ViewBag.BookId = new SelectList(finishedBooks, "Id", "Title", bookId);

            // 🔹 подаваме и заглавието (за показване вместо dropdown)
            if (bookId.HasValue)
            {
                ViewBag.SelectedBookTitle = finishedBooks
                    .FirstOrDefault(b => b.Id == bookId.Value)?.Title;
            }

            // 🔹 ако имаш Review модел – сетваме BookId
            return View(new Review
            {
                BookId = bookId ?? 0
            });
        }


        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Text,Rating")] Review review)
        {
            var userId = _userManager.GetUserId(User);

            // server-side полета
            review.UserId = userId;
            review.PublishedOn = DateTime.UtcNow;

            // махаме от валидация navigation/сървърни полета
            ModelState.Remove(nameof(Review.UserId));
            ModelState.Remove(nameof(Review.Book));
            ModelState.Remove(nameof(Review.PublishedOn));

            // ✅ Полево валидиране за BookId
            if (review.BookId <= 0)
            {
                ModelState.AddModelError(nameof(Review.BookId), "Моля, изберете книга.");
            }
            else
            {
                // ✅ Зареждаме книгата на текущия user
                var book = await _context.Books
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == review.BookId && b.UserId == userId);

                if (book == null)
                {
                    ModelState.AddModelError(nameof(Review.BookId), "Невалидна книга.");
                }
                else if (book.Status != ReadingStatus.Finished)
                {
                    ModelState.AddModelError("", "Можеш да добавиш рецензия само за прочетена книга.");
                }
            }

            // ✅ Дубликат ревю за същата книга
            bool already = await _context.Reviews.AnyAsync(r =>
                r.UserId == userId && r.BookId == review.BookId);

            if (already)
                ModelState.AddModelError("", "Вече имаш рецензия за тази книга.");

            // Ако има грешки -> връщаме view + dropdown
            if (!ModelState.IsValid)
            {
                var finishedBooks = await _context.Books
                    .Where(b => b.UserId == userId && b.Status == ReadingStatus.Finished)
                    .OrderBy(b => b.Title)
                    .ToListAsync();

                ViewData["HasFinishedBooks"] = finishedBooks.Any();
                ViewBag.BookId = new SelectList(finishedBooks, "Id", "Title", review.BookId);

                // ✅ важно за варианта със скрит BookId
                ViewBag.SelectedBookTitle = finishedBooks
                    .FirstOrDefault(b => b.Id == review.BookId)?.Title;

                return View(review);
            }


            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var review = await _context.Reviews
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (review == null) return NotFound();

            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (review == null) return NotFound();

            var bookId = review.BookId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            // After deleting, redirect back to the book details page
            return RedirectToAction("Details", "Books", new { id = bookId });
        }
    }
}
