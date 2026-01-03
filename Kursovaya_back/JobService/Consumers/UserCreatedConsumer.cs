using JobService.Models;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events;

namespace JobService.Consumers
{
    public class UserCreatedConsumer : IConsumer<UserCreatedEvent>
    {
        private readonly ILogger<UserCreatedConsumer> _logger;
        private readonly JobDbContext _context;

        public UserCreatedConsumer(
            ILogger<UserCreatedConsumer> logger,
            JobDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task Consume(ConsumeContext<UserCreatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation($"Received UserCreatedEvent for user: {message.UserId}, Role: {message.Role}");

            if (message.Role == "Employer")
            {
                var existingEmployer = await _context.Employers
                    .FirstOrDefaultAsync(e => e.UserId == message.UserId);

                if (existingEmployer == null)
                {
                    var employer = new Employer
                    {
                        Id = Guid.NewGuid(),
                        UserId = message.UserId,
                        Email = message.Email,
                        CreatedAt = message.CreatedAt
                    };

                    await _context.Employers.AddAsync(employer);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Created employer record for user: {message.UserId}");
                }
            }
        }
    }
}