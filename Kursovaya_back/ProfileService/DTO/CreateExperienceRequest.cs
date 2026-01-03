namespace ProfileService.DTO
{
    public class CreateExperienceRequest
    {
        public string CompanyName { get; set; } = default!;
        public string Position { get; set; } = default!;
        public string? Description { get; set; }
        public string StartDate { get; set; } = default!;
        public string? EndDate { get; set; }
    }
    public class UpdateExperienceRequest
    {
        public string CompanyName { get; set; } = default!;
        public string Position { get; set; } = default!;
        public string? Description { get; set; }
        public string StartDate { get; set; } = default!;
        public string? EndDate { get; set; }
    }
    public class ExperienceResponse
    {
        public Guid Id { get; set; }
        public string CompanyName { get; set; } = default!;
        public string Position { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
