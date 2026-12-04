using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.ViewModels
{
    public class UpdateProfileViewModel
    {
        [Required(ErrorMessage = "Ad alanı boş bırakılamaz.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad alanı boş bırakılamaz.")]
        public string Surname { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
