using System.Collections.Immutable;
using Ares.Structs.Game.Pings;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="CoreGameplayBatchFourCatalog"/>.
/// </summary>
public sealed class CoreGameplayBatchFourCatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveDistinctPingInfoEntriesWithNullTitleSource()
    {
        ImmutableArray<PingInfoBatchFourDefinition> all = CoreGameplayBatchFourCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(p => p.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(p => p.DialogueTag).Distinct(StringComparer.Ordinal).Count());

        foreach (PingInfoBatchFourDefinition entry in all)
        {
            Assert.StartsWith("/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.EndsWith(entry.Name, entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.TitleSource);
        }
    }

    [Fact]
    public void AbsentIconAndObjectTagCounts_PreserveExplicitNulls()
    {
        ImmutableArray<PingInfoBatchFourDefinition> all = CoreGameplayBatchFourCatalog.All;

        Assert.Equal(4, all.Count(p => p.IconPath is null));
        Assert.Equal(21, all.Count(p => p.IconPath is not null));
        Assert.Equal(13, all.Count(p => p.ObjectTag is null));
        Assert.Equal(12, all.Count(p => p.ObjectTag is not null));

        Assert.Null(CoreGameplayBatchFourCatalog.ThermalRock.IconPath);
        Assert.Null(CoreGameplayBatchFourCatalog.RedirectionTransmitterPanel.IconPath);
        Assert.Null(CoreGameplayBatchFourCatalog.RedirectionTransmitterDropDebris.IconPath);
        Assert.Null(CoreGameplayBatchFourCatalog.RedirectionTransmitterDrop.IconPath);
    }

    [Fact]
    public void KeyEntries_PreserveExactLocalizationAndTags()
    {
        Assert.Equal("Enemy.Assault.Light.Flying.Drone", CoreGameplayBatchFourCatalog.Wasp.ObjectTag);
        Assert.Equal("DialogueBucketParameter.Enemy.LightDrone", CoreGameplayBatchFourCatalog.Wasp.DialogueTag);

        Assert.Equal("ID_ENEMY_RUNNER", CoreGameplayBatchFourCatalog.Shredder.TitleKey);
        Assert.Equal("Enemy.Assault.Heavy.Ground", CoreGameplayBatchFourCatalog.Shredder.ObjectTag);

        Assert.Equal("WorldItem.RechargeStation.PayloadStation", CoreGameplayBatchFourCatalog.SupplyCallStation.ObjectTag);
        Assert.Equal("ID_MARKER_ARC_PAYLOAD_DROP", CoreGameplayBatchFourCatalog.RedirectionTransmitterDrop.TitleKey);
    }
}
