using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchTwentySevenCatalogTests
{
    [Fact]
    public void All_ContainsTenDistinctSalvageItems()
    {
        IReadOnlyList<SalvageBatchTwentySevenEntry> all = SalvageBatchTwentySevenCatalog.All;

        Assert.Equal(10, all.Count);
        Assert.Equal(10, all.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Equal(14, entry.ItemCategory);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.Rarity);
            Assert.Equal(12, entry.Purpose);
            Assert.NotEmpty(entry.Tags);
            Assert.NotEmpty(entry.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void SecurityCodeAndShotgunParts_PreserveExplicitNullsAndCanDrop()
    {
        SalvageBatchTwentySevenEntry securityCode = SalvageBatchTwentySevenCatalog.SecurityCode;
        Assert.Null(securityCode.CanDrop);
        Assert.Null(securityCode.MaxStackCount);
        Assert.Null(securityCode.Weight);
        Assert.Null(securityCode.DropTags);
        Assert.Equal(["Inventory.ItemType.Misc.KeyCode"], securityCode.InventoryItemTypeTags);

        SalvageBatchTwentySevenEntry shotgunParts = SalvageBatchTwentySevenCatalog.ShotgunParts;
        Assert.False(shotgunParts.CanDrop);
        Assert.Equal(5, shotgunParts.MaxStackCount);
        Assert.Equal(0.4, shotgunParts.Weight);
        Assert.Null(shotgunParts.DropTags);
    }

    [Fact]
    public void RemainingItems_MatchExtractedStatsAndTags()
    {
        Assert.Equal(3, SalvageBatchTwentySevenCatalog.RustedTools.MaxStackCount);
        Assert.Equal(2.0, SalvageBatchTwentySevenCatalog.RustedTools.Weight);
        Assert.Null(SalvageBatchTwentySevenCatalog.RustedTools.CanDrop);

        Assert.Equal(3.0, SalvageBatchTwentySevenCatalog.RustedWeapon.Weight);
        Assert.Equal(1.5, SalvageBatchTwentySevenCatalog.SampleCleaner.Weight);
        Assert.Contains("Online.Release.1.2", SalvageBatchTwentySevenCatalog.SampleCleaner.Tags);

        Assert.Equal(50, SalvageBatchTwentySevenCatalog.ScrapMetal.MaxStackCount);
        Assert.Equal(0.1, SalvageBatchTwentySevenCatalog.ScrapMetal.Weight);

        Assert.Equal(100, SalvageBatchTwentySevenCatalog.Seeds.MaxStackCount);
        Assert.Equal(0.05, SalvageBatchTwentySevenCatalog.Seeds.Weight);

        Assert.Equal(5, SalvageBatchTwentySevenCatalog.Sensors.MaxStackCount);
        Assert.Equal(0.3, SalvageBatchTwentySevenCatalog.Sensors.Weight);
        Assert.Contains("Item.Drop.Type.QuestItem", SalvageBatchTwentySevenCatalog.Sensors.DropTags!);

        Assert.Equal(5, SalvageBatchTwentySevenCatalog.Sextant.MaxStackCount);
        Assert.Equal(0.5, SalvageBatchTwentySevenCatalog.Sextant.Weight);
        Assert.Contains("Online.Release.1.33", SalvageBatchTwentySevenCatalog.Sextant.Tags);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchTwentySevenCatalog.Sextant.InventoryItemTypeTags);

        Assert.Equal(50, SalvageBatchTwentySevenCatalog.SheetMetal.MaxStackCount);
        Assert.Equal(0.1, SalvageBatchTwentySevenCatalog.SheetMetal.Weight);
        Assert.Contains("Online.Release.2.0", SalvageBatchTwentySevenCatalog.SheetMetal.Tags);
    }
}
