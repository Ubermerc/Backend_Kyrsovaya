using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace AuthService.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {

    }
    public class ApplicationRole : IdentityRole<Guid>
    {

    }
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationRole>().HasData(
                 new ApplicationRole
                 {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = RoleNames.Admin,
                    NormalizedName = RoleNames.Admin.ToUpper(),
                    ConcurrencyStamp = "ADMIN_STAMP"
                 },
                 new ApplicationRole
                 {
                     Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                     Name = RoleNames.Employer,
                     NormalizedName = RoleNames.Employer.ToUpper(),
                     ConcurrencyStamp = "EMPLOYER_STAMP"
                 },
                 new ApplicationRole
                 {
                      Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                      Name = RoleNames.JobSeeker,
                      NormalizedName = RoleNames.JobSeeker.ToUpper(),
                      ConcurrencyStamp = "JOBSEEKER_STAMP"
                 }
                 );
        }
    }
}
