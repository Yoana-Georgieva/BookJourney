using BookJourney.Data;
using BookJourney.Enums;
using BookJourney.Infrastructure.Extensions;
using BookJourney.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookJourney.Controllers
{
    [Authorize(Roles = "Reader")]
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public BooksController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: Books (само моите книги)
        public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 12,
        Genre? genre = null,
        ReadingStatus? status = null,
        BookSort sort = BookSort.DateAddedDesc,
        string? search = null)

        {
            var userId = _userManager.GetUserId(User);

            var query = _context.Books
                .Where(b => b.UserId == userId);

            // ✅ Филтри
            if (genre.HasValue)
                query = query.Where(b => b.Genre == genre.Value);

            if (status.HasValue)
                query = query.Where(b => b.Status == status.Value);

            // ✅ Търсене
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(b =>
                    b.Title.Contains(term) ||
                    b.Author.Contains(term));
            }


            // ✅ Сортиране (важно: преди paging)
            query = sort switch
            {
                BookSort.TitleAsc => query.OrderBy(b => b.Title),
                BookSort.TitleDesc => query.OrderByDescending(b => b.Title),
                BookSort.AuthorAsc => query.OrderBy(b => b.Author),
                BookSort.AuthorDesc => query.OrderByDescending(b => b.Author),
                _ => query.OrderByDescending(b => b.DateAdded)
            };

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var books = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new BooksIndexVM
            {
                Books = books,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,

                Genre = genre,
                Status = status,

                // ✅ запази текущото сортиране
                Sort = sort,

                // ✅ запази текущото търсене
                Search = search,

                // ✅ опции за dropdown
                SortOptions = new List<SelectListItem>
                {
                    new() { Value = BookSort.DateAddedDesc.ToString(), Text = "Най-нови", Selected = sort == BookSort.DateAddedDesc },
                    new() { Value = BookSort.TitleAsc.ToString(), Text = "Заглавие (А-Я)", Selected = sort == BookSort.TitleAsc },
                    new() { Value = BookSort.TitleDesc.ToString(), Text = "Заглавие (Я-А)", Selected = sort == BookSort.TitleDesc },
                    new() { Value = BookSort.AuthorAsc.ToString(), Text = "Автор (А-Я)", Selected = sort == BookSort.AuthorAsc },
                    new() { Value = BookSort.AuthorDesc.ToString(), Text = "Автор (Я-А)", Selected = sort == BookSort.AuthorDesc }
                },

                Genres = Enum.GetValues(typeof(Genre))
                    .Cast<Genre>()
                    .Select(g => new SelectListItem
                    {
                        Value = g.ToString(),
                        Text = BookJourney.Infrastructure.Extensions.EnumExtensions.GetDisplayName(g),
                        Selected = genre.HasValue && g == genre.Value
                    })
                    .ToList(),

                Statuses = Enum.GetValues(typeof(ReadingStatus))
                    .Cast<ReadingStatus>()
                    .Select(s => new SelectListItem
                    {
                        Value = s.ToString(),
                        Text = BookJourney.Infrastructure.Extensions.EnumExtensions.GetDisplayName(s),
                        Selected = status.HasValue && s == status.Value
                    })
                    .ToList()
            };

            return View(vm);
        }


        // GET: Books/Details/5 (само моя книга)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (book == null) return NotFound();

            // Notes for this book
            var notes = await _context.Notes
                .Where(n => n.BookId == book.Id)
                .OrderBy(n => n.DateCreated)
                .ToListAsync();

            // My review for this book
            var reviewEntity = await _context.Reviews
                .Where(r => r.BookId == book.Id && r.UserId == userId)
                .OrderBy(r => r.PublishedOn)
                .FirstOrDefaultAsync();

            ViewBag.Notes = notes;                 // List<Note>
            ViewBag.Review = reviewEntity?.Text;
            ViewBag.ReviewId = reviewEntity?.Id;
            ViewBag.ReviewRating = reviewEntity?.Rating;


            return View(book);
        }


        // GET: Books/Create
        public IActionResult Create()
        {
            LoadGenres();
            LoadStatuses();
            ViewBag.Statuses = Enum.GetValues(typeof(ReadingStatus))
            .Cast<ReadingStatus>()
            .Select(s => new SelectListItem
            {
                Value = s.ToString(),
                Text = EnumExtensions.GetDisplayName(s)
            })
            .ToList();

            return View(new Book { Status = ReadingStatus.Planned, PagesRead = 0 });
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,Genre,TotalPages,Status,PagesRead,CoverFile")] Book book)
        {
            var userId = _userManager.GetUserId(User);

            book.UserId = userId;
            book.DateAdded = DateTime.UtcNow;

            ApplyStatusRulesAndValidate(book);

            if (!ModelState.IsValid)
            {
                LoadGenres(book.Genre);
                LoadStatuses(book.Status);
                return View(book);
            }
            try
            {
                var coverPath = await SaveCoverAsync(book.CoverFile);
                if (coverPath != null)
                    book.CoverImagePath = coverPath;

                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("CoverFile", ex.Message);
                LoadGenres(book.Genre);
                LoadStatuses(book.Status);
                return View(book);
            }

        }

        // GET: Books/Edit/5 (само моя книга)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (book == null) return NotFound();

            LoadGenres(book.Genre);
            LoadStatuses(book.Status);

            return View(book);
        }

        // POST: Books/Edit/5 (само моя книга)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,CoverImagePath,Genre,TotalPages,Status,PagesRead,CoverFile")] Book formModel)
        {
            var userId = _userManager.GetUserId(User);

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (book == null) return NotFound();

            // обновяваме само позволените полета
            book.Title = formModel.Title;
            book.Author = formModel.Author;
            book.Genre = formModel.Genre;
            book.TotalPages = formModel.TotalPages;
            book.Status = formModel.Status;
            book.PagesRead = formModel.PagesRead;

            ApplyStatusRulesAndValidate(book);

            if (!ModelState.IsValid)
            {
                LoadGenres(book.Genre);
                LoadStatuses(book.Status);
                return View(book);
            }

            // Обработване на новата корица
            if (formModel.CoverFile != null && formModel.CoverFile.Length > 0)
            {
                try
                {
                    // Запазваме старата снимка преди да я заменим
                    var oldCoverPath = book.CoverImagePath;

                    // Запазваме новата снимка
                    var newCoverPath = await SaveCoverAsync(formModel.CoverFile);
                    if (newCoverPath != null)
                    {
                        book.CoverImagePath = newCoverPath;
                        // Трием старата снимка
                        DeleteCoverIfExists(oldCoverPath);
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("CoverFile", ex.Message);
                    LoadGenres(book.Genre);
                    LoadStatuses(book.Status);
                    return View(book);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = book.Id });
        }

        // GET: Books/Delete/5 (само моя книга)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (book == null) return NotFound();

            return View(book);
        }

        // POST: Books/Delete/5 (само моя книга)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ---------- Helpers ----------
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp" };
        private const long MaxFileSizeBytes = 30 * 1024 * 1024; // 30MB

        private async Task<string?> SaveCoverAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("Файлът е твърде голям (макс 30MB).");

            if (!AllowedContentTypes.Contains(file.ContentType))
                throw new InvalidOperationException("Позволени са само JPG, PNG или WEBP.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "covers");
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/covers/{fileName}";
        }

        private void DeleteCoverIfExists(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            // пазим се да трием само от нашата папка
            if (!relativePath.StartsWith("/uploads/covers/")) return;

            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }


        private void LoadGenres(Genre? selected = null)
        {
            ViewBag.Genres = Enum.GetValues(typeof(Genre))
                .Cast<Genre>()
                .Select(g => new SelectListItem
                {
                    Value = g.ToString(),
                    Text = EnumExtensions.GetDisplayName(g),
                    Selected = selected.HasValue && g == selected.Value
                })
                .ToList();
        }

        private void LoadStatuses(ReadingStatus? selected = null)
        {
            ViewBag.Statuses = Enum.GetValues(typeof(ReadingStatus))
                .Cast<ReadingStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = EnumExtensions.GetDisplayName(s),
                    Selected = selected.HasValue && s == selected.Value
                })
                .ToList();
        }

        private void ApplyStatusRulesAndValidate(Book book)
        {
            // махаме полетата, които идват от сървъра
            ModelState.Remove(nameof(Book.UserId));
            ModelState.Remove(nameof(Book.User));
            ModelState.Remove(nameof(Book.DateAdded));
            ModelState.Remove(nameof(Book.Reviews));

            var totalPages = book.TotalPages;

            // Planned => 0
            if (book.Status == ReadingStatus.Planned)
            {
                book.PagesRead = 0;
                return;
            }

            // Finished => TotalPages
            if (book.Status == ReadingStatus.Finished)
            {
                if (totalPages > 0)
                    book.PagesRead = totalPages;
                else
                    ModelState.AddModelError(nameof(Book.TotalPages), "Моля, задайте общ брой страници.");

                return;
            }

            // Reading => 1..TotalPages-1
            if (book.Status == ReadingStatus.Reading && totalPages > 0)
            {
                if (book.PagesRead < 1 || book.PagesRead > totalPages)
                {
                    ModelState.AddModelError(nameof(Book.PagesRead),
                        $"Прочетените страници трябва да са между 1 и {totalPages}.");
                }

                if (book.PagesRead == totalPages)
                {
                    ModelState.AddModelError(nameof(Book.PagesRead),
                        "Ако сте прочели всички страници, сменете статуса на 'Прочетена'.");
                }
            }
        }
    }
}
