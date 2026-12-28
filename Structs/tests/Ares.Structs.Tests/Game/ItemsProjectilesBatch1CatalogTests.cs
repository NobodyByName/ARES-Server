using System.Collections.Immutable;
using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsProjectilesBatch1Catalog"/>.
/// </summary>
public sealed class ItemsProjectilesBatch1CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedTwelvePackagesAndZeroRemaining()
    {
        int totalPackages =
            ItemsProjectilesBatch1Catalog.PersistenceAssets.Length +
            ItemsProjectilesBatch1Catalog.UiMetaDataExports.Length;

        Assert.Equal(ItemsProjectilesBatch1Catalog.PackageCount, totalPackages);
        Assert.Equal(12, totalPackages);
        Assert.Equal(17, ItemsProjectilesBatch1Catalog.ExportCount);
        Assert.Equal(12, ItemsProjectilesBatch1Catalog.CompleteExportCount);
        Assert.Equal(5, ItemsProjectilesBatch1Catalog.ErrorExportCount);
        Assert.Equal(0, ItemsProjectilesBatch1Catalog.RemainingUnextractedCount);
    }

    [Fact]
    public void PersistenceAssets_PreserveUniqueAssetIdsAndTags()
    {
        ImmutableArray<ItemsProjectilesBatch1PersistenceEntry> assets = ItemsProjectilesBatch1Catalog.PersistenceAssets;
        Assert.Equal(7, assets.Length);
        Assert.Equal(7, assets.Select(a => a.AssetId).Distinct().Count());
        Assert.All(assets, a => Assert.StartsWith("Online.Item.Payload.Rifle.", a.IdentifierTagName, StringComparison.Ordinal));
        Assert.Equal(1619184001, assets.Single(a => a.Name == "DA_Persistence_EnergyAmmo").AssetId);
        Assert.Equal(1920068360, assets.Single(a => a.Name == "DA_Persistence_RifleBullets_Common").AssetId);
    }

    [Fact]
    public void UiMetaDataExports_PreserveEnergyAmmoQualityAndNullAbsentFields()
    {
        ImmutableArray<ItemsProjectilesBatch1UiMetaDataEntry> exports = ItemsProjectilesBatch1Catalog.UiMetaDataExports;
        Assert.Equal(5, exports.Length);
        Assert.All(exports, e =>
        {
            Assert.Null(e.OuterMetaDataAssetProperties);
            Assert.Null(e.PersistenceDataAssetRef);
            Assert.Null(e.ItemName.Source);
            Assert.Contains("UI.ItemClassification.Category.RiflePayload", e.DisplayTags);
        });

        ItemsProjectilesBatch1UiMetaDataEntry energy = exports.Single(e => e.Name == "DA_UIMetaData_EnergyAmmo");
        Assert.Equal(3, energy.QualityLevel);
        Assert.NotNull(energy.Description);
        Assert.Null(energy.Description.Source);

        foreach (ItemsProjectilesBatch1UiMetaDataEntry other in exports.Where(e => e.Name != "DA_UIMetaData_EnergyAmmo"))
        {
            Assert.Null(other.QualityLevel);
            Assert.Null(other.Description);
        }
    }
}
