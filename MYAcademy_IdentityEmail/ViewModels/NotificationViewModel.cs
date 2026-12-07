namespace MYAcademy_IdentityEmail.ViewModels
{
    public class NotificationViewModel
    {
        public int NotificationId { get; set; }

        public int MessageId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsRead { get; set; }

        public string Type { get; set; }
    }
}
