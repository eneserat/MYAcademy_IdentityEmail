namespace MYAcademy_IdentityEmail.ViewModels
{
    public class NotificationListViewModel
    {
        public List<NotificationViewModel> Notifications { get; set; }
           = new List<NotificationViewModel>();

        public int TotalCount { get; set; }

        public int UnreadCount { get; set; }

        public int ReadCount { get; set; }
    }
}
