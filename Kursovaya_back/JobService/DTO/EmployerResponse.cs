namespace JobService.DTO
{
    public class EmployerResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = default!;
        public string CompanyName { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }

}
