using System.ComponentModel.DataAnnotations;
namespace MYAcademy_IdentityEmail.Models
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage ="İsim Boş Bırakılamaz")]
        public string  Name { get; set; }

        [Required(ErrorMessage ="Soyisim Boş Bırakılamaz")]
        public string  Surname { get; set; }

        [Required(ErrorMessage ="Email Adresi Boş Bırakılamaz")]
        [EmailAddress(ErrorMessage ="Lütfen Geçerli Email Adresi Giriniz")]
        public string  Email { get; set; }
        [Required(ErrorMessage ="Kullanıcı Adı Boş Bırakılamaz")]
        public string  UserName { get; set; }
        [Required(ErrorMessage ="Şifre Boş Bırakılamaz")]
        public string  Password { get; set; }

        [Required(ErrorMessage = "Şifre tekrarı boş bırakılamaz.")]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string  ConfirmPassword { get; set; }
    }
}
