namespace JobService.Models
{
    public class UpdateJobRequest
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal? SalaryFrom { get; set; }
        public decimal? SalaryTo { get; set; }
        public string Location { get; set; } = null!;
    }

    public class JobResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal? SalaryFrom { get; set; }
        public decimal? SalaryTo { get; set; }
        public string Location { get; set; } = default!;
        public string EmployerName { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }
}