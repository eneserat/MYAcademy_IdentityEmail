using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public NotificationsController(UserManager<AppUser> userManager,EmailContext context)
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
            var notifications = _context.Notifications.Where(x => x.UserId == user.Id).OrderByDescending(x => x.CreatedTime).Select(x => new ViewModels.NotificationViewModel
            {
                NotificationId = x.NotificationId,
                MessageId = x.MessageId,
                Title = x.Title,
                Description = x.Description,
                CreatedDate = x.CreatedTime,
                IsRead = x.IsRead,
                Type = x.Type
            }).ToListAsync();
            var notificationListViewModel = new ViewModels.NotificationListViewModel
            {
                Notifications = await notifications,
                TotalCount = await _context.Notifications.CountAsync(x => x.UserId == user.Id),
                UnreadCount = await _context.Notifications.CountAsync(x => x.UserId == user.Id && !x.IsRead),
                ReadCount = await _context.Notifications.CountAsync(x => x.UserId == user.Id && x.IsRead)
            };

            return View(notificationListViewModel);
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }
            var unreadNotifications = await _context.Notifications
                .Where(x => x.UserId == user.Id && !x.IsRead)
                .ToListAsync();
            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
