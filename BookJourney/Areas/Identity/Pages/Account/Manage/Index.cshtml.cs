// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BookJourney.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookJourney.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _environment;

        public IndexModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
        }

        public string Username { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        // ✅ НЕ се bind-ва (не е input от form-а)
        public string ProfileImageToShow { get; set; }

        // ✅ Само Input се bind-ва
        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Display(Name = "Профилна снимка")]
            public IFormFile? ProfileImage { get; set; }   // ✅ nullable

            [Display(Name = "Име")]
            [StringLength(50)]
            public string FirstName { get; set; }

            [Display(Name = "Фамилия")]
            [StringLength(50)]
            public string LastName { get; set; }
        }

        private async Task LoadAsync(ApplicationUser user)
        {
            Username = await _userManager.GetUserNameAsync(user);

            Input = new InputModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName
            };

            ProfileImageToShow = string.IsNullOrWhiteSpace(user.ProfileImagePath)
                ? ApplicationUser.DefaultProfileImagePath
                : user.ProfileImagePath;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound($"Не съществува потребител с пореден номер '{_userManager.GetUserId(User)}'.");

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound($"Не съществува потребител с пореден номер '{_userManager.GetUserId(User)}'.");

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            user.FirstName = Input.FirstName;
            user.LastName = Input.LastName;

            // ✅ Ако има качен файл – валидираме и записваме
            if (Input.ProfileImage != null && Input.ProfileImage.Length > 0)
            {
                // 1) лимит размер (2MB)
                const long maxSize = 20 * 1024 * 1024;

                // 2) позволени разширения
                var ext = Path.GetExtension(Input.ProfileImage.FileName).ToLowerInvariant();
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Позволени формати: JPG, PNG, WEBP.");
                    await LoadAsync(user);
                    return Page();
                }

                // ✅ запазваме стария път ПРЕДИ смяна
                var oldPath = user.ProfileImagePath;

                // 3) папка (ползваме WebRootPath)
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                // 4) уникално име
                var fileName = $"{Guid.NewGuid():N}{ext}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                // 5) записваме файла
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.ProfileImage.CopyToAsync(stream);
                }

                // ✅ първо задаваме новия път
                var newPath = $"/uploads/profiles/{fileName}";
                user.ProfileImagePath = newPath;

                // ✅ после трием старата (без default)
                DeleteProfileImageFile(oldPath);
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                StatusMessage = "Грешка при обновяване на профила.";
                return RedirectToPage();
            }

            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Профилът беше обновен успешно.";
            return RedirectToPage();
        }

        // ✅ Remove photo → връщане към default (чрез ProfileImageToShow)
        public async Task<IActionResult> OnPostRemovePhotoAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound($"Не съществува потребител с пореден номер '{_userManager.GetUserId(User)}'.");

            var oldPath = user.ProfileImagePath;

            // връщаме към “няма снимка”
            user.ProfileImagePath = null;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                StatusMessage = "Грешка при премахване на снимката.";
                return RedirectToPage();
            }

            DeleteProfileImageFile(oldPath);

            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Профилната снимка беше премахната.";
            return RedirectToPage();
        }

        // ✅ helper: трие файл само ако НЕ е default
        private void DeleteProfileImageFile(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (path == ApplicationUser.DefaultProfileImagePath) return;

            var physicalPath = Path.Combine(
                _environment.WebRootPath,
                path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.File.Exists(physicalPath))
                System.IO.File.Delete(physicalPath);
        }
    }
}
