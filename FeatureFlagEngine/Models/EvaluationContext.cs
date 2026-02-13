namespace FeatureFlagEngine.Models
{
    public class EvaluationContext
    {
        public string? UserId { get; set; }
        public string? GroupId { get; set; }
        public string? Region { get; set; } // Phase 2
    }
}