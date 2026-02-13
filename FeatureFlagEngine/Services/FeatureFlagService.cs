using Microsoft.EntityFrameworkCore;
using FeatureFlagEngine.Data;
using FeatureFlagEngine.Models;

namespace FeatureFlagEngine.Services
{
    public class FeatureFlagService : IFeatureFlagService
    {
        private readonly AppDbContext _db;

        public FeatureFlagService(AppDbContext db)
        {
            _db = db;
        }

        // --- CRUD ---
        public async Task<List<FeatureFlag>> GetAllFlagsAsync()
        {
            return await _db.Features.ToListAsync();
        }

        public async Task<FeatureFlag?> GetFlagAsync(string key)
        {
            return await _db.Features.FindAsync(key);
        }

        public async Task CreateFlagAsync(FeatureFlag flag)
        {
            if (await _db.Features.AnyAsync(f => f.Key == flag.Key))
                throw new ArgumentException("Feature key already exists.");
            
            await _db.Features.AddAsync(flag);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateFlagAsync(FeatureFlag flag)
        {
            var existing = await _db.Features.FindAsync(flag.Key);
            if (existing == null) throw new ArgumentException("Flag not found.");

            existing.Description = flag.Description;
            existing.DefaultEnabled = flag.DefaultEnabled;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteFlagAsync(string key)
        {
            var flag = await _db.Features.FindAsync(key);
            if (flag != null)
            {
                _db.Features.Remove(flag);
                await _db.SaveChangesAsync();
            }
        }

        // --- OVERRIDES ---
        public async Task AddOverrideAsync(string key, FlagOverride overrideObj)
        {
            // Check duplicates
            var exists = await _db.Overrides.AnyAsync(o => 
                o.FeatureKey == key && o.Type == overrideObj.Type && o.Target == overrideObj.Target);
            
            if (exists) throw new ArgumentException("Override for this target already exists.");

            overrideObj.FeatureKey = key;
            await _db.Overrides.AddAsync(overrideObj);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveOverrideAsync(int overrideId)
        {
            var ov = await _db.Overrides.FindAsync(overrideId);
            if (ov != null)
            {
                _db.Overrides.Remove(ov);
                await _db.SaveChangesAsync();
            }
        }

        // --- EVALUATION LOGIC (CORE CHALLENGE) ---
        public async Task<bool> IsEnabledAsync(string key, EvaluationContext context)
        {
            var flag = await _db.Features.FindAsync(key);
            if (flag == null) return false; // Default to false if missing

            // 1. User Override (Highest Priority)
            if (!string.IsNullOrEmpty(context.UserId))
            {
                var userOverride = await _db.Overrides
                    .FirstOrDefaultAsync(o => o.FeatureKey == key 
                                      && o.Type == OverrideType.User 
                                      && o.Target == context.UserId);
                if (userOverride != null) return userOverride.Enabled;
            }

            // 2. Group Override
            if (!string.IsNullOrEmpty(context.GroupId))
            {
                var groupOverride = await _db.Overrides
                    .FirstOrDefaultAsync(o => o.FeatureKey == key 
                                      && o.Type == OverrideType.Group 
                                      && o.Target == context.GroupId);
                if (groupOverride != null) return groupOverride.Enabled;
            }

            // 3. Region Override (Phase 2)
            if (!string.IsNullOrEmpty(context.Region))
            {
                var regionOverride = await _db.Overrides
                    .FirstOrDefaultAsync(o => o.FeatureKey == key 
                                      && o.Type == OverrideType.Region 
                                      && o.Target == context.Region);
                if (regionOverride != null) return regionOverride.Enabled;
            }

            // 4. Global Default
            return flag.DefaultEnabled;
        }
    }
}