using System.Collections.Immutable;
using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsArmorBatch1Catalog"/>.
/// </summary>
public sealed class ItemsArmorBatch1CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedTwelvePackagesAndZeroRemaining()
    {
        int totalPackages =
            ItemsArmorBatch1Catalog.PersistenceAssets.Length +
            ItemsArmorBatch1Catalog.Redirectors.Length +
            ItemsArmorBatch1Catalog.UiMetaDataExports.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count();

        Assert.Equal(ItemsArmorBatch1Catalog.PackageCount, totalPackages);
        Assert.Equal(12, totalPackages);
        Assert.Equal(18, ItemsArmorBatch1Catalog.ExportCount);
        Assert.Equal(15, ItemsArmorBatch1Catalog.CompleteExportCount);
        Assert.Equal(3, ItemsArmorBatch1Catalog.ErrorExportCount);
        Assert.Equal(0, ItemsArmorBatch1Catalog.RemainingUnextractedCount);
    }

    [Fact]
    public void PersistenceAndRedirectors_PreserveUniqueIdsAndNullRefs()
    {
        Assert.Equal(6, ItemsArmorBatch1Catalog.PersistenceAssets.Length);
        Assert.Equal(6, ItemsArmorBatch1Catalog.PersistenceAssets.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(-401373212, ItemsArmorBatch1Catalog.PersistenceAssets.Single(p => p.Name == "DA_Persistence_Armor_DataPayload").AssetId);
        Assert.Equal(203993527, ItemsArmorBatch1Catalog.PersistenceAssets.Single(p => p.Name == "DA_Persistence_Armor_HeavyBody_T0").AssetId);

        Assert.Equal(3, ItemsArmorBatch1Catalog.Redirectors.Length);
        Assert.All(ItemsArmorBatch1Catalog.Redirectors, r =>
        {
            Assert.Null(r.PersistenceDataAssetRef);
            Assert.Null(r.ActualItemRef);
        });
    }

    [Fact]
    public void UiMetaDataExports_PreserveMitigationAndMovementSpeedModifiers()
    {
        ImmutableArray<ItemsArmorBatch1UiMetaDataEntry> exports = ItemsArmorBatch1Catalog.UiMetaDataExports;
        Assert.Equal(6, exports.Length);
        Assert.All(exports, e =>
        {
            Assert.Null(e.OuterMetaDataAssetProperties);
            Assert.Null(e.PersistenceDataAssetRef);
            Assert.Null(e.ItemName.Source);
            Assert.Null(e.Description.Source);
        });

        ItemsArmorBatch1UiMetaDataEntry light = exports.Single(e => e.Name == "DA_UIMetaData_Armor_LightBody" && e.QualityLevel == 2);
        Assert.Single(light.ItemEffects);
        Assert.Equal(40f, light.ItemEffects[0].ModifierValue);

        ItemsArmorBatch1UiMetaDataEntry medium = exports.Single(e => e.Name == "DA_UIMetaData_Armor_MediumBody" && e.QualityLevel == 3);
        Assert.Equal(2, medium.ItemEffects.Length);
        Assert.Equal(42.5f, medium.ItemEffects[0].ModifierValue);
        Assert.Equal(5f, medium.ItemEffects[1].ModifierValue);
        Assert.Null(medium.ItemEffects[1].StaticTitle);

        ItemsArmorBatch1UiMetaDataEntry heavy = exports.Single(e => e.Name == "DA_UIMetaData_Armor_HeavyBody" && e.QualityLevel == 4);
        Assert.Equal(2, heavy.ItemEffects.Length);
        Assert.Equal(52.5f, heavy.ItemEffects[0].ModifierValue);
        Assert.Equal(10f, heavy.ItemEffects[1].ModifierValue);
        Assert.Null(heavy.ItemEffects[1].StaticTitle);
    }
}
