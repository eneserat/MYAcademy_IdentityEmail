namespace MYAcademy_IdentityEmail.Entities
{
    public class MessageArsiv
    {
        public int MessageArsivId { get; set; }

        public int MessageId { get; set; }

        public string UserId { get; set; }

        public DateTime ArchivedDate { get; set; }

        public Message Message { get; set; }

        public AppUser User { get; set; }
    }
}
