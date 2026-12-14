using BookJourney.Models;
using BookJourney.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookJourney.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminUserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var readers = await _userManager.GetUsersInRoleAsync("Reader");
            var now = DateTimeOffset.UtcNow;

            var model = readers
                .OrderBy(u => u.Email)
                .Select(u => new AdminUserListItemVM
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    IsBlocked = u.LockoutEnd.HasValue && u.LockoutEnd.Value > now
                })
                .ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Block(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var currentId = _userManager.GetUserId(User);
            if (user.Id == currentId)
            {
                return BadRequest("Не можеш да променяш статуса на собствения си профил.");
            }

            var isReader = await _userManager.IsInRoleAsync(user, "Reader");
            if (!isReader)
            {
                return BadRequest("Можеш да блокираш само читатели.");
            }

            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unblock(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var currentId = _userManager.GetUserId(User);
            if (user.Id == currentId)
            {
                return BadRequest("Не можеш да променяш статуса на собствения си профил.");
            }

            var isReader = await _userManager.IsInRoleAsync(user, "Reader");
            if (!isReader)
            {
                return BadRequest("Можеш да отблокираш само читатели.");
            }

            await _userManager.SetLockoutEndDateAsync(user, null);
            return RedirectToAction(nameof(Index));
        }
    }
}
