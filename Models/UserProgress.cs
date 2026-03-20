using Microsoft.AspNetCore.Identity;

namespace SkillNavigator.Models
{
    public class UserProgress
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        public int RoadmapStepId { get; set; }

        public bool IsCompleted { get; set; }

        public IdentityUser? User { get; set; }

        public RoadmapStep? RoadmapStep { get; set; }
    }
}