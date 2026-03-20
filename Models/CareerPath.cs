namespace SkillNavigator.Models
{
    public class CareerPath
    {
        public int Id { get; set; }

        public string CareerName { get; set; } = "";

        public string Description { get; set; } = "";

        // Navigation property
        public List<RoadmapStep> RoadmapSteps { get; set; } = new();
    }
}