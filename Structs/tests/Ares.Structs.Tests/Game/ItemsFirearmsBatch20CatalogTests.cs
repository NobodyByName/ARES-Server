using System.Collections.Immutable;
using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsFirearmsBatch20Catalog"/>.
/// </summary>
public sealed class ItemsFirearmsBatch20CatalogTests
{
    [Fact]
    public void AllPackages_MatchesTwentyFivePackagesAndThirtySixExports()
    {
        ImmutableArray<ItemsFirearmsBatch20AssetRecord> packages = ItemsFirearmsBatch20Catalog.AllPackages;

        Assert.Equal(25, packages.Length);
        Assert.Equal(36, packages.Sum(p => p.ExportCount));
        Assert.Equal(31, packages.Sum(p => p.CompleteExportCount));
        Assert.Equal(5, packages.Count(p => p.UndecodedErrorSummary is not null));
    }

    [Fact]
    public void PersistenceRedirectorAndSkinSlotEntries_PreserveVerbatimValues()
    {
        Assert.Equal(8, ItemsFirearmsBatch20Catalog.PersistenceEntries.Length);
        Assert.Equal(885364202, ItemsFirearmsBatch20Catalog.PersistenceEntries.Single(e => e.Name == "DA_Persistence_SMG_Medium_01").AssetId);
        Assert.Equal(-17510831, ItemsFirearmsBatch20Catalog.PersistenceEntries.Single(e => e.Name == "DA_Persistence_Shotgun_PumpAction_01").AssetId);
        Assert.Equal("Online.Item.Weapon.Rifle.Shotgun_02", ItemsFirearmsBatch20Catalog.PersistenceEntries.Single(e => e.Name == "DA_Persistence_Shotgun_PumpAction_01").IdentifierTagName);

        ImmutableArray<ItemsFirearmsBatch20RedirectorEntry> redirectors = ItemsFirearmsBatch20Catalog.RedirectorEntries;
        Assert.Equal(4, redirectors.Length);
        Assert.Null(redirectors.Single(e => e.Name == "DA_Redirector_SMG_Medium_01_T0").QualityLevel);
        Assert.Equal(1, redirectors.Single(e => e.Name == "DA_Redirector_SMG_Medium_01_T1").QualityLevel);
        Assert.Equal(2, redirectors.Single(e => e.Name == "DA_Redirector_SMG_Medium_01_T2").QualityLevel);
        Assert.Equal(3, redirectors.Single(e => e.Name == "DA_Redirector_SMG_Medium_01_T3").QualityLevel);
        Assert.All(redirectors, r =>
        {
            Assert.Null(r.PersistenceDataAsset);
            Assert.Null(r.ActualItem);
        });

        Assert.Equal(2, ItemsFirearmsBatch20Catalog.SkinSlotEntries.Length);
        Assert.All(ItemsFirearmsBatch20Catalog.SkinSlotEntries, s =>
        {
            Assert.Null(s.PersistenceDataAsset);
            Assert.Equal(2, s.DevelopmentAvailability);
            Assert.Equal(3, s.Tags.Length);
        });
    }

    [Fact]
    public void UiMetaDataAndVisualUpgrade_PreserveVerbatimValuesAndNulls()
    {
        ImmutableArray<ItemsFirearmsBatch20UiMetaDataItem> ui = ItemsFirearmsBatch20Catalog.UiMetaDataItems;
        Assert.Equal(10, ui.Length);
        Assert.All(ui, u =>
        {
            Assert.Null(u.OuterMetaDataAssetProperties);
            Assert.Null(u.PersistenceDataAsset);
            Assert.Null(u.ItemName.Source);
            Assert.Null(u.Description.Source);
        });
        Assert.Null(ui.Single(u => u.ExportName == "UIGameplayItemMetaDataItem_250").QualityLevel);
        Assert.Equal(2, ui.Single(u => u.ExportName == "UIGameplayItemMetaDataItem_251").QualityLevel);
        Assert.Equal(3, ui.Single(u => u.ExportName == "UIGameplayItemMetaDataItem_0").QualityLevel);

        ItemsFirearmsBatch20VisualUpgradeEntry slug = ItemsFirearmsBatch20Catalog.SlugRoundsVisualUpgrade;
        Assert.True(slug.IsAudio);
        Assert.Null(slug.SoundUpdateLayers);
        Assert.Equal(3, slug.ParametersToWrite.Length);
        Assert.Equal("[MuzzlePitch, 0,85]", slug.ParametersToWrite[0]);
        Assert.Equal("[MuzzleAmp, 0,8]", slug.ParametersToWrite[1]);
        Assert.Equal("[MuzzleOffset, 35]", slug.ParametersToWrite[2]);
    }
}
