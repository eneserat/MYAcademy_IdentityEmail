namespace MYAcademy_IdentityEmail.Entities
{
    /* Message Draft Sınıfını Oluşturmamızın Sebebi , Kullanıcıların Taslak Olarak Kaydettiği Mesajları Tutmak ve Yönetmek İçin Bir Yapı Sağlamaktır.  Kullanıcıların Taslak Mesajlarını Veritabanında Saklamalarına ve Daha Sonra Düzenlemelerine veya Göndermelerine Olanak Tanır bu yüzden */
    public class MessageDraft
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string? ReceiverEmail { get; set; }

        public string? Subject { get; set; }

        public string? MessageDetail { get; set; }

        public int? CategoryId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }

        public AppUser User { get; set; }
    }
}
