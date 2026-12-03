using MailKit;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userRegisterViewModel);
            }
            Random random = new Random();
            int validationCode = random.Next(100000, 1000000);
            AppUser appUser = new AppUser()
            {
                Name = userRegisterViewModel.Name,
                Surname = userRegisterViewModel.Surname,
                Email = userRegisterViewModel.Email,
                UserName = userRegisterViewModel.UserName,
                Description = "Test",
                ImageUrl = "Test",
                ValidCode= validationCode,
                ValidCodeExperity = DateTime.Now.AddMinutes(5), /* Anlık Zamana + 5 ekliyor*/


            };
            var result = await _userManager.CreateAsync(appUser,userRegisterViewModel.Password);
            foreach (var error in result.Errors)
            {
                string message = error.Code switch
                {
                    "PasswordTooShort" => "Şifre en az 8 karakter olmalıdır.",
                    "PasswordRequiresNonAlphanumeric" => "Şifre en az bir özel karakter içermelidir.",
                    "PasswordRequiresLower" => "Şifre en az bir küçük harf içermelidir.",
                    "PasswordRequiresUpper" => "Şifre en az bir büyük harf içermelidir.",
                    _ => error.Description
                };

                ModelState.AddModelError(string.Empty, message);
            }
            if (result.Succeeded)
            {
                MimeMessage mimeMessage = new MimeMessage();
                MailboxAddress mailboxAddressFrom = new MailboxAddress("Identity Postane", "email");
                mimeMessage.From.Add(mailboxAddressFrom);
                MailboxAddress mailboxAddressTo = new MailboxAddress(userRegisterViewModel.Name + "" + userRegisterViewModel.Surname, userRegisterViewModel.Email);
                mimeMessage.To.Add(mailboxAddressTo);
                mimeMessage.Subject = "Doğrulama Kodu";
                var bodyBuilder = new BodyBuilder();
                bodyBuilder.TextBody = "Doğrulama Kodunuz :" + validationCode;
                mimeMessage.Body = bodyBuilder.ToMessageBody();
                SmtpClient smtpClient = new SmtpClient();
                smtpClient.Connect("smtp.gmail.com", 587, false);
                smtpClient.Authenticate("esrefeneserat99@gmail.com", "jyxq rpfx xmbr tteu");

                smtpClient.Send(mimeMessage);
                smtpClient.Disconnect(true);
                smtpClient.Dispose();
                TempData["Email"] = appUser.Email;
                return RedirectToAction("Index", "VerifyEmail");




            }
            return View(userRegisterViewModel);

        }
    }
}
