using JobService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;

namespace JobService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly JobDbContext _context;

        public JobsController(JobDbContext context)
        {
            _context = context;
        }


        [Authorize(Roles = "Employer")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateJobRequest request)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var employer = await _context.Employers
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employer == null)
            {
                return Forbid("Employer profile not found in Job Service");
            }

            var job = new Job
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                SalaryFrom = request.SalaryFrom,
                SalaryTo = request.SalaryTo,
                Location = request.Location,
                EmployerId = employer.Id,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();
            var response = new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                SalaryFrom = job.SalaryFrom,
                SalaryTo = job.SalaryTo,
                Location = job.Location,
                EmployerName = employer.Email, 
                CreatedAt = job.CreatedAt
            };

            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetJobs()
        {
            var jobs = await _context.Jobs
                .Include(j => j.Employer)
                .Where(j => j.IsActive)
                .OrderByDescending(j => j.CreatedAt)
                .Select(j => new JobResponse
                {
                    Id = j.Id,
                    Title = j.Title,
                    Description = j.Description,
                    SalaryFrom = j.SalaryFrom,
                    SalaryTo = j.SalaryTo,
                    Location = j.Location,
                    EmployerName = j.Employer.Email, 
                    CreatedAt = j.CreatedAt
                })
                .ToListAsync();

            return Ok(jobs);
        }

        [Authorize(Roles = "Employer")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyJobs()
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var employer = await _context.Employers
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employer == null)
            {
                return Forbid("Employer profile not found");
            }

            var jobs = await _context.Jobs
             .Where(j => j.EmployerId == employer.Id && j.IsActive)
             .OrderByDescending(j => j.CreatedAt)
             .Select(j => new JobResponse
             {
                 Id = j.Id,
                 Title = j.Title,
                 Description = j.Description,
                 SalaryFrom = j.SalaryFrom,
                 SalaryTo = j.SalaryTo,
                 Location = j.Location,
                 EmployerName = employer.Email,
                 CreatedAt = j.CreatedAt
             })
             .ToListAsync();

            return Ok(jobs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJob(Guid id)
        {
            var job = await _context.Jobs
                .Include(j => j.Employer)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null || !job.IsActive)
                return NotFound();

            var response = new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                SalaryFrom = job.SalaryFrom,
                SalaryTo = job.SalaryTo,
                Location = job.Location,
                EmployerName = job.Employer.Email,
                CreatedAt = job.CreatedAt
            };

            return Ok(response);
        }

        [Authorize(Roles = "Employer")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(Guid id, UpdateJobRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var employer = await _context.Employers
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employer == null)
                return Forbid("Employer profile not found");

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            if (job.EmployerId != employer.Id)
                return Forbid();

            job.Title = request.Title;
            job.Description = request.Description;
            job.SalaryFrom = request.SalaryFrom;
            job.SalaryTo = request.SalaryTo;
            job.Location = request.Location;
            job.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            var response = new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                SalaryFrom = job.SalaryFrom,
                SalaryTo = job.SalaryTo,
                Location = job.Location,
                CreatedAt = job.CreatedAt,
            };
            return Ok(response);
        }
        [Authorize(Roles = "Employer")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(Guid id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var employer = await _context.Employers
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employer == null)
                return Forbid("Employer profile not found");

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            if (job.EmployerId != employer.Id)
                return Forbid();

            job.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}