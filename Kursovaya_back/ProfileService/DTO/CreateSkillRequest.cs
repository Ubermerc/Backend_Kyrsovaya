using ProfileService.Models;

namespace ProfileService.DTO
{
    public class CreateSkillRequest
    {
        public string Name { get; set; } = default!;
        public SkillLevel Level { get; set; }
    }
    public class UpdateSkillRequest
    {
        public string Name { get; set; } = default!;
        public SkillLevel Level { get; set; }
    }
    public class SkillResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public SkillLevel Level { get; set; }
    }
}
