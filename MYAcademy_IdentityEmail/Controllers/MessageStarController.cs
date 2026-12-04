using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.ViewModels;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class MessageStarController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageStarController(
            UserManager<AppUser> userManager,
            EmailContext context)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var starredMessages = await _context.MessageStars
                .Where(x => x.UserId == user.Id)
                .Select(x => new MessageStarViewModel
                {
                    MessageId = x.Message.MessageId,

                    SenderName = _userManager.Users
                        .Where(u => u.Email == x.Message.SenderEmail)
                        .Select(u => u.Name)
                        .FirstOrDefault(),

                    SenderSurname = _userManager.Users
                        .Where(u => u.Email == x.Message.SenderEmail)
                        .Select(u => u.Surname)
                        .FirstOrDefault(),

                    SenderEmail = x.Message.SenderEmail,

                    Subject = x.Message.Subject,
                    MessageDetail = x.Message.MessageDetail,
                    SendDate = x.Message.SendDate,
                    CategoryName = x.Message.Category.CategoryName,
                    StarDate = x.StarDate
                })
                .ToListAsync();

            return View(starredMessages);
        }
    }
}