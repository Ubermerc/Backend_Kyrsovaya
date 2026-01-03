using JobService.Models;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace JobService.Consumers
{
    public class JobApplicationCreatedConsumer : IConsumer<JobApplicationCreatedEvent>
    {
        private readonly ILogger<JobApplicationCreatedConsumer> _logger;
        private readonly JobDbContext _context;

        public JobApplicationCreatedConsumer(
            ILogger<JobApplicationCreatedConsumer> logger,
            JobDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task Consume(ConsumeContext<JobApplicationCreatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation($"Received JobApplicationCreatedEvent: " +
                $"ApplicationId={message.ApplicationId}, JobId={message.JobId}");


            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == message.JobId);

            if (job != null)
            {
                _logger.LogInformation($"Job {job.Title} received application from {message.JobSeekerId}");
            }
        }
    }
}