using System.ComponentModel.DataAnnotations;

namespace SkillNavigator.Models
{
    public class RoadmapStep
    {
        public int Id { get; set; }

        [Required]
        public string StepName { get; set; } = "";

        public int CareerPathId { get; set; }

        // Navigation property
        public CareerPath? CareerPath { get; set; }
    }
}