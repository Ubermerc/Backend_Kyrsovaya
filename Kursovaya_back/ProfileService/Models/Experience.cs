using System.ComponentModel.DataAnnotations;

namespace ProfileService.Models
{
    public class Experience
    {
        public Guid Id { get; set; }

        [Required]
        public Guid ResumeId { get; set; }

        [Required, MaxLength(200)]
        public string CompanyName { get; set; } = default!;

        [Required, MaxLength(200)]
        public string Position { get; set; } = default!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public Resume Resume { get; set; } = default!;
    }
}
