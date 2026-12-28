using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 14 cooked assets (19 exports) from <c>next-batch-items-firearms-25.json</c> and explicit nulls.</summary>
public sealed class ItemsFirearmsBatch25CatalogTests
{
    [Fact]
    public void Catalog_contains_all_nineteen_exports_across_fourteen_packages()
    {
        Assert.Equal(19, ItemsFirearmsBatch25Catalog.Exports.Length);
        Assert.Equal(14, ItemsFirearmsBatch25Catalog.Exports.Select(static e => e.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(14, ItemsFirearmsBatch25Catalog.Exports.Count(static e => e.SchemaStatus == "complete"));
        Assert.Equal(5, ItemsFirearmsBatch25Catalog.Exports.Count(static e => e.SchemaStatus != "complete"));
        Assert.All(
            ItemsFirearmsBatch25Catalog.Exports.Where(static e => e.SchemaStatus != "complete"),
            static e =>
            {
                Assert.Null(e.IdentifierTagName);
                Assert.Null(e.AssetId);
                Assert.Null(e.QualityLevel);
                Assert.Null(e.DisplayNameKey);
            });
    }

    [Fact]
    public void Verbatim_upgrade_keys_persistence_ids_and_tuning_profiles_match_extracted_json()
    {
        ItemsFirearmsBatch25Export biggerMag = ItemsFirearmsBatch25Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_Special_Railgun_01_BiggerMag");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_BIGGERMAG", biggerMag.DisplayNameKey);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_BIGGERMAG", biggerMag.DescriptionKey);
        Assert.Null(biggerMag.DisplayNameSource);

        ItemsFirearmsBatch25Export scoped = ItemsFirearmsBatch25Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_Special_Railgun_01_Scoped");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_SCOPED", scoped.DisplayNameKey);

        ItemsFirearmsBatch25Export straightBolt = ItemsFirearmsBatch25Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_Special_Railgun_01_StraightBolt");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_STRAIGHTBOLT", straightBolt.DisplayNameKey);

        ItemsFirearmsBatch25Export persistence = ItemsFirearmsBatch25Catalog.Exports
            .Single(static e => e.ExportName == "DA_Persistence_Special_Railgun_01");
        Assert.Equal("Online.Item.Weapon.Firearm.Special.Railgun_01", persistence.IdentifierTagName);
        Assert.Equal(1191072273, persistence.AssetId);

        Assert.Equal(0.5, ItemsFirearmsBatch25Catalog.Railgun01Dispersion.MaxDispersion);
        Assert.Equal(0.2, ItemsFirearmsBatch25Catalog.Railgun01Dispersion.MinDispersion);
        Assert.Equal(1.25, ItemsFirearmsBatch25Catalog.Railgun01Dispersion.ZoomDuration);
        Assert.Equal(5, ItemsFirearmsBatch25Catalog.Railgun01Recoil.SampleCount);
        Assert.Equal(0.8, ItemsFirearmsBatch25Catalog.Railgun01Recoil.AdsGainMultiplier);
    }
}
