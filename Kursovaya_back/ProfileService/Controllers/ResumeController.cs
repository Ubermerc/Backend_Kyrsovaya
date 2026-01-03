using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfileService.DTO;
using ProfileService.Models;
using System.Security.Claims;
using Shared.Contracts.Events;

namespace ProfileService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly ProfileDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<ResumeController> _logger;

        public ResumeController(
            ProfileDbContext context,
            IPublishEndpoint publishEndpoint,
            ILogger<ResumeController> logger)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        [Authorize(Roles = "JobSeeker")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateResumeRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var exists = await _context.Resumes.AnyAsync(r => r.UserId == userId);
            if (exists)
                return BadRequest("Resume already exists");

            var resume = new Resume
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FullName = request.FullName,
                About = request.About,
                Location = request.Location,
                CreatedAt = DateTime.UtcNow,
                IsPublished = false
            };

            _context.Resumes.Add(resume);
            await _context.SaveChangesAsync();

            try
            {
                await _publishEndpoint.Publish(new ResumeCreatedEvent
                {
                    UserId = userId,
                    ResumeId = resume.Id,
                    FullName = resume.FullName,
                    About = resume.About,
                    Location = resume.Location,
                    CreatedAt = resume.CreatedAt
                });

                _logger.LogInformation($" Отправлено событие ResumeCreatedEvent для пользователя {userId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $" Ошибка отправки события для пользователя {userId}");
            }

            return Ok(new ResumeResponse
            {
                Id = resume.Id,
                FullName = resume.FullName,
                About = resume.About,
                Location = resume.Location,
                IsPublished = resume.IsPublished
            });
        }
        [Authorize(Roles = "JobSeeker")]
        [HttpPut]
        public async Task<IActionResult> Update(UpdateResumeRequest request)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var resume = await _context.Resumes
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (resume == null)
                return NotFound("Resume not found");

            resume.FullName = request.FullName;
            resume.About = request.About;
            resume.Location = request.Location;
            resume.IsPublished = request.IsPublished;
            resume.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            try
            {
                await _publishEndpoint.Publish(new ResumeUpdatedEvent
                {
                    UserId = userId,
                    FullName = resume.FullName,
                    About = resume.About,
                    Location = resume.Location,
                    UpdatedAt = resume.UpdatedAt.Value
                });

                _logger.LogInformation($"✅ Отправлено событие ResumeUpdatedEvent для пользователя {userId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Ошибка отправки события обновления для пользователя {userId}");
            }

            return Ok(new ResumeResponse
            {
                Id = resume.Id,
                FullName = resume.FullName,
                About = resume.About,
                Location = resume.Location,
                IsPublished = resume.IsPublished
            });
        }

        [Authorize(Roles = "JobSeeker")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMy()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var resume = await _context.Resumes
                .Include(r => r.Skills)
                .Include(r => r.Experiences)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (resume == null)
                return NotFound();

            return Ok(new ResumeFullResponse
            {
                Id = resume.Id,
                FullName = resume.FullName,
                About = resume.About,
                Location = resume.Location,
                IsPublished = resume.IsPublished,

                Skills = resume.Skills.Select(s => new SkillResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Level = (SkillLevel)(int)s.Level
                }).ToList(),

                Experiences = resume.Experiences.Select(e => new ExperienceResponse
                {
                    Id = e.Id,
                    CompanyName = e.CompanyName,
                    Position = e.Position,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate
                }).ToList()
            });
        }

    }
}
