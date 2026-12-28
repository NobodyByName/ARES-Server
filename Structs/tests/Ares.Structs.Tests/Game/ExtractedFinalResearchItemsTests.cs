using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all five extracted research item definitions from <c>next-batch-research-2.json</c> and explicit nulls.</summary>
public sealed class ExtractedFinalResearchItemsTests
{
    [Fact]
    public void All_contains_five_distinct_research_items_with_absent_fields_explicitly_null()
    {
        Assert.Equal(5, ExtractedFinalResearchItems.All.Length);
        Assert.Equal(5, ExtractedFinalResearchItems.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalResearchItems.All.Select(item => item.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalResearchItems.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalResearchItems.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalResearchItems.All.Select(item => item.MaterialOverrides[0]).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedFinalResearchItems.All, item =>
        {
            Assert.Equal("/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/SM_AscendedFolder_01_A.SM_AscendedFolder_01_A", item.DefaultPickupMesh);
            Assert.Single(item.MaterialOverrides);
            Assert.Equal(19, item.ItemCategory);
            Assert.False(item.CanDrop);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.Weight);
            Assert.Null(item.Purpose);
            Assert.Null(item.DialogueObjectTag);
            Assert.Null(item.InventoryItemTypeTags);
            Assert.Null(item.DropTags);
            Assert.Equal(["Research.ItemType.Unlock", "Online.Release.2.0"], item.Tags);
            Assert.Equal(-7, item.BlueprintItemDataAssetImport);
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.True(item.BlueprintCdoReadComplete);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Material_overrides_match_each_extracted_ascended_folder_variant()
    {
        Assert.Equal(
            "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_SemiAuto_A_01.MI_AscendedFolder_SemiAuto_A_01",
            ExtractedFinalResearchItems.AscendedSemiAuto.MaterialOverrides[0]);
        Assert.Equal(
            "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_SlugRounds_A_01.MI_AscendedFolder_SlugRounds_A_01",
            ExtractedFinalResearchItems.AscendedSlugRounds.MaterialOverrides[0]);
        Assert.Equal(
            "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_SprintShooting_A_01.MI_AscendedFolder_SprintShooting_A_01",
            ExtractedFinalResearchItems.AscendedSprintShooting.MaterialOverrides[0]);
        Assert.Equal(
            "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_StraightBolt_A_01.MI_AscendedFolder_StraightBolt_A_01",
            ExtractedFinalResearchItems.AscendedStraightBolt.MaterialOverrides[0]);
        Assert.Equal(
            "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_XRounds_A_01.MI_AscendedFolder_XRounds_A_01",
            ExtractedFinalResearchItems.AscendedXRounds.MaterialOverrides[0]);
    }
}
