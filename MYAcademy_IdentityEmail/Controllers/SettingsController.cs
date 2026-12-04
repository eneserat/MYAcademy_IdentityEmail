using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public SettingsController(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

           
            var settings = await _context.UserSettings
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            
            if (settings == null)
            {
                settings = new UserSettings
                {
                    UserId = user.Id,
                    Theme = "Light",
                    NotificationsEnabled = true
                };

                await _context.UserSettings.AddAsync(settings);
                await _context.SaveChangesAsync();
            }

            return View(settings);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSettings(UserSettings model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var settings = await _context.UserSettings
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (settings == null)
            {
                return NotFound();
            }

            settings.Theme = model.Theme;
            settings.NotificationsEnabled = model.NotificationsEnabled;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Ayarlarınız başarıyla güncellendi.";

            return RedirectToAction("Index");
        }
    }
}
