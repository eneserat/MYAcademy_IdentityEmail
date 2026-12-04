using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> signInManager;
        

        public LoginController(SignInManager<AppUser> signInManager)
        {
            this.signInManager = signInManager;
        }
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
        {
            if (!ModelState.IsValid) /*Form Bilgisi  geçerliliğibi ModelState İle Doğruladık*/
            {
                return View(userLoginViewModel);
            }

            var result = await signInManager.PasswordSignInAsync(
                userLoginViewModel.UserName,
                userLoginViewModel.Password,
                false,
                false
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }

            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
            return View(userLoginViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();

            return RedirectToAction("SignIn", "Login");
        }


    }
    
}
