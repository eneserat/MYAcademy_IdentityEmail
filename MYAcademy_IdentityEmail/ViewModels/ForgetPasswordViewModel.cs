using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.ViewModels
{
    public class ForgetPasswordViewModel
    {
         
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }
    }
}

