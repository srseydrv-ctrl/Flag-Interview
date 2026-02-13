using FeatureFlagEngine.Models;

namespace FeatureFlagEngine.Services
{
    public interface IFeatureFlagService
    {
        Task<List<FeatureFlag>> GetAllFlagsAsync();
        Task<FeatureFlag?> GetFlagAsync(string key);
        Task CreateFlagAsync(FeatureFlag flag);
        Task UpdateFlagAsync(FeatureFlag flag);
        Task DeleteFlagAsync(string key);
        
        // Evaluation
        Task<bool> IsEnabledAsync(string key, EvaluationContext context);
        
        // Overrides
        Task AddOverrideAsync(string key, FlagOverride overrideObj);
        Task RemoveOverrideAsync(int overrideId);
    }
}