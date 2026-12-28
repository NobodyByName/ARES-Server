using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchSeventeenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, UiMetaDataBatchSeventeenCatalog.PackageCount);
        Assert.Equal(33, UiMetaDataBatchSeventeenCatalog.Exports.Length);

        int distinctPackages = UiMetaDataBatchSeventeenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, UiMetaDataBatchSeventeenCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(8, UiMetaDataBatchSeventeenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(9, UiMetaDataBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(8, UiMetaDataBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.StoreOfferDataAsset"));
        Assert.Equal(8, UiMetaDataBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIPurchasableOfferMetaDataItem"));
        Assert.Equal(8, UiMetaDataBatchSeventeenCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeyUiMetaDataRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        UiMetaDataBatchSeventeenExportDefinition astronaut = Assert.Single(UiMetaDataBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_Persistence_PurchasableOffer_Skin_AbandonedAstronaut");
        Assert.Equal("Online.PurchasableOffer.Skin.AbandonedAstronaut", astronaut.IdentifierTagName);
        Assert.Equal(1863833264, astronaut.AssetId);

        UiMetaDataBatchSeventeenExportDefinition storeOffer = Assert.Single(UiMetaDataBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_PurchasableOffer_Skin_AbandonedAstronaut");
        Assert.Equal(2, storeOffer.DevelopmentAvailability);

        UiMetaDataBatchSeventeenExportDefinition outerUi = Assert.Single(UiMetaDataBatchSeventeenCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_PurchasableOffer_Skin_AbandonedAstronaut");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
