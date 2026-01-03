using Microsoft.EntityFrameworkCore;
using static MassTransit.ValidationResultExtensions;

namespace ProfileService.Models
{
    public class ProfileDbContext : DbContext
    {
        public ProfileDbContext(DbContextOptions<ProfileDbContext> options)
            : base(options) 
        { 
        }

        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Experience> Experiences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("profile");
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Skill>()
                    .Property(s => s.Level)
                    .HasConversion<string>();
            modelBuilder.Entity<Experience>()
                .Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone");

            modelBuilder.Entity<Experience>()
                .Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone");

        }
    }
}
