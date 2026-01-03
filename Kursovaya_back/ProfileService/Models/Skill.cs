using System.ComponentModel.DataAnnotations;

namespace ProfileService.Models
{
    public class Skill
    {
        public Guid Id { get; set; }

        [Required]
        public Guid ResumeId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        [Required]
        public SkillLevel Level { get; set; }

        public Resume Resume { get; set; } = default!;
    }

    public enum SkillLevel
    {
        Basic = 1,        // Базовый
        Intermediate = 2,// Средний
        Advanced = 3,    // Продвинутый
        Expert = 4       // Эксперт
    }
}
