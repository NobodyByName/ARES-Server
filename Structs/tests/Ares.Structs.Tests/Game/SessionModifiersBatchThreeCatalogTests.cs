using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 41 exports from <c>next-batch-session-modifiers-3.json</c> and explicit nulls.</summary>
public sealed class SessionModifiersBatchThreeCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_forty_one_complete_exports()
    {
        Assert.Equal(41, SessionModifiersBatchThreeCatalog.Exports.Length);
        Assert.Equal(25, SessionModifiersBatchThreeCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());

        foreach (SessionModifierBatchThreeExportDefinition entry in SessionModifiersBatchThreeCatalog.Exports)
        {
            Assert.True(entry.SerialSize > 0);
            Assert.True(entry.DataAssetReadComplete);
            Assert.Null(entry.DescriptionSource);
            Assert.Null(entry.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Session_modifier_exports_preserve_string_table_keys_and_import_indices()
    {
        SessionModifierBatchThreeExportDefinition[] modifiers =
            [.. SessionModifiersBatchThreeCatalog.Exports.Where(e => e.ExportName.StartsWith("DA_SessionMod_", StringComparison.Ordinal))];
        Assert.Equal(16, modifiers.Length);

        Assert.All(modifiers, entry =>
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", entry.DescriptionNamespace);
            Assert.NotNull(entry.DescriptionKey);
            Assert.Null(entry.DescriptionSource);
            Assert.Equal(1, entry.ModifierTypeImport);
            Assert.Equal(-8, entry.PersistenceDataAssetImport);
            Assert.Null(entry.Identifier);
            Assert.Null(entry.AssetId);
        });

        Assert.Contains(modifiers, entry => entry is { ExportName: "DA_SessionMod_XP_Boost100", DescriptionKey: "ID_SESSIONMODIFIERS_XP_BOOST_100_PERCENT" });
        Assert.Contains(modifiers, entry => entry is { ExportName: "DA_SessionMod_Loot_Boost200", DescriptionKey: "ID_SESSIONMODIFIERS_LOOT_BOOST_200_PERCENT" });
    }

    [Fact]
    public void Persistence_exports_preserve_nine_distinct_identifiers_and_asset_ids()
    {
        SessionModifierBatchThreeExportDefinition[] persistence =
            [.. SessionModifiersBatchThreeCatalog.Exports.Where(e => e.ExportName.StartsWith("DA_Persistence_SessionMod_", StringComparison.Ordinal))];
        Assert.Equal(9, persistence.Length);
        Assert.Equal(9, persistence.Select(e => e.Identifier).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(9, persistence.Select(e => e.AssetId).Distinct().Count());

        Assert.All(persistence, entry =>
        {
            Assert.NotNull(entry.Identifier);
            Assert.NotNull(entry.AssetId);
            Assert.Null(entry.DescriptionNamespace);
            Assert.Null(entry.DescriptionKey);
            Assert.Null(entry.ModifierTypeImport);
            Assert.Null(entry.PersistenceDataAssetImport);
        });

        SessionModifierBatchThreeExportDefinition rare = persistence.Single(e => e.ExportName == "DA_Persistence_SessionMod_Loot_RarityRare");
        Assert.Equal("Online.SessionMod.Loot.RarityRare", rare.Identifier);
        Assert.Equal(-1137655172, rare.AssetId);
    }
}
