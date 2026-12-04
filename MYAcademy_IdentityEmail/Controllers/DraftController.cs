using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    

    [Authorize]
    public class DraftController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DraftController(UserManager<AppUser> userManager,EmailContext emailContext)
        {
            _userManager = userManager;
            _context = emailContext;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var drafts = await _context.MessageDrafts
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.UpdatedDate)
                .ToListAsync();

            return View(drafts);
        }


        [HttpPost]
        public async Task<IActionResult> SaveDraft(
            int? id,
            string? receiverEmail,
            string? subject,
            string? messageDetail,
            int? categoryId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            MessageDraft draft;

            if (id.HasValue)
            {
                draft = await _context.MessageDrafts
                    .FirstOrDefaultAsync(x =>
                        x.Id == id.Value &&
                        x.UserId == user.Id);

                if (draft == null)
                {
                    return NotFound();
                }
            }
            else
            {
                draft = new MessageDraft
                {
                    UserId = user.Id,
                    CreatedDate = DateTime.Now
                };

                _context.MessageDrafts.Add(draft);
            }

            draft.ReceiverEmail = receiverEmail;
            draft.Subject = subject;
            draft.MessageDetail = messageDetail;
            draft.CategoryId = categoryId;
            draft.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                draftId = draft.Id
            });
        }
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            var draft = await _context.MessageDrafts
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == user.Id);
            if (draft == null)
            {
                return NotFound();
            }
            _context.MessageDrafts.Remove(draft);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        public async Task<IActionResult> EditDraft(int id)
        {
            var user= await _userManager.GetUserAsync(User);
            if (user==null)
            {
                return RedirectToAction("SignIn", "Login");

            }
            var draft = await _context.MessageDrafts.FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);
            if (draft==null)
            {
                return NotFound();

            }
            ViewBag.v1= await _context.Categories.ToListAsync();
            ViewBag.DraftId = draft.Id;
            return View("~/Views/Message/CreateMessage.cshtml", new Message
            {
                ReceiverEmail = draft.ReceiverEmail,
                Subject = draft.Subject,
                MessageDetail = draft.MessageDetail,
                CategoryId = draft.CategoryId ?? 0,
               
            });


        }

    }
}
