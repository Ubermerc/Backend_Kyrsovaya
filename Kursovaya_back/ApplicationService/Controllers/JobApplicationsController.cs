using ApplicationService.DTO;
using ApplicationService.Model;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events;
using System.Security.Claims;

namespace ApplicationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobApplicationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;

        public JobApplicationsController(
            ApplicationDbContext context,
            IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }


        [Authorize(Roles = "JobSeeker")]
        [HttpPost]
        public async Task<IActionResult> Apply(CreateJobApplicationRequest request)
        {
            var jobSeekerId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var application = new JobApplication
            {
                Id = Guid.NewGuid(),
                JobId = request.JobId,
                JobSeekerId = jobSeekerId,
                AppliedAt = DateTime.UtcNow
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            await _publishEndpoint.Publish(new JobApplicationCreatedEvent
            {
                ApplicationId = application.Id,
                JobId = application.JobId,
                JobSeekerId = application.JobSeekerId,
                AppliedAt = application.AppliedAt
            });

            return Ok(new
            {
                ApplicationId = application.Id,
                Message = "Application submitted successfully"
            });
        }


        [Authorize(Roles = "Employer")]
        [HttpGet("by-job/{jobId}")]
        public async Task<IActionResult> GetByJob(Guid jobId)
        {
            var applications = await _context.JobApplications
                .Include(a => a.Resume) 
                .Where(a => a.JobId == jobId)
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new
                {
                    ApplicationId = a.Id,
                    JobId = a.JobId,
                    JobSeekerId = a.JobSeekerId,


                    FullName = a.Resume != null ? a.Resume.FullName : "Резюме не найдено",
                    About = a.Resume != null ? a.Resume.About : null,
                    Location = a.Resume != null ? a.Resume.Location : null,
                    ResumeCreatedAt = a.Resume != null ? a.Resume.CreatedAt : (DateTime?)null,


                    CoverLetter = a.CoverLetter,
                    AppliedAt = a.AppliedAt,
                    AppliedAgo = DateTime.UtcNow - a.AppliedAt
                })
                .ToListAsync();

            return Ok(applications);
        }
    }
}
