using Microsoft.AspNetCore.Authorization;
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
    public class SkillController : ControllerBase
    {
        private readonly ProfileDbContext _context;

        public SkillController(ProfileDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "JobSeeker")]
        [HttpPost]
        public async Task<IActionResult> AddSkill(Guid resumeId, CreateSkillRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var resume = await _context.Resumes
                .FirstOrDefaultAsync(r => r.Id == resumeId && r.UserId == userId);

            if (resume == null)
                return NotFound("Resume not found");

            var skill = new Skill
            {
                Id = Guid.NewGuid(),
                ResumeId = resumeId,
                Name = request.Name,
                Level = request.Level
            };

            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();

            return Ok(new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Level = skill.Level
            });
        }

        [Authorize(Roles = "JobSeeker")]
        [HttpPut("{skillId}")]
        public async Task<IActionResult> UpdateSkill(
            Guid resumeId,
            Guid skillId,
            UpdateSkillRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var skill = await _context.Skills
                .Include(s => s.Resume)
                .FirstOrDefaultAsync(s =>
                    s.Id == skillId &&
                    s.ResumeId == resumeId &&
                    s.Resume.UserId == userId);

            if (skill == null)
                return NotFound();

            skill.Name = request.Name;
            skill.Level = request.Level;

            await _context.SaveChangesAsync();
            return NoContent();
        }


        [Authorize(Roles = "JobSeeker")]
        [HttpDelete("{skillId}")]
        public async Task<IActionResult> DeleteSkill(Guid resumeId, Guid skillId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var skill = await _context.Skills
                .Include(s => s.Resume)
                .FirstOrDefaultAsync(s =>
                    s.Id == skillId &&
                    s.ResumeId == resumeId &&
                    s.Resume.UserId == userId);

            if (skill == null)
                return NotFound();

            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
