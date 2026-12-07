namespace MYAcademy_IdentityEmail.ViewModels
{
    public class CategoryMessageViewModel
    {

        public int MessageId { get; set; }

        public string OtherPersonName { get; set; }

        public string OtherPersonEmail { get; set; }

        public string Subject { get; set; }

        public string MessageDetail { get; set; }

        public DateTime SendDate { get; set; }

        public bool IsRead { get; set; }

        public string CategoryName { get; set; }

        public bool IsReceived { get; set; }

        public bool IsStarred { get; set; }
    }
}
