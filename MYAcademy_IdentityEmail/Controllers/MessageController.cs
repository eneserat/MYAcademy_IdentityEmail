
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.ViewModels;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(
            EmailContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var messageList = await (
                from message in _context.Messages

                join sender in _userManager.Users
                on message.SenderEmail equals sender.Email

                where message.ReceiverEmail == user.Email &&
                      !_context.MessageDeletes.Any(d =>
                          d.MessageId == message.MessageId &&
                          d.UserId == user.Id)

                      && !_context.MessageArsivs.Any(a =>
                          a.MessageId == message.MessageId &&
                          a.UserId == user.Id)

                orderby message.SendDate descending

                select new InboxMessageViewModel
                {
                    MessageId = message.MessageId,
                    SenderName = sender.Name,
                    SenderSurname = sender.Surname,
                    SenderEmail = sender.Email,
                    Subject = message.Subject,
                    MessageDetail = message.MessageDetail,
                    SendDate = message.SendDate,
                    IsRead = message.IsRead,
                    CategoryName = message.Category.CategoryName
                }
            ).ToListAsync();

            return View(messageList);
        }

  

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var message = await _context.Messages
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    (x.ReceiverEmail == user.Email ||
                     x.SenderEmail == user.Email));

            if (message == null)
            {
                return NotFound();
            }

            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(List<int> messageIds)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            if (messageIds == null || messageIds.Count == 0)
            {
                return BadRequest();
            }

            var messages = await _context.Messages
                .Where(x =>
                    messageIds.Contains(x.MessageId) &&
                    x.ReceiverEmail == user.Email &&
                    !_context.MessageDeletes.Any(d =>
                        d.MessageId == x.MessageId &&
                        d.UserId == user.Id))
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }


        [HttpPost]
        public async Task<IActionResult> MarkAsUnread(List<int> messageIds)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            if (messageIds == null || messageIds.Count == 0)
            {
                return BadRequest();
            }

            var messages = await _context.Messages
                .Where(x =>
                    messageIds.Contains(x.MessageId) &&
                    x.ReceiverEmail == user.Email &&
                    !_context.MessageDeletes.Any(d =>
                        d.MessageId == x.MessageId &&
                        d.UserId == user.Id))
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = false;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        // ÇÖP KUTUSUNA TAŞI

        [HttpPost]
        public async Task<IActionResult> MoveToTrash(List<int> messageIds)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            if (messageIds == null || messageIds.Count == 0)
            {
                return BadRequest();
            }

            var messages = await _context.Messages
                .Where(x =>
                    messageIds.Contains(x.MessageId) &&
                    x.ReceiverEmail == user.Email)
                .Select(x => x.MessageId)
                .Distinct()
                .ToListAsync();

            var alreadyDeletedIds = await _context.MessageDeletes
                .Where(x =>
                    x.UserId == user.Id &&
                    messages.Contains(x.MessageId))
                .Select(x => x.MessageId)
                .ToListAsync();

            var deleteRecords = messages
                .Except(alreadyDeletedIds)
                .Select(id => new MessageDelete
                {
                    MessageId = id,
                    UserId = user.Id,
                    DeletedDate = DateTime.Now
                })
                .ToList();

            if (deleteRecords.Count > 0)
            {
                _context.MessageDeletes.AddRange(deleteRecords);

                await _context.SaveChangesAsync();
            }

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> MoveToArchive(List<int> messageIds)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            if (messageIds == null || messageIds.Count == 0)
            {
                return BadRequest();
            }

            
            var messages = await _context.Messages
                .Where(x =>
                    messageIds.Contains(x.MessageId) &&
                    x.ReceiverEmail == user.Email)
                .Select(x => x.MessageId)
                .Distinct()
                .ToListAsync();

            var alreadyArchivedIds = await _context.MessageArsivs
                .Where(x =>
                    x.UserId == user.Id &&
                    messages.Contains(x.MessageId))
                .Select(x => x.MessageId)
                .ToListAsync();

         
            var archiveRecords = messages
                .Except(alreadyArchivedIds)
                .Select(id => new MessageArsiv
                {
                    MessageId = id,
                    UserId = user.Id,
                    ArchivedDate = DateTime.Now
                })
                .ToList();

            if (archiveRecords.Count > 0)
            {
                _context.MessageArsivs.AddRange(archiveRecords);

                await _context.SaveChangesAsync();
            }

            return Ok();
        }



        public async Task<IActionResult> SendBox()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var messageList = await _context.Messages
                .Where(x => x.SenderEmail == user.Email)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(messageList);
        }


        public IActionResult CreateMessage()
        {
            var categories = _context.Categories.ToList();

            ViewBag.v1 = categories;

            return View(new CreateMessageViewModel());
        }



        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateMessageViewModel createMessageViewModel)
        {
            var values = await _userManager.GetUserAsync(User);

            if (values == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var receiver = await _userManager.FindByEmailAsync(
                createMessageViewModel.ReceiverEmail
            );

            if (receiver == null)
            {
                ModelState.AddModelError(
                    "ReceiverEmail",
                    "Bu e-posta adresine kayıtlı bir kullanıcı bulunamadı."
                );

                ViewBag.v1 = _context.Categories.ToList();

                return View(createMessageViewModel);
            }

            var message = new Message
            {
                ReceiverEmail = createMessageViewModel.ReceiverEmail,
                SenderEmail = values.Email,
                Subject = createMessageViewModel.Subject,
                MessageDetail = createMessageViewModel.MessageDetail,
                CategoryId = createMessageViewModel.CategoryId,
                SendDate = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Mesajınız başarıyla gönderildi.";

            return RedirectToAction("SendBox");
        }

    }

}

