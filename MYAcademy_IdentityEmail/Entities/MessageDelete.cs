namespace MYAcademy_IdentityEmail.Entities
{
    public class MessageDelete
    {
        public int MessageDeleteId { get; set; }
        public int MessageId { get; set; }
        public string  UserId { get; set; }
        public DateTime DeletedDate { get; set; }

        public Message Message { get; set; }

        public AppUser User { get; set; }
    }
}
