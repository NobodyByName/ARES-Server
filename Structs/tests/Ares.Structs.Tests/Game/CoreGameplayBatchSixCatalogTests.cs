using System.Collections.Immutable;
using Ares.Structs.Game.Pings;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="CoreGameplayBatchSixCatalog"/>.
/// </summary>
public sealed class CoreGameplayBatchSixCatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveDistinctPingInfoEntriesWithNullTitleSource()
    {
        ImmutableArray<PingInfoBatchSixDefinition> all = CoreGameplayBatchSixCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(p => p.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(p => p.DialogueTag).Distinct(StringComparer.Ordinal).Count());

        foreach (PingInfoBatchSixDefinition entry in all)
        {
            Assert.StartsWith("/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.EndsWith(entry.Name, entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.TitleSource);
            Assert.Null(entry.ObjectTag);
        }
    }

    [Fact]
    public void AbsentIconCounts_PreserveExplicitNulls()
    {
        ImmutableArray<PingInfoBatchSixDefinition> all = CoreGameplayBatchSixCatalog.All;

        Assert.Equal(1, all.Count(p => p.IconPath is null));
        Assert.Equal(24, all.Count(p => p.IconPath is not null));
        Assert.Null(CoreGameplayBatchSixCatalog.RedirectionTransmitterDeployed.IconPath);
    }

    [Fact]
    public void KeyEntries_PreserveExactLocalizationKeysAndTags()
    {
        Assert.Equal("ID_ITEMNAMES_RECHARGEABLE_BATTEWRY", CoreGameplayBatchSixCatalog.RechargeableBattery.TitleKey);
        Assert.Equal("DialogueBucketParameter.Object.DeployedCollectorBeacon", CoreGameplayBatchSixCatalog.RedirectionTransmitterDeployed.DialogueTag);
        Assert.Equal("ID_WORLDOBJECT_RAIDERCACHE", CoreGameplayBatchSixCatalog.RaiderCache.TitleKey);
        Assert.Equal("DialogueBucketParameter.Object.LootContainer.RaiderCache", CoreGameplayBatchSixCatalog.RaiderCache.DialogueTag);
        Assert.Equal("ID_WORLDOBJECT_INDUSTRIALRECHARGER", CoreGameplayBatchSixCatalog.QuestObjectiveBatteryChargeStation.TitleKey);
    }
}
