using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using Microsoft.EntityFrameworkCore;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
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
            var inboxcount = await _context.Messages.Where(x => x.ReceiverEmail == user.Email).CountAsync();

            var sentcount = await _context.Messages.Where(x => x.SenderEmail == user.Email).CountAsync();
            var unreadcount = await _context.Messages.Where(x => x.ReceiverEmail == user.Email && x.IsRead == false).CountAsync();
            var draftcount = await _context.MessageDrafts.Where(x => x.UserId == user.Id).CountAsync();
            var totalmessagecount = await _context.Messages.Where(x => x.ReceiverEmail == user.Email || x.SenderEmail == user.Email).CountAsync();
            var archiveCount = await _context.MessageArsivs.Where(x => x.UserId == user.Id).CountAsync();
            var trashCount = await _context.MessageDeletes.Where(x => x.UserId == user.Id).CountAsync();
            var today = DateTime.Today;
            var startDate = today.AddDays(-6);
            var weeklyInbox = await _context.Messages.Where(x => x.ReceiverEmail == user.Email && x.SendDate >= startDate && x.SendDate < today.AddDays(1)).ToListAsync();
            var weeklySent = await _context.Messages.Where(x => x.SenderEmail == user.Email && x.SendDate >= startDate && x.SendDate < today.AddDays(1)).ToListAsync();
            var inboxByDay = weeklyInbox.GroupBy(x => x.SendDate.Date).ToDictionary(x => x.Key, x => x.Count());
            var sentByDay = weeklySent.GroupBy(x => x.SendDate.Date).ToDictionary(x => x.Key, x => x.Count());
            var weeklyLabels = Enumerable.Range(0, 7).Select(i => startDate.AddDays(i).ToString("dd.MM")).ToList();
            var weeklyInboxCounts = weeklyLabels.Select(label => inboxByDay.Where(x => x.Key.ToString("dd.MM") == label).Select(x => x.Value).FirstOrDefault()).ToList();
            var weeklySentCounts = weeklyLabels.Select(label => sentByDay.Where(x => x.Key.ToString("dd.MM") == label).Select(x => x.Value).FirstOrDefault()).ToList();









            return View(new ViewModels.DashoardViewModel
            {
                TotalMessages = totalmessagecount,
                InboxMessages = inboxcount,
                SentMessages = sentcount,
                UnreadMessages = unreadcount,
                DraftCount = draftcount,    
                ArchiveCount = archiveCount,
                TrashCount = trashCount,
                WeeklyLabels = weeklyLabels,
                WeeklyInboxCounts = weeklyInboxCounts,
                WeeklySentCounts = weeklySentCounts,
            });

        }

    }
}
