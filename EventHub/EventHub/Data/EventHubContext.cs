using System;
using System.Collections.Generic;
using System.Text;

using EventHub.Models;
using EventHub.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Data
{
    public class EventHubContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS04;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new OrganizerProfileConfiguration());
            modelBuilder.ApplyConfiguration(new EventConfiguration());

            modelBuilder.Entity<Badge>(b =>
            {
                b.HasOne(x => x.Attendee)
                 .WithOne(a => a.Badge)
                 .HasForeignKey<Badge>(x => x.AttendeeId)
                 .IsRequired();

                b.HasIndex(x => x.BadgeNumber)
                 .IsUnique();
            });
        }
    }
}