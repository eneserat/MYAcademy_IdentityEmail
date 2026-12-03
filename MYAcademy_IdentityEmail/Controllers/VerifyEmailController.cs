using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{

    public class VerifyEmailController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public VerifyEmailController(
      UserManager<AppUser> userManager,
      IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var email = TempData["Email"]?.ToString();

            if (email == null)
            {
                return RedirectToAction("SignUp", "Register");
            }

            TempData.Keep("Email");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Index(int code)
        {
            var email = TempData["Email"]?.ToString();

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return RedirectToAction("SignUp", "Register");
            }

            if (user.ValidCode == code)
            {
                if (user.ValidCodeExperity > DateTime.Now)
                {
                    user.EmailConfirmed = true;
                    user.ValidCode = null;

                    await _userManager.UpdateAsync(user);

                    ModelState.AddModelError(string.Empty, "E-Posta Başarıyla Doğrulandı..");
                    return RedirectToAction("SignIn", "Login");

                }

                else
                {
                    ModelState.AddModelError(string.Empty, "Doğrulama kodunun süresi dolmuş! Lütfen Tekrar Kod Alınız.");

                    TempData.Keep("Email");

                    return View();
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Doğrulama kodu hatalı! Lütfen tekrar deneyiniz.");

                TempData.Keep("Email");

                return View();
            }

        }


        [HttpGet]
        public async Task<IActionResult> ResendCode()
        {
            // 1. E-posta adresini alıyoruz.
            var email = TempData["Email"]?.ToString();

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("SignUp", "Register");
            }

            // 2. Kullanıcıyı veritabanından buluyoruz.
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return RedirectToAction("SignUp", "Register");
            }

            // E-posta zaten doğrulanmışsa yeniden kod göndermiyoruz.
            if (user.EmailConfirmed)
            {
                return RedirectToAction("SignIn", "Login");
            }

            TempData.Keep("Email");

            // 3. Yeni doğrulama kodunu oluşturuyoruz.
            int validationCode =
                System.Security.Cryptography.RandomNumberGenerator.GetInt32(
                    100000, 1000000);

            // 4. Kullanıcının doğrulama bilgilerini güncelliyoruz.
            user.ValidCode = validationCode;
            user.ValidCodeExperity = DateTime.Now.AddMinutes(5);

            // 5. Değişiklikleri veritabanına kaydediyoruz.
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    "Doğrulama kodu kaydedilemedi.";

                return RedirectToAction("Index", "VerifyEmail");
            }

            // 6. SMTP bilgilerini güvenli yapılandırmadan alıyoruz.
            var senderEmail = _configuration["Smtp:Email"];
            var appPassword = _configuration["Smtp:AppPassword"];

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                TempData["ErrorMessage"] =
                    "E-posta gönderim ayarları eksik.";

                return RedirectToAction("Index", "VerifyEmail");
            }

            // 7. E-posta mesajını oluşturuyoruz.
            MimeMessage mimeMessage = new MimeMessage();

            mimeMessage.From.Add(
                new MailboxAddress("Identity Postane", senderEmail));

            mimeMessage.To.Add(
                new MailboxAddress(
                    user.Name + " " + user.Surname,
                    user.Email));

            mimeMessage.Subject = "Yeni Doğrulama Kodu";

            // 8. E-postanın içeriğini hazırlıyoruz.
            var bodyBuilder = new BodyBuilder();

            bodyBuilder.TextBody =
                "Merhaba " + user.Name + ",\n\n" +
                "Yeni doğrulama kodunuz: " + validationCode +
                "\n\nBu kod 5 dakika boyunca geçerlidir.";

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            // 9. SMTP bağlantısını kurup e-postayı gönderiyoruz.
            try
            {
                using var smtpClient = new SmtpClient();

                await smtpClient.ConnectAsync(
                    "smtp.gmail.com",
                    587,
                    SecureSocketOptions.StartTls);

                await smtpClient.AuthenticateAsync(
                    senderEmail,
                    appPassword);

                await smtpClient.SendAsync(mimeMessage);

                await smtpClient.DisconnectAsync(true);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "E-posta gönderilemedi. Lütfen tekrar deneyiniz.";

                return RedirectToAction("Index", "VerifyEmail");
            } 

            // 10. Kullanıcıya başarı mesajı gösteriyoruz.
            TempData["SuccessMessage"] =
                "Yeni doğrulama kodu e-posta adresinize gönderildi.";

            return RedirectToAction("Index", "VerifyEmail");
        }

    }



}
