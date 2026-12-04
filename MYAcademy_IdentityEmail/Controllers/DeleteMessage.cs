using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class DeleteMessage : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DeleteMessage(UserManager<AppUser> userManager, EmailContext emailContext)
        {
            _context = emailContext;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }
            var deletedMessages = await _context.MessageDeletes
        .Where(x => x.UserId == user.Id)
        .Include(x => x.Message)
            .ThenInclude(x => x.Category)
        .OrderByDescending(x => x.DeletedDate)
        .ToListAsync();
            return View(deletedMessages);

            /* Dahil Ettik */


        }
    }
}
