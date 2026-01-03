namespace ProfileService.DTO
{
    public class UpdateResumeRequest
    {
        public string FullName { get; set; } = default!;
        public string? About { get; set; }
        public string? Location { get; set; }
        public bool IsPublished { get; set; }
    }
}
