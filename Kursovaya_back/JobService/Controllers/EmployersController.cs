using JobService.DTO;
using JobService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobService.Controllers
{
    [Authorize(Roles = "Employer")]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployersController : ControllerBase
    {
        private readonly JobDbContext _context;

        public EmployersController(JobDbContext context)
        {
            _context = context;
        }

        [HttpPost("profile")]
        public async Task<IActionResult> CreateOrUpdateProfile(CreateEmployerProfileRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var email = User.FindFirstValue(ClaimTypes.Email)!;

            var existingEmployer = await _context.Employers
                .FirstOrDefaultAsync(e => e.UserId == userId);

          
            if (existingEmployer != null)
            {
                existingEmployer.CompanyName = request.CompanyName;
                existingEmployer.Email = email; 
                await _context.SaveChangesAsync();

                return Ok(new EmployerResponse
                {
                    Id = existingEmployer.Id,
                    Email = existingEmployer.Email,
                    CompanyName = existingEmployer.CompanyName!,
                    CreatedAt = existingEmployer.CreatedAt
                });
            }

            var employer = new Employer
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Email = email,
                CompanyName = request.CompanyName,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employers.Add(employer);
            await _context.SaveChangesAsync();

            return Ok(new EmployerResponse
            {
                Id = employer.Id,
                Email = employer.Email,
                CompanyName = employer.CompanyName!,
                CreatedAt = employer.CreatedAt
            });
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var employer = await _context.Employers
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employer == null)
                return NotFound("Employer profile not found");

            return Ok(new EmployerResponse
            {
                Id = employer.Id,
                Email = employer.Email,
                CompanyName = employer.CompanyName!,
                CreatedAt = employer.CreatedAt
            });
        }
    }
}
