using System.ComponentModel.DataAnnotations;

namespace ApplicationService.DTO
{
    public class CreateJobApplicationDto
    {
        [Required]
        public int VacancyId { get; set; }

        [MaxLength(2000)]
        public string? CoverLetter { get; set; }
    }
}
