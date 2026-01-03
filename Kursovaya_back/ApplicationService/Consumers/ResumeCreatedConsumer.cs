using ApplicationService.Model;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events;

namespace ApplicationService.Consumers
{
    public class ResumeCreatedConsumer : IConsumer<ResumeCreatedEvent>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ResumeCreatedConsumer> _logger;

        public ResumeCreatedConsumer(
            ApplicationDbContext context,
            ILogger<ResumeCreatedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ResumeCreatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation($" Получено событие ResumeCreatedEvent для пользователя: {message.UserId}");

            try
            {
               
                var existingResume = await _context.Resumes
                    .FirstOrDefaultAsync(r => r.UserId == message.UserId);

                if (existingResume == null)
                {
                   
                    var resume = new Resume
                    {
                        Id = message.ResumeId,
                        UserId = message.UserId,
                        FullName = message.FullName,
                        About = message.About,
                        Location = message.Location,
                        CreatedAt = message.CreatedAt
                    };

                    await _context.Resumes.AddAsync(resume);
                    _logger.LogInformation($" Создано новое резюме для пользователя: {message.UserId}");
                }
                else
                {
                    
                    existingResume.FullName = message.FullName;
                    existingResume.About = message.About;
                    existingResume.Location = message.Location;
                    existingResume.UpdatedAt = DateTime.UtcNow;

                    _logger.LogInformation($" Обновлено резюме для пользователя: {message.UserId}");
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $" Ошибка обработки события для пользователя {message.UserId}");
                throw;
            }
        }
    }
}