namespace FeatureFlagEngine.Models
{
    public class FeatureFlag
    {
        public string Key { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool DefaultEnabled { get; set; }
    }
}