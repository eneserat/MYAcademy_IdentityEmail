namespace MYAcademy_IdentityEmail.ViewModels
{
    public class DashoardViewModel
    {
        public int TotalMessages { get; set; }
        public int InboxMessages { get; set; }
        public int SentMessages { get; set; }
        public int UnreadMessages { get; set; }
        public int DraftCount { get; set; }
        public int ArchiveCount { get; set; }
        public int TrashCount { get; set; }

        public List<string> WeeklyLabels { get; set; } = new();
        public List<int> WeeklyInboxCounts { get; set; } = new();
        public List<int> WeeklySentCounts { get; set; } = new();
    }
}
