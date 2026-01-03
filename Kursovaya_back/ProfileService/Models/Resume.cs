using System.ComponentModel.DataAnnotations;

namespace ProfileService.Models
{
    public class Resume
    {
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(200)]
        public string FullName { get; set; } = default!;

        [MaxLength(2000)]
        public string? About { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        public bool IsPublished { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Skill> Skills { get; set; } = new List<Skill>();
        public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
    }
}
