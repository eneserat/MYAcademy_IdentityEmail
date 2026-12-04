using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.ViewModels;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(UserManager<AppUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var model = new ProfileViewModel
            {
                Name = user.Name,
                Surname = user.Surname,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ImageUrl = user.ImageUrl,
                Description = user.Description
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen ad ve soyad alanlarını kontrol edin.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            user.Name = model.Name;
            user.Surname = model.Surname;

            string? newFilePath = null;
            string? oldImageUrl = user.ImageUrl;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                var extension = Path.GetExtension(model.ImageFile.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    TempData["Error"] = "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.";
                    return RedirectToAction("Index");
                }

                if (model.ImageFile.Length > 2 * 1024 * 1024)
                {
                    TempData["Error"] = "Fotoğraf boyutu en fazla 2 MB olabilir.";
                    return RedirectToAction("Index");
                }

                var folderPath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "images",
                    "profiles"
                );

                Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + extension;

                newFilePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                user.ImageUrl = "/images/profiles/" + fileName;
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                
                if (!string.IsNullOrEmpty(newFilePath) &&
                    !string.IsNullOrEmpty(oldImageUrl))
                {
                    var oldFileName = Path.GetFileName(oldImageUrl);

                    var oldFilePath = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        "images",
                        "profiles",
                        oldFileName
                    );

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                TempData["Success"] = "Profil bilgileriniz başarıyla güncellendi.";
            }
            else
            {
                
                if (!string.IsNullOrEmpty(newFilePath) &&
                    System.IO.File.Exists(newFilePath))
                {
                    System.IO.File.Delete(newFilePath);
                }

                TempData["Error"] = "Profil bilgileriniz güncellenirken bir hata oluştu.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen şifre alanlarını kontrol edin.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

            if (result.Succeeded)
            {
                TempData["Success"] = "Şifreniz başarıyla değiştirildi.";
            }
            else
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(x => x.Description));
            }

            return RedirectToAction("Index");
        }



    }
}