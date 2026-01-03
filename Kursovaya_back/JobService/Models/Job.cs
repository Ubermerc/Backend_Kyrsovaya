using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobService.Models
{
    public class Job
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = default!;

        [Required]
        [MaxLength(5000)]
        public string Description { get; set; } = default!;

        public decimal? SalaryFrom { get; set; }
        public decimal? SalaryTo { get; set; }

        [Required]
        public string Location { get; set; } = default!;

        [Required]
        public Guid EmployerId { get; set; }

        [ForeignKey("EmployerId")]
        public virtual Employer Employer { get; set; } = default!;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
