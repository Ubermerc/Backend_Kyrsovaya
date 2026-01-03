using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Events;

public record EmployerCreatedEvent
{
    public Guid EmployerId { get; init; }
    public Guid UserId { get; init; }
    public string Email { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record EmployerDeletedEvent
{
    public Guid UserId { get; init; }
    public DateTime DeletedAt { get; init; }
}

public record JobApplicationCreatedEvent
{
    public Guid ApplicationId { get; init; }
    public Guid JobId { get; init; }
    public Guid JobSeekerId { get; init; }
    public DateTime AppliedAt { get; init; }
}

public record ResumeCreatedEvent
{
    public Guid UserId { get; init; }
    public Guid ResumeId { get; init; }
    public string FullName { get; init; }
    public string? About { get; init; }
    public string? Location { get; init; }
    public DateTime CreatedAt { get; init; }
}
public record ResumeUpdatedEvent
{
    public Guid UserId { get; init; }
    public string FullName { get; init; }
    public string? About { get; init; }
    public string? Location { get; init; }
    public DateTime UpdatedAt { get; init; }
}