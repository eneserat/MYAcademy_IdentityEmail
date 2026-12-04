
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Models.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutStyleComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public _MessageLayoutStyleComponentPartial(
            EmailContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            string theme = "Light";

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);

                if (user != null)
                {
                    var settings = await _context.UserSettings
                        .FirstOrDefaultAsync(x => x.UserId == user.Id);

                    if (settings != null)
                    {
                        theme = settings.Theme;
                    }
                }
            }

            return View(model: theme);
        }
    }
}
