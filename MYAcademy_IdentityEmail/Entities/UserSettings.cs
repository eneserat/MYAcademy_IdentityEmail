namespace MYAcademy_IdentityEmail.Entities
{
    public class UserSettings
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string Theme { get; set; } = "Light";

        public bool NotificationsEnabled { get; set; } = true;
    }
}
