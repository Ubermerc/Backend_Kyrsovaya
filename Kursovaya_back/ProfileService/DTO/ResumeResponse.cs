namespace ProfileService.DTO
{
    public class ResumeResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string? About { get; set; }
        public string? Location { get; set; }
        public bool IsPublished { get; set; }
    }
    public class ResumeFullResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string? About { get; set; }
        public string? Location { get; set; }
        public bool IsPublished { get; set; }

        public List<SkillResponse> Skills { get; set; } = new();
        public List<ExperienceResponse> Experiences { get; set; } = new();
    }
}
