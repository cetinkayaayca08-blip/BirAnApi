using Microsoft.EntityFrameworkCore;
using BirAnApi.Models;

namespace BirAnApi.Data
{
    public class BirAnContext : DbContext
    {
        public BirAnContext(DbContextOptions<BirAnContext> options) : base(options)
        {
        }

        // Mevcut tablolar
        public DbSet<Category> Categories { get; set; }
        public DbSet<Event> Events { get; set; }

        // Yeni 8 tablo (Toplam 10 tablo)
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<TicketType> TicketTypes { get; set; }
        public DbSet<EventTag> EventTags { get; set; }
        public DbSet<EventTagAssignment> EventTagAssignments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserInterest> UserInterests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UserRole çoka-çok birleşik anahtar
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Venue -> City
            modelBuilder.Entity<Venue>()
                .HasOne(v => v.City)
                .WithMany(c => c.Venues)
                .HasForeignKey(v => v.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Registration -> User & Event
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.User)
                .WithMany(u => u.Registrations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Event)
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> User & Event
            modelBuilder.Entity<Review>()
                .HasOne(rv => rv.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(rv => rv.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(rv => rv.Event)
                .WithMany()
                .HasForeignKey(rv => rv.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // Favorite -> User & Event
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Event)
                .WithMany()
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // Başlangıç rolleri (Seed Data)
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, RoleName = "Admin" },
                new Role { Id = 2, RoleName = "Organizer" },
                new Role { Id = 3, RoleName = "Attendee" }
            );
        }
    }
}