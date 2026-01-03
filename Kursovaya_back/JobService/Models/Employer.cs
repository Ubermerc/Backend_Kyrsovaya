namespace JobService.Models
{
    public class Employer
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } 
        public string Email { get; set; } = default!;
        public string? CompanyName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
