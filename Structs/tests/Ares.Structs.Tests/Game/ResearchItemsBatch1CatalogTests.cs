using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ResearchItemsBatch1CatalogTests
{
    [Fact]
    public void All_contains_ten_unique_extracted_research_unlock_items()
    {
        Assert.Equal(10, ResearchItemsBatch1Catalog.All.Length);
        Assert.Equal(10, ResearchItemsBatch1Catalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ResearchItemsBatch1Catalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ResearchItemsBatch1Catalog.All.Select(e => e.MaterialOverridePath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(ResearchItemsBatch1Catalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Research/Ascended_", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Equal("/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/SM_AscendedFolder_01_A.SM_AscendedFolder_01_A", e.DefaultPickupMesh);
            Assert.Equal(19, e.ItemCategory);
            Assert.False(e.CanDrop);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.Null(e.Weight);
            Assert.Null(e.MaxStackCount);
            Assert.Null(e.Purpose);
            Assert.Null(e.EquipTimeSeconds);
            Assert.Null(e.UnequipTimeSeconds);
            Assert.Null(e.PersistenceDataAssetPath);
            Assert.Equal(["Research.ItemType.Unlock", "Online.Release.2.0"], e.Tags);
        });
    }

    [Fact]
    public void Exact_cooked_material_override_names_are_preserved()
    {
        Assert.EndsWith("MI_AscendedFolder_ChargeBurst_A_01", ResearchItemsBatch1Catalog.AscendedChargedBurst.MaterialOverridePath, StringComparison.Ordinal);
        Assert.EndsWith("MI_AscendedFolder_IcendiaryRounds_A_01", ResearchItemsBatch1Catalog.AscendedIncendiaryRounds.MaterialOverridePath, StringComparison.Ordinal);
    }
}
