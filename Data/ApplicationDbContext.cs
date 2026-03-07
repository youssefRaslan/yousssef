using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using yousssef.Models;

namespace yousssef.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectImage> ProjectImages { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<Education> Educations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Project-ProjectImage relationship
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Images)
                .WithOne(pi => pi.Project)
                .HasForeignKey(pi => pi.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure indexes
            modelBuilder.Entity<Profile>()
                .HasIndex(p => p.Username)
                .IsUnique();

            modelBuilder.Entity<Profile>()
                .HasIndex(p => p.Email);

            modelBuilder.Entity<Project>()
                .HasIndex(p => p.Category);

            modelBuilder.Entity<Skill>()
                .HasIndex(s => s.Category);
        }
    }
}
