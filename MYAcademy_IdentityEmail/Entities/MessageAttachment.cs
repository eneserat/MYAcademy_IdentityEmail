namespace MYAcademy_IdentityEmail.Entities
{
    public class MessageAttachment
    {
        public int MessageAttachmentId { get; set; }

        public int MessageId { get; set; }

        public string FileName { get; set; }

        public string StoredFileName { get; set; }

        public string FilePath { get; set; }

        public string ContentType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; }

        public Message Message { get; set; }
    }
}