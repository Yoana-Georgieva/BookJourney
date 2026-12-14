using BookJourney.Data;
using BookJourney.Enums;
using BookJourney.Infrastructure.Localization;
using BookJourney.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BookJourney.Controllers
{
    [Authorize(Roles = "Reader")]
    public class NotesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Notes
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var notes = await _context.Notes
                .Include(n => n.Book)
                .Where(n => n.Book.UserId == userId)
                .OrderByDescending(n => n.DateCreated)
                .ToListAsync();

            return View(notes);
        }


        // GET: Notes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var note = await _context.Notes
                .Include(n => n.Book)
                .FirstOrDefaultAsync(n => n.Id == id && n.Book.UserId == userId);

            if (note == null) return NotFound();

            return View(note);
        }


        // GET: Notes/Create
        // GET: Notes/Create?bookId=5
        public async Task<IActionResult> Create(int? bookId)
        {
            if (!bookId.HasValue || bookId.Value <= 0)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            // ✅ проверка: книгата съществува и е на текущия user
            var book = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == bookId.Value && b.UserId == userId);

            if (book == null)
                return NotFound();

            // ✅ за показване в Create.cshtml (име на книгата)
            ViewBag.SelectedBookTitle = book.Title;

            // ✅ връщаме Note с фиксиран BookId (после във view-то ще е hidden)
            return View(new Note
            {
                BookId = bookId.Value
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note)
        {
            var userId = _userManager.GetUserId(User);

            var book = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b =>
                    b.Id == note.BookId &&
                    b.UserId == userId);

            if (book == null)
            {
                ModelState.AddModelError(nameof(Note.BookId),
                    "Бележки могат да се добавят само за ваши книги.");
                ViewBag.SelectedBookTitle = null;
                return View(note);
            }

            // Provide Book to allow range validation inside Note.Validate()
            note.Book = book;

            // Validate Note using DataAnnotations (does not traverse the whole object graph)
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(note);
            Validator.TryValidateObject(note, validationContext, validationResults, validateAllProperties: true);

            foreach (var vr in validationResults)
            {
                if (vr.MemberNames != null && vr.MemberNames.Any())
                {
                    foreach (var member in vr.MemberNames)
                    {
                        ModelState.AddModelError(member ?? string.Empty, vr.ErrorMessage);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, vr.ErrorMessage);
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.SelectedBookTitle = book?.Title;
                return View(note);
            }

            note.DateCreated = DateTime.UtcNow;
            note.Book = null;

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Books", new { id = note.BookId });
        }


        // GET: Notes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var note = await _context.Notes
                .Include(n => n.Book)
                .FirstOrDefaultAsync(n => n.Id == id && n.Book.UserId == userId);

            if (note == null) return NotFound();

            // dropdown само с книги "Чете се"
            var myBooks = await _context.Books
                .Where(b => b.UserId == userId && b.Status == ReadingStatus.Reading)
                .Select(b => new { b.Id, Text = b.Title + " — " + b.Author })
                .ToListAsync();

            ViewData["BookId"] = new SelectList(myBooks, "Id", "Text", note.BookId);
            return View(note);
        }

        // POST: Notes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Note note)
        {
            if (id != note.Id) return NotFound();

            var userId = _userManager.GetUserId(User);

            // Намираме оригиналната бележка и проверяваме ownership
            var existingNote = await _context.Notes
                .Include(n => n.Book)
                .FirstOrDefaultAsync(n => n.Id == id && n.Book.UserId == userId);

            if (existingNote == null) return NotFound();

            // Проверяваме избраната книга да е на текущия user и да е "Чете се"
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == note.BookId && b.UserId == userId && b.Status == ReadingStatus.Reading);

            if (book == null)
            {
                ModelState.AddModelError(nameof(Note.BookId),
                    "Бележки могат да се редактират/запазват само за книги със статус „Чете се."
                );
            }

            // За валидирането (TotalPages и т.н.)
            note.Book = book;

            ModelState.Clear();
            TryValidateModel(note);
            ModelState.Remove(nameof(Note.Book));

            if (!ModelState.IsValid)
            {
                var myBooks = await _context.Books
                    .Where(b => b.UserId == userId && b.Status == ReadingStatus.Reading)
                    .Select(b => new { b.Id, Text = b.Title + " — " + b.Author })
                    .ToListAsync();

                ViewData["BookId"] = new SelectList(myBooks, "Id", "Text", note.BookId);
                return View(note);
            }

            // update само на позволените полета (без да пипаме ownership / DateCreated)
            existingNote.BookId = note.BookId;
            existingNote.NoteContent = note.NoteContent;
            existingNote.DateCreated = note.DateCreated;
            existingNote.Page = note.Page;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Notes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            var note = await _context.Notes
                .Include(n => n.Book)
                .FirstOrDefaultAsync(n => n.Id == id && n.Book.UserId == userId);

            if (note == null) return NotFound();

            return View(note);
        }

        // POST: Notes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var note = await _context.Notes
                .Include(n => n.Book)
                .FirstOrDefaultAsync(n => n.Id == id && n.Book.UserId == userId);

            if (note == null) return NotFound();

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



    }
}
