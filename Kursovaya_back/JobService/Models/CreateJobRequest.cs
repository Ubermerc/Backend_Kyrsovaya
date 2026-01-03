namespace JobService.Models
{
    public class CreateJobRequest
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal? SalaryFrom { get; set; }
        public decimal? SalaryTo { get; set; }
        public string Location { get; set; } = null!;
    }
}
