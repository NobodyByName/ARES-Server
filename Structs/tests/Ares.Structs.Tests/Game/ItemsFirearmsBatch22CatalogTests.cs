using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (37 exports) from <c>next-batch-items-firearms-22.json</c> and explicit nulls.</summary>
public sealed class ItemsFirearmsBatch22CatalogTests
{
    [Fact]
    public void Catalog_contains_all_thirty_seven_exports_across_twenty_five_packages()
    {
        Assert.Equal(37, ItemsFirearmsBatch22Catalog.Exports.Length);
        Assert.Equal(25, ItemsFirearmsBatch22Catalog.Exports.Select(static e => e.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(29, ItemsFirearmsBatch22Catalog.Exports.Count(static e => e.SchemaStatus == "complete"));
        Assert.Equal(8, ItemsFirearmsBatch22Catalog.Exports.Count(static e => e.SchemaStatus != "complete"));
        Assert.All(
            ItemsFirearmsBatch22Catalog.Exports.Where(static e => e.SchemaStatus != "complete"),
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
        ItemsFirearmsBatch22Export antiWeak = ItemsFirearmsBatch22Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_SniperRifle_BoltAction_Medium_01_AntiWeakPoint");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_ANTIWEAKPOINT", antiWeak.DisplayNameKey);
        Assert.Null(antiWeak.DisplayNameSource);

        ItemsFirearmsBatch22Export ascended = ItemsFirearmsBatch22Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_SniperRifle_BoltAction_Medium_01_Ascended");
        Assert.Equal(true, ascended.IsAscensionNode);
        Assert.Equal("ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", ascended.DisplayNameKey);

        ItemsFirearmsBatch22Export straightBolt = ItemsFirearmsBatch22Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_SniperRifle_BoltAction_Medium_01_StraightBolt");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_STRAIGHTBOLT", straightBolt.DisplayNameKey);

        ItemsFirearmsBatch22Export tracker = ItemsFirearmsBatch22Catalog.Exports
            .Single(static e => e.ExportName == "DA_Upgrade_SniperRifle_BoltAction_Medium_01_TrackerRounds");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_TRACKERROUNDS", tracker.DisplayNameKey);

        Assert.Equal(30, ItemsFirearmsBatch22Catalog.BoltActionMedium01Dispersion.MaxDispersion);
        Assert.Equal(0.8, ItemsFirearmsBatch22Catalog.BoltActionMedium01Dispersion.RecoverySpeed);
        Assert.Equal(5, ItemsFirearmsBatch22Catalog.BoltActionMedium01Recoil.SampleCount);
        Assert.Equal(0.45, ItemsFirearmsBatch22Catalog.BoltActionMedium01Recoil.AdsGainMultiplier);
    }
}
