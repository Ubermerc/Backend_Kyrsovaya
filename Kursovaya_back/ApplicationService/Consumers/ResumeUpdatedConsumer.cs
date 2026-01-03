
using ApplicationService.Model;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events;

namespace ApplicationService.Consumers
{
    public class ResumeUpdatedConsumer : IConsumer<ResumeUpdatedEvent>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ResumeUpdatedConsumer> _logger;

        public ResumeUpdatedConsumer(
            ApplicationDbContext context,
            ILogger<ResumeUpdatedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ResumeUpdatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation($"📨 ПОЛУЧЕНО ОБНОВЛЕНИЕ резюме для пользователя: {message.UserId}");

            try
            {
                var resume = await _context.Resumes
                    .FirstOrDefaultAsync(r => r.UserId == message.UserId);

                if (resume == null)
                {
                    _logger.LogWarning($"⚠️ Резюме для пользователя {message.UserId} не найдено в ApplicationService. Создаю новое.");

                    
                    resume = new Resume
                    {
                        Id = Guid.NewGuid(),
                        UserId = message.UserId,
                        FullName = message.FullName,
                        About = message.About,
                        Location = message.Location,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.Resumes.AddAsync(resume);
                }
                else
                {
                   
                    resume.FullName = message.FullName;
                    resume.About = message.About;
                    resume.Location = message.Location;
                    resume.UpdatedAt = message.UpdatedAt;

                    _logger.LogInformation($"🔄 Обновлено резюме пользователя: {message.UserId}");
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"✅ Резюме обновлено в ApplicationService БД");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Ошибка обновления резюме для пользователя {message.UserId}");
                throw;
            }
        }
    }
}