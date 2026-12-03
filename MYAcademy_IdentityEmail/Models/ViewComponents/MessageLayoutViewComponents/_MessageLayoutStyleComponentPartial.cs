using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_IdentityEmail.Models.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutStyleComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
