using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.ViewModels
{
    public class CreateMessageViewModel
    {
        [Required(ErrorMessage = "Alıcı e-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string ReceiverEmail { get; set; }

        public string Subject { get; set; }

        public string MessageDetail { get; set; }

        public int CategoryId { get; set; }

        public List<IFormFile> Attachments { get; set; } = new List<IFormFile>();
    }
}