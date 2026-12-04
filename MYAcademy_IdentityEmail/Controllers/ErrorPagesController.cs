using Microsoft.AspNetCore.Mvc;


namespace MYAcademy_IdentityEmail.Controllers
{
    public class ErrorPagesController : Controller
    {
        public IActionResult Page401()
        {
            return View("~/Views/Errors/401.cshtml");

        }
        public IActionResult Page403()
        {
            return View("~/Views/Errors/403.cshtml");
        }
        public IActionResult Page404()
        {
            return View("~/Views/Errors/404.cshtml");
        }
        
    }
}
