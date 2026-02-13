namespace FeatureFlagEngine.Models
{
    public class FlagOverride
    {
        public int Id { get; set; }
        public string FeatureKey { get; set; } = string.Empty;
        public OverrideType Type { get; set; }
        public string Target { get; set; } = string.Empty; // User ID, Group Name, or Region Code
        public bool Enabled { get; set; }
    }

    public enum OverrideType
    {
        User = 1,
        Group = 2,
        Region = 3 // Phase 2
    }
}