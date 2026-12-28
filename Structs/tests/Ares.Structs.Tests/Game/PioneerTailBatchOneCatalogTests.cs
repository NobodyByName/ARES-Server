using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class PioneerTailBatchOneCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(19, PioneerTailBatchOneCatalog.PackageCount);
        Assert.Equal(19, PioneerTailBatchOneCatalog.Exports.Length);

        int distinctPackages = PioneerTailBatchOneCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(19, distinctPackages);

        int decodedCount = PioneerTailBatchOneCatalog.Exports.Count(static e => e.PropertyError is null);
        int errorCount = PioneerTailBatchOneCatalog.Exports.Count(static e => e.PropertyError is not null);
        Assert.Equal(13, decodedCount);
        Assert.Equal(6, errorCount);
    }

    [Fact]
    public void PersistenceDataRecordsMatchExtractedValues()
    {
        PioneerTailBatchOneExportDefinition frostbite = Assert.Single(
            PioneerTailBatchOneCatalog.Exports,
            static e => e.ExportName == "DA_EnvironmentalDamageSource_ColdSnap_Frostbite");
        Assert.Equal("Online.PersistenceData.Environmental.ColdSnap.Frostbite", frostbite.IdentifierTagName);
        Assert.Equal(-873923974, frostbite.AssetId);
        Assert.Null(frostbite.PropertyError);

        PioneerTailBatchOneExportDefinition lightning = Assert.Single(
            PioneerTailBatchOneCatalog.Exports,
            static e => e.ExportName == "DA_EnvironmentalDamageSource_ElectromagneticStorm_Lightning");
        Assert.Equal("Online.PersistenceData.Environmental.ElectromagneticStorm.Lightning", lightning.IdentifierTagName);
        Assert.Equal(-362988702, lightning.AssetId);
        Assert.Null(lightning.PropertyError);

        PioneerTailBatchOneExportDefinition voiceConversion = Assert.Single(
            PioneerTailBatchOneCatalog.Exports,
            static e => e.ExportName == "DA_VoiceConversion");
        Assert.NotNull(voiceConversion.PropertyError);
        Assert.Null(voiceConversion.PropertiesJson);
        Assert.Null(voiceConversion.IdentifierTagName);
        Assert.Null(voiceConversion.AssetId);
    }
}
