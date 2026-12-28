using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsAndRaiderProjectsCatalog"/>.
/// </summary>
public sealed class OnlineItemsAndRaiderProjectsCatalogTests
{
    [Fact]
    public void OnlineItems_ContainAllFiveAssetsWithExplicitNullsForAbsentFields()
    {
        ImmutableArray<ExtractedOnlineItemDefinition> items = OnlineItemsAndRaiderProjectsCatalog.OnlineItems;

        Assert.Equal(5, items.Length);
        Assert.Equal(5, items.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (ExtractedOnlineItemDefinition item in items)
        {
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
        }

        Assert.Null(OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.ItemClass);
        Assert.Null(OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.DialogueObjectTag);
        Assert.Null(OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.ItemCategory);
        Assert.Null(OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.CanDrop);
        Assert.Null(OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.MustBeUniqueInInventory);
        Assert.Null(OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.MaxStackCount);
        Assert.Equal(["Online.Release.2.0"], OnlineItemsAndRaiderProjectsCatalog.UnlockOutpostCodexEntry.Tags);

        Assert.Equal(19, OnlineItemsAndRaiderProjectsCatalog.OutpostRoomsInstalled.ItemCategory);
        Assert.Equal(19, OnlineItemsAndRaiderProjectsCatalog.RoundsExtracted.ItemCategory);
        Assert.Equal(19, OnlineItemsAndRaiderProjectsCatalog.RoundsPlayed.ItemCategory);
        Assert.Equal(17, OnlineItemsAndRaiderProjectsCatalog.XpPoints.ItemCategory);
        Assert.False(OnlineItemsAndRaiderProjectsCatalog.XpPoints.CanDrop);
        Assert.True(OnlineItemsAndRaiderProjectsCatalog.XpPoints.MustBeUniqueInInventory);
        Assert.Equal(2000000000, OnlineItemsAndRaiderProjectsCatalog.XpPoints.MaxStackCount);
    }

    [Fact]
    public void RaiderProjects_ContainAllEightPersistenceDefinitionsWithUniqueAssetIds()
    {
        ImmutableArray<ExtractedRaiderProjectDefinition> projects = OnlineItemsAndRaiderProjectsCatalog.RaiderProjects;

        Assert.Equal(8, projects.Length);
        Assert.Equal(8, projects.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, projects.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, projects.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());

        Assert.Equal(1734418795, OnlineItemsAndRaiderProjectsCatalog.DeepBelow.AssetId);
        Assert.Equal(-1717035812, OnlineItemsAndRaiderProjectsCatalog.ExpeditionSeason01.AssetId);
        Assert.Equal("Online.RaiderProject.Expedition.Season1", OnlineItemsAndRaiderProjectsCatalog.ExpeditionSeason01.IdentifierTag);
        Assert.Equal(-1732630574, OnlineItemsAndRaiderProjectsCatalog.FlickeringFlames2Part1.AssetId);
        Assert.Equal(-2122446993, OnlineItemsAndRaiderProjectsCatalog.FlickeringFlames2Part2.AssetId);
        Assert.Equal(297555991, OnlineItemsAndRaiderProjectsCatalog.HalloweenProject.AssetId);
        Assert.Equal(1753015929, OnlineItemsAndRaiderProjectsCatalog.Outpost.AssetId);
        Assert.Equal(-876711816, OnlineItemsAndRaiderProjectsCatalog.Skybucket.AssetId);
        Assert.Equal(21522723, OnlineItemsAndRaiderProjectsCatalog.TrophyDisplay.AssetId);
    }
}
