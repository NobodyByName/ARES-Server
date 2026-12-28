using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 50 exports from <c>next-batch-session-modifiers-7.json</c> and explicit nulls.</summary>
public sealed class SessionModifiersBatchSevenCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_fifty_complete_exports()
    {
        Assert.Equal(50, SessionModifiersBatchSevenCatalog.Exports.Length);
        Assert.Equal(25, SessionModifiersBatchSevenCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());

        foreach (SessionModifierBatchSevenExportDefinition entry in SessionModifiersBatchSevenCatalog.Exports)
        {
            Assert.True(entry.SerialSize > 0);
            Assert.True(entry.DataAssetReadComplete);
            Assert.Null(entry.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Non_weather_modifiers_preserve_descriptions_magnitudes_and_multipliers()
    {
        SessionModifierBatchSevenExportDefinition boxMod = SessionModifiersBatchSevenCatalog.Exports.Single(e => e.ExportName == "DA_SessionMod_LootDropAmount_Box");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", boxMod.DescriptionNamespace);
        Assert.Equal("ID_SESSIONMODIFIERS_LOOT_INCREASE_1000_PERCENT", boxMod.DescriptionKey);
        Assert.Equal(string.Empty, boxMod.DescriptionSource);
        Assert.Equal(3, boxMod.TargetType);
        Assert.Equal(1, boxMod.ModifierTypeImport);
        Assert.Equal(-9, boxMod.PersistenceDataAssetImport);

        SessionModifierBatchSevenExportDefinition boxSub = SessionModifiersBatchSevenCatalog.Exports.Single(e => e is { PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootDropAmount_box", ExportIndex: 0 });
        Assert.Equal(-4, boxSub.GameplayEffectTypeImport);
        Assert.Equal(10, boxSub.Magnitude);
        Assert.Null(boxSub.Multiplier);

        SessionModifierBatchSevenExportDefinition lootValSub = SessionModifiersBatchSevenCatalog.Exports.Single(e => e is { PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootValue_050", ExportIndex: 0 });
        Assert.Equal(0.5, lootValSub.Multiplier);
        Assert.Null(lootValSub.Magnitude);

        SessionModifierBatchSevenExportDefinition vsMode = SessionModifiersBatchSevenCatalog.Exports.Single(e => e.ExportName == "DA_SessionMod_VSMode_PvE");
        Assert.Equal("Sets the round's VS mode to PvE", vsMode.DescriptionSource);
        Assert.Equal(string.Empty, vsMode.DescriptionNamespace);
        Assert.Equal(string.Empty, vsMode.DescriptionKey);
    }

    [Fact]
    public void Twenty_two_weather_modifiers_share_target_type_import_indices_and_null_descriptions()
    {
        SessionModifierBatchSevenExportDefinition[] weatherRoots =
            [.. SessionModifiersBatchSevenCatalog.Exports.Where(e => e.ExportName.StartsWith("DA_SessionMod_Weather_", StringComparison.Ordinal))];
        Assert.Equal(22, weatherRoots.Length);

        foreach (SessionModifierBatchSevenExportDefinition entry in weatherRoots)
        {
            Assert.Equal(17, entry.SerialSize);
            Assert.Equal(3, entry.TargetType);
            Assert.Equal(1, entry.ModifierTypeImport);
            Assert.Equal(-10, entry.PersistenceDataAssetImport);
            Assert.Null(entry.DescriptionNamespace);
            Assert.Null(entry.DescriptionKey);
            Assert.Null(entry.DescriptionSource);
        }

        SessionModifierBatchSevenExportDefinition[] weatherSubs =
            [.. SessionModifiersBatchSevenCatalog.Exports.Where(e => e.PackagePath.Contains("DA_SessionMod_Weather_", StringComparison.Ordinal) && e.ExportIndex == 0)];
        Assert.Equal(22, weatherSubs.Length);
        Assert.All(weatherSubs, entry => Assert.Equal(-4, entry.GameplayEffectTypeImport));
    }
}
