using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Mevcut şifrenizi giriniz.")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifrenizi giriniz.")]
        [MinLength(8, ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifrenizi tekrar giriniz.")]
        [Compare("NewPassword", ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
        public string ConfirmPassword { get; set; }
    }
}
