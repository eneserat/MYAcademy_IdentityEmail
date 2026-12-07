namespace MYAcademy_IdentityEmail.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string UserId { get; set; }
        public int MessageId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedTime { get; set; }
        public bool IsRead { get; set; } = false;

        public string Type { get; set; }
    }
}
