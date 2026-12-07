using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Context
{
    public class EmailContext : IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-K8G0IBR\\SQLEXPRESS;initial catalog = IdentityEmailDb;integrated security= true; trust server certificate = true");

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageStar> MessageStars { get; set; }
        public DbSet<MessageDelete> MessageDeletes { get; set; }
        public DbSet<MessageDraft> MessageDrafts { get; set; }
        public DbSet<MessageArsiv> MessageArsivs { get; set; }
        public DbSet<MessageAttachment> MessageAttachments { get; set; }
        public DbSet<UserSettings> UserSettings { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}
