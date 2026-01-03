using Microsoft.EntityFrameworkCore;

namespace ApplicationService.Model
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Resume> Resumes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("application");

            modelBuilder.Entity<Resume>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId).IsUnique();
            });

   
            modelBuilder.Entity<JobApplication>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.JobId);
                entity.HasIndex(e => e.JobSeekerId);
                entity.HasIndex(e => e.AppliedAt);

                entity.HasOne(e => e.Resume)
                      .WithMany(r => r.Applications)
                      .HasForeignKey(e => e.JobSeekerId)
                      .HasPrincipalKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false);
            });
        }
    }
}
