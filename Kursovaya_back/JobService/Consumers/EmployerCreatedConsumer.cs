using JobService.Models;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events;

namespace JobService.Consumers
{
    public class EmployerCreatedConsumer : IConsumer<EmployerCreatedEvent>
    {
        private readonly ILogger<EmployerCreatedConsumer> _logger;
        private readonly JobDbContext _context;

        public EmployerCreatedConsumer(
            ILogger<EmployerCreatedConsumer> logger,
            JobDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task Consume(ConsumeContext<EmployerCreatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation($"Received EmployerCreatedEvent for user: {message.UserId}");

            var existingEmployer = await _context.Employers
                .FirstOrDefaultAsync(e => e.UserId == message.UserId);

            if (existingEmployer == null)
            {
                var employer = new Employer
                {
                    Id = message.EmployerId,
                    UserId = message.UserId,
                    Email = message.Email,
                    CreatedAt = message.CreatedAt
                };

                await _context.Employers.AddAsync(employer);
            }
            else
            {
                existingEmployer.Email = message.Email;
                existingEmployer.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation($"Processed employer record for user: {message.UserId}");
        }
    }
}