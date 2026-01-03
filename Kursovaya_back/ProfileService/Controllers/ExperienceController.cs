using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfileService.DTO;
using ProfileService.Models;
using System.Security.Claims;

namespace ProfileService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExperienceController : ControllerBase
    {
        private readonly ProfileDbContext _context;

        public ExperienceController(ProfileDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExperienceRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var resume = await _context.Resumes
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (resume == null)
                return NotFound("Resume not found");

            if (!DateTime.TryParse(request.StartDate, out var startDate))
                return BadRequest("Invalid startDate format. Use YYYY-MM-DD");

            DateTime? endDate = null;
            if (!string.IsNullOrWhiteSpace(request.EndDate))
            {
                if (!DateTime.TryParse(request.EndDate, out var parsedEnd))
                    return BadRequest("Invalid endDate format. Use YYYY-MM-DD");

                endDate = parsedEnd;
            }

            var experience = new Experience
            {
                Id = Guid.NewGuid(),
                ResumeId = resume.Id,
                CompanyName = request.CompanyName,
                Position = request.Position,
                Description = request.Description,
                StartDate = startDate,
                EndDate = endDate
            };

            _context.Experiences.Add(experience);
            await _context.SaveChangesAsync();

            return Ok(new ExperienceResponse
            {
                Id = experience.Id,
                CompanyName = experience.CompanyName,
                Position = experience.Position,
                Description = experience.Description,
                StartDate = experience.StartDate,
                EndDate = experience.EndDate
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateExperienceRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var experience = await _context.Experiences
                .Include(e => e.Resume)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (experience == null)
                return NotFound();

            if (experience.Resume.UserId != userId)
                return Forbid();

            if (!DateTime.TryParse(request.StartDate, out var startDate))
                return BadRequest("Invalid startDate format. Use YYYY-MM-DD");

            DateTime? endDate = null;
            if (!string.IsNullOrWhiteSpace(request.EndDate))
            {
                if (!DateTime.TryParse(request.EndDate, out var parsedEnd))
                    return BadRequest("Invalid endDate format. Use YYYY-MM-DD");

                endDate = parsedEnd;
            }

            experience.CompanyName = request.CompanyName;
            experience.Position = request.Position;
            experience.Description = request.Description;
            experience.StartDate = startDate;
            experience.EndDate = endDate;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var experience = await _context.Experiences
                .Include(e => e.Resume)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (experience == null)
                return NotFound();

            if (experience.Resume.UserId != userId)
                return Forbid();

            _context.Experiences.Remove(experience);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
