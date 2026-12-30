
using JobTracker.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<ProfessionalProfile> ProfessionalProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<JobApplication>()
            .Property(j => j.ApplicationDate)
            .HasColumnType("date");

            modelBuilder.Entity<User>()
            .HasOne(u => u.ProfessionalProfile)
            .WithOne(p => p.User)
            .HasForeignKey<ProfessionalProfile>(p => p.UserId);
        }
    }
}
