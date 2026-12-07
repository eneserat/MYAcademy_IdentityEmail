
using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MimeKit;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.ViewModels;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class ForgetPasswordController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public ForgetPasswordController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

      
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            
            if (user == null)
            {
                return View("ForgetPasswordConfirmation");
            }


            var token = await _userManager.GeneratePasswordResetTokenAsync(user);


            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

           
            var resetLink = Url.Action(
                "ResetPassword",
                "ForgetPassword",
                new
                {
                    email = user.Email,
                    token = encodedToken
                },
                Request.Scheme
            );

            if (string.IsNullOrEmpty(resetLink))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Şifre sıfırlama bağlantısı oluşturulamadı.");

                return View(model);
            }

           
            MimeMessage mimeMessage = new MimeMessage();

            mimeMessage.From.Add(
                new MailboxAddress(
                    "Identity Postane",
                    "GMAIL_ADRESIN"));

            mimeMessage.To.Add(
                new MailboxAddress(
                    user.Name + " " + user.Surname,
                    user.Email));

            mimeMessage.Subject = "Şifre Sıfırlama";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.HtmlBody = $@"
                <h2>Şifre Sıfırlama</h2>
                <p>Şifrenizi yenilemek için aşağıdaki bağlantıya tıklayın.</p>
                <a href='{resetLink}'>Şifremi Yenile</a>
                <p>Bu isteği siz yapmadıysanız bu e-postayı dikkate almayın.</p>";

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            
            try
            {
                using (SmtpClient smtpClient = new SmtpClient())
                {
                    await smtpClient.ConnectAsync(
                        "smtp.gmail.com",
                        587,
                        SecureSocketOptions.StartTls);

                    await smtpClient.AuthenticateAsync(
                        "esrefeneserat99@gmail.com",
                        "zkfs mjur egvk etzf");

                    await smtpClient.SendAsync(mimeMessage);

                    await smtpClient.DisconnectAsync(true);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "E-posta gönderilirken bir hata oluştu. Lütfen tekrar deneyin.");

                return View(model);
            }

            return View("ForgetPasswordConfirmation");
        }

        
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            try
            {
                var decodedToken = Encoding.UTF8.GetString(
                    WebEncoders.Base64UrlDecode(token));

                var model = new ResetPasswordViewModel
                {
                    Email = email,
                    Token = decodedToken
                };

                return View(model);
            }
            catch (FormatException)
            {
                return BadRequest("Geçersiz şifre sıfırlama bağlantısı.");
            }
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Geçersiz şifre sıfırlama bağlantısı.");

                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.NewPassword);

            if (result.Succeeded)
            {
                return View("ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }
    }
}
