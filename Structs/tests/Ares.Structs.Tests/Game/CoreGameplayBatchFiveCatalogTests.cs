using System.Collections.Immutable;
using Ares.Structs.Game.Pings;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="CoreGameplayBatchFiveCatalog"/>.
/// </summary>
public sealed class CoreGameplayBatchFiveCatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveDistinctPingInfoEntriesWithNullTitleSource()
    {
        ImmutableArray<PingInfoBatchFiveDefinition> all = CoreGameplayBatchFiveCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(p => p.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (PingInfoBatchFiveDefinition entry in all)
        {
            Assert.StartsWith("/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.EndsWith(entry.Name, entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.TitleSource);
            Assert.False(string.IsNullOrEmpty(entry.IconPath));
        }
    }

    [Fact]
    public void ObjectTagCounts_PreserveExplicitNulls()
    {
        ImmutableArray<PingInfoBatchFiveDefinition> all = CoreGameplayBatchFiveCatalog.All;

        Assert.Equal(15, all.Count(p => p.ObjectTag is null));
        Assert.Equal(10, all.Count(p => p.ObjectTag is not null));

        Assert.Null(CoreGameplayBatchFiveCatalog.ContainerWeaponCase.ObjectTag);
        Assert.Null(CoreGameplayBatchFiveCatalog.DummyRaider.ObjectTag);
        Assert.Null(CoreGameplayBatchFiveCatalog.DummyWasp.ObjectTag);
        Assert.Null(CoreGameplayBatchFiveCatalog.Kebab.ObjectTag);
    }

    [Fact]
    public void KeyEntries_PreserveExactCookedAssetSpellingsAndTags()
    {
        Assert.Equal(
            "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster",
            CoreGameplayBatchFiveCatalog.Harvester.IconPath);
        Assert.Equal("Loot.Activity.Harvester", CoreGameplayBatchFiveCatalog.Harvester.ObjectTag);

        Assert.Equal("Enemy.Courier.Taxi", CoreGameplayBatchFiveCatalog.EnemyCourier.ObjectTag);
        Assert.Equal("DialogueBucketParameter.Enemy.Reclaimer", CoreGameplayBatchFiveCatalog.EnemyCourier.DialogueTag);

        Assert.Equal("ID_ENEMY_KEBAB_NAME", CoreGameplayBatchFiveCatalog.Kebab.TitleKey);
        Assert.Equal("DialogueBucketParameter.Enemy.Hydra", CoreGameplayBatchFiveCatalog.Kebab.DialogueTag);
    }
}
