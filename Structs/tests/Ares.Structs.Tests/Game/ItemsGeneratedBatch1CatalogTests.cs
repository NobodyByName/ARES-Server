using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsGeneratedBatch1CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsGeneratedBatch1Catalog.PackageCount);
        Assert.Equal(47, ItemsGeneratedBatch1Catalog.ExportCount);
        Assert.Equal(27, ItemsGeneratedBatch1Catalog.CompleteExportCount);
        Assert.Equal(20, ItemsGeneratedBatch1Catalog.UndecodedExportCount);

        Assert.Equal(4, ItemsGeneratedBatch1Catalog.PersistenceEntries.Count);
        Assert.Equal(11, ItemsGeneratedBatch1Catalog.UiMetadataEntries.Count);
        Assert.Equal(9, ItemsGeneratedBatch1Catalog.StatsMetadataEntries.Count);
        Assert.Equal(8, ItemsGeneratedBatch1Catalog.MeleeWeaponMetrics.AttackMetrics.Count);
        Assert.Equal(20, ItemsGeneratedBatch1Catalog.UndecodedExports.Count);

        int completeCount = ItemsGeneratedBatch1Catalog.PersistenceEntries.Count
            + ItemsGeneratedBatch1Catalog.UiMetadataEntries.Count
            + ItemsGeneratedBatch1Catalog.StatsMetadataEntries.Count
            + 1 // DA_BasicMeleeWeapon_Metrics_New
            + 1 // UIStatsGroup_0
            + 1; // UIIntegerStat_0
        Assert.Equal(ItemsGeneratedBatch1Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsGeneratedBatch1Catalog.ExportCount,
            completeCount + ItemsGeneratedBatch1Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimCasingAndAssetIds()
    {
        Assert.All(ItemsGeneratedBatch1Catalog.PersistenceEntries, entry =>
            Assert.StartsWith("/Game/Pioneer/Items/_Generated_/", entry.PackagePath, StringComparison.Ordinal));

        ItemsGeneratedBatch1PersistenceEntry impactBomb = ItemsGeneratedBatch1Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_AIImpactBomb");
        Assert.Equal("Online.Item.Gadget.Throwable.AIImpactBomb", impactBomb.IdentifierTagName);
        Assert.Equal(-1963367196, impactBomb.AssetId);

        ItemsGeneratedBatch1PersistenceEntry binoculars = ItemsGeneratedBatch1Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_CommonBinoculars");
        Assert.Equal("Online.Item.Gadget.Consumable.CommonBinoculars", binoculars.IdentifierTagName);
        Assert.Equal(762762439, binoculars.AssetId);
    }

    [Fact]
    public void UiMetadataEntriesPreserveNullsAndEffects()
    {
        Assert.All(ItemsGeneratedBatch1Catalog.UiMetadataEntries, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/_GENERATED_/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Null(entry.PersistenceDataAsset);
            if (entry.ItemName is not null)
            {
                Assert.Null(entry.ItemName.Source);
            }
        });

        ItemsGeneratedBatch1UiMetadataEntry currency = ItemsGeneratedBatch1Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_GrindCurrency");
        Assert.Null(currency.QualityLevel);
        Assert.NotNull(currency.TinyIconPath);
        Assert.Null(currency.ItemEffectData);

        ItemsGeneratedBatch1UiMetadataEntry melee = ItemsGeneratedBatch1Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_BasicMeleeWeapon");
        Assert.Null(melee.Description);
        Assert.Equal(1, melee.QualityLevel);

        ItemsGeneratedBatch1UiMetadataEntry sticky = ItemsGeneratedBatch1Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_BasicStickyGrenade");
        Assert.NotNull(sticky.ItemEffectData);
        Assert.Equal(2, sticky.ItemEffectData.Count);
        Assert.Equal(70, sticky.ItemEffectData[0].ModifierValue);
        Assert.Equal(7.5, sticky.ItemEffectData[1].ModifierValue);
    }

    [Fact]
    public void StatsMetadataEntriesDecodeArmorPackAndLeaveOthersNull()
    {
        Assert.All(ItemsGeneratedBatch1Catalog.StatsMetadataEntries, entry =>
            Assert.Null(entry.PersistenceDataAsset));

        ItemsGeneratedBatch1StatsMetadataEntry armorPack = ItemsGeneratedBatch1Catalog.StatsMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Armorpack_Stats");
        Assert.NotNull(armorPack.StatGroups);
        Assert.Single(armorPack.StatGroups);
        Assert.Equal("UIStatsGroup_0", armorPack.StatGroups[0].ExportName);
        Assert.Single(armorPack.StatGroups[0].Stats);
        Assert.Equal(3, armorPack.StatGroups[0].Stats[0].StatValue);
        Assert.Equal("ID_STATS_CHARGES", armorPack.StatGroups[0].Stats[0].StatName?.Key);
        Assert.Null(armorPack.StatGroups[0].Stats[0].StatName?.Source);

        Assert.Equal(8, ItemsGeneratedBatch1Catalog.StatsMetadataEntries.Count(e => e.StatGroups is null));
    }

    [Fact]
    public void MeleeWeaponMetricsPreserveDecodedScalarsAndCounts()
    {
        ItemsGeneratedBatch1MeleeWeaponMetricsEntry metrics = ItemsGeneratedBatch1Catalog.MeleeWeaponMetrics;
        Assert.Equal("DA_BasicMeleeWeapon_Metrics_New", metrics.AssetName);
        Assert.Equal(25, metrics.AngleThresholdForUpAttack);
        Assert.Equal(20, metrics.HeightThresholdForUpAttack);
        Assert.Equal(8, metrics.AttackMetrics.Count);
        Assert.All(metrics.AttackMetrics, attack => Assert.Null(attack.AnimSequence));
        Assert.Equal(546, metrics.AttackMetrics.Sum(a => a.MeleeSwingTransformCount));
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsGeneratedBatch1Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
