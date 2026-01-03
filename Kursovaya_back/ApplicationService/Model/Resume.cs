using System.ComponentModel.DataAnnotations;

namespace ApplicationService.Model
{
    public class Resume
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(200)]
        public string FullName { get; set; } = default!;

        [MaxLength(2000)]
        public string? About { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}
