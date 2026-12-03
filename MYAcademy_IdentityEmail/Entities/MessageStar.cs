namespace MYAcademy_IdentityEmail.Entities
{
    public class MessageStar
    {
        public int MessageStarId{ get; set; }
        public int MessageId{ get; set; }
        public  string UserId { get; set; }
        public DateTime StarDate { get; set; }
        public Message Message { get; set; }
        public AppUser User { get; set; }
    }
}
