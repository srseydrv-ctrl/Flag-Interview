using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FeatureFlagEngine.Data;
using FeatureFlagEngine.Models;
using FeatureFlagEngine.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class FeatureFlagServiceTests
{
    private AppDbContext GetDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    private FeatureFlagService GetService(AppDbContext db) => new FeatureFlagService(db);

    [Fact]
    public async Task GetAllFlagsAsync_ReturnsAllFlags()
    {
        var db = GetDbContext(nameof(GetAllFlagsAsync_ReturnsAllFlags));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.Features.Add(new FeatureFlag { Key = "B", Description = "desc2", DefaultEnabled = false });
        db.SaveChanges();
        var service = GetService(db);

        var result = await service.GetAllFlagsAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetFlagAsync_ReturnsFlag_WhenExists()
    {
        var db = GetDbContext(nameof(GetFlagAsync_ReturnsFlag_WhenExists));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var result = await service.GetFlagAsync("A");

        Assert.NotNull(result);
        Assert.Equal("A", result.Key);
    }

    [Fact]
    public async Task GetFlagAsync_ReturnsNull_WhenNotExists()
    {
        var db = GetDbContext(nameof(GetFlagAsync_ReturnsNull_WhenNotExists));
        var service = GetService(db);

        var result = await service.GetFlagAsync("X");

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateFlagAsync_AddsFlag()
    {
        var db = GetDbContext(nameof(CreateFlagAsync_AddsFlag));
        var service = GetService(db);
        var flag = new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true };

        await service.CreateFlagAsync(flag);

        Assert.Single(db.Features);
        Assert.Equal("A", db.Features.Find("A")?.Key);
    }

    [Fact]
    public async Task CreateFlagAsync_Throws_WhenDuplicateKey()
    {
        var db = GetDbContext(nameof(CreateFlagAsync_Throws_WhenDuplicateKey));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.SaveChanges();
        var service = GetService(db);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateFlagAsync(new FeatureFlag { Key = "A", Description = "desc2", DefaultEnabled = false }));
    }

    [Fact]
    public async Task UpdateFlagAsync_UpdatesFlag()
    {
        var db = GetDbContext(nameof(UpdateFlagAsync_UpdatesFlag));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var updated = new FeatureFlag { Key = "A", Description = "new", DefaultEnabled = false };
        await service.UpdateFlagAsync(updated);

        var flag = db.Features.Find("A");
        Assert.Equal("new", flag.Description);
        Assert.False(flag.DefaultEnabled);
    }

    [Fact]
    public async Task UpdateFlagAsync_Throws_WhenNotFound()
    {
        var db = GetDbContext(nameof(UpdateFlagAsync_Throws_WhenNotFound));
        var service = GetService(db);

        var updated = new FeatureFlag { Key = "X", Description = "desc", DefaultEnabled = true };
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateFlagAsync(updated));
    }

    [Fact]
    public async Task DeleteFlagAsync_RemovesFlag_WhenExists()
    {
        var db = GetDbContext(nameof(DeleteFlagAsync_RemovesFlag_WhenExists));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.SaveChanges();
        var service = GetService(db);

        await service.DeleteFlagAsync("A");

        Assert.Empty(db.Features);
    }

    [Fact]
    public async Task DeleteFlagAsync_DoesNothing_WhenNotExists()
    {
        var db = GetDbContext(nameof(DeleteFlagAsync_DoesNothing_WhenNotExists));
        var service = GetService(db);

        await service.DeleteFlagAsync("X");

        Assert.Empty(db.Features);
    }

    [Fact]
    public async Task AddOverrideAsync_AddsOverride()
    {
        var db = GetDbContext(nameof(AddOverrideAsync_AddsOverride));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var ov = new FlagOverride { Type = OverrideType.User, Target = "user1", Enabled = true };
        await service.AddOverrideAsync("A", ov);

        Assert.Single(db.Overrides);
        Assert.Equal("A", db.Overrides.FirstAsync().Result.FeatureKey);
    }

    [Fact]
    public async Task AddOverrideAsync_Throws_WhenDuplicate()
    {
        var db = GetDbContext(nameof(AddOverrideAsync_Throws_WhenDuplicate));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.Overrides.Add(new FlagOverride { FeatureKey = "A", Type = OverrideType.User, Target = "user1", Enabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var ov = new FlagOverride { Type = OverrideType.User, Target = "user1", Enabled = false };
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddOverrideAsync("A", ov));
    }

    [Fact]
    public async Task RemoveOverrideAsync_RemovesOverride_WhenExists()
    {
        var db = GetDbContext(nameof(RemoveOverrideAsync_RemovesOverride_WhenExists));
        var ov = new FlagOverride { Id = 1, FeatureKey = "A", Type = OverrideType.User, Target = "user1", Enabled = true };
        db.Overrides.Add(ov);
        db.SaveChanges();
        var service = GetService(db);

        await service.RemoveOverrideAsync(1);

        Assert.Empty(db.Overrides);
    }

    [Fact]
    public async Task RemoveOverrideAsync_DoesNothing_WhenNotExists()
    {
        var db = GetDbContext(nameof(RemoveOverrideAsync_DoesNothing_WhenNotExists));
        var service = GetService(db);

        await service.RemoveOverrideAsync(99);

        Assert.Empty(db.Overrides);
    }

    [Fact]
    public async Task IsEnabledAsync_ReturnsFalse_WhenFlagMissing()
    {
        var db = GetDbContext(nameof(IsEnabledAsync_ReturnsFalse_WhenFlagMissing));
        var service = GetService(db);

        var result = await service.IsEnabledAsync("X", new EvaluationContext());

        Assert.False(result);
    }

    [Fact]
    public async Task IsEnabledAsync_UserOverride_TakesPrecedence()
    {
        var db = GetDbContext(nameof(IsEnabledAsync_UserOverride_TakesPrecedence));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = false });
        db.Overrides.Add(new FlagOverride { FeatureKey = "A", Type = OverrideType.User, Target = "user1", Enabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var ctx = new EvaluationContext { UserId = "user1" };
        var result = await service.IsEnabledAsync("A", ctx);

        Assert.True(result);
    }

    [Fact]
    public async Task IsEnabledAsync_GroupOverride_TakesPrecedence_IfNoUserOverride()
    {
        var db = GetDbContext(nameof(IsEnabledAsync_GroupOverride_TakesPrecedence_IfNoUserOverride));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = false });
        db.Overrides.Add(new FlagOverride { FeatureKey = "A", Type = OverrideType.Group, Target = "group1", Enabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var ctx = new EvaluationContext { GroupId = "group1" };
        var result = await service.IsEnabledAsync("A", ctx);

        Assert.True(result);
    }

    [Fact]
    public async Task IsEnabledAsync_RegionOverride_TakesPrecedence_IfNoUserOrGroupOverride()
    {
        var db = GetDbContext(nameof(IsEnabledAsync_RegionOverride_TakesPrecedence_IfNoUserOrGroupOverride));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = false });
        db.Overrides.Add(new FlagOverride { FeatureKey = "A", Type = OverrideType.Region, Target = "us", Enabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var ctx = new EvaluationContext { Region = "us" };
        var result = await service.IsEnabledAsync("A", ctx);

        Assert.True(result);
    }

    [Fact]
    public async Task IsEnabledAsync_ReturnsDefault_WhenNoOverrides()
    {
        var db = GetDbContext(nameof(IsEnabledAsync_ReturnsDefault_WhenNoOverrides));
        db.Features.Add(new FeatureFlag { Key = "A", Description = "desc", DefaultEnabled = true });
        db.SaveChanges();
        var service = GetService(db);

        var ctx = new EvaluationContext();
        var result = await service.IsEnabledAsync("A", ctx);

        Assert.True(result);
    }
}