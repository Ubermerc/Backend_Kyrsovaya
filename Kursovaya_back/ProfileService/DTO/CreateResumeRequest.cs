namespace ProfileService.DTO
{
    public class CreateResumeRequest
    {
        public string FullName { get; set; } = default!;
        public string? About { get; set; }
        public string? Location { get; set; }
    }
}
