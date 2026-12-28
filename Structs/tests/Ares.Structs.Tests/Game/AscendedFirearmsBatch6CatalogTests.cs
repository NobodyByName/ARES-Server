using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class AscendedFirearmsBatch6CatalogTests
{
    [Fact]
    public void All_ContainsTenDistinctUpgradedFirearms()
    {
        IReadOnlyList<AscendedFirearmBatch6Entry> all = AscendedFirearmsBatch6Catalog.All;

        Assert.Equal(10, all.Count);
        Assert.Equal(10, all.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Firearms/", entry.AssetPath, StringComparison.Ordinal);
            Assert.NotNull(entry.ItemActorClass);
            Assert.Equal(1, entry.ItemCategory);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.Rarity);
            Assert.Equal(8, entry.Purpose);
            Assert.Null(entry.MaxStackCount);
            Assert.Null(entry.DropTags);
            Assert.Contains("Item.Flag.Upgraded", entry.Tags);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], entry.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void ShotgunAndSniperVariants_PreserveNullCanDropAndWeights()
    {
        AscendedFirearmBatch6Entry[] shotguns =
        [
            AscendedFirearmsBatch6Catalog.ShotgunPumpAction01MoreReload,
            AscendedFirearmsBatch6Catalog.ShotgunPumpAction01MoreReloadSlugRounds,
            AscendedFirearmsBatch6Catalog.ShotgunPumpAction01SlugRounds,
        ];
        Assert.All(shotguns, entry =>
        {
            Assert.Equal(8.0, entry.Weight);
            Assert.Null(entry.CanDrop);
            Assert.Contains("ItemSkin.SkinnableItem.ShotgunPumpAction01", entry.Tags);
        });

        AscendedFirearmBatch6Entry[] snipers =
        [
            AscendedFirearmsBatch6Catalog.SniperRifleBoltActionMedium01Ascended,
            AscendedFirearmsBatch6Catalog.SniperRifleBoltActionMedium01AntiWeakPoint,
            AscendedFirearmsBatch6Catalog.SniperRifleBoltActionMedium01StraightBolt,
            AscendedFirearmsBatch6Catalog.SniperRifleBoltActionMedium01StraightBoltAntiWeakPoint,
        ];
        Assert.All(snipers, entry =>
        {
            Assert.Equal(7.0, entry.Weight);
            Assert.Null(entry.CanDrop);
            Assert.Contains("ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01", entry.Tags);
        });
    }

    [Fact]
    public void BeamRifleVariants_HaveWeight14AndCannotDrop()
    {
        AscendedFirearmBatch6Entry[] beams =
        [
            AscendedFirearmsBatch6Catalog.SpecialBeamRifle01Ascended,
            AscendedFirearmsBatch6Catalog.SpecialBeamRifle01AntiWeakPoint,
            AscendedFirearmsBatch6Catalog.SpecialBeamRifle01AntiWeakPointBiggerMag,
        ];
        Assert.All(beams, entry =>
        {
            Assert.Equal(14.0, entry.Weight);
            Assert.False(entry.CanDrop);
            Assert.Equal(["Item.Flag.Upgraded", "Online.Release.2.0"], entry.Tags);
        });
    }
}
