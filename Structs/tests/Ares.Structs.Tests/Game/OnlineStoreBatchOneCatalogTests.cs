using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineStoreBatchOneCatalogTests
{
    [Fact]
    public void CatalogHasExpectedPackageAndExportCounts()
    {
        ImmutableArray<OnlineStoreBatchOneExportDefinition> exports = OnlineStoreBatchOneCatalog.Exports;

        Assert.Equal(12, OnlineStoreBatchOneCatalog.PackageCount);
        Assert.Equal(16, exports.Length);
        Assert.Equal(12, exports.Select(static e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(4, exports.Count(static e => e.ClassPath == "/Script/Angelscript.StoreSectionBaseNew"));
        Assert.Equal(1, exports.Count(static e => e.ClassPath == "/Script/Angelscript.StoreDataAsset"));
        Assert.Equal(1, exports.Count(static e => e.ClassPath == "/Script/Angelscript.StoreSectionTypesDataAsset"));
        Assert.Equal(16, exports.Count(static e => e.PropertyError is null && e.PropertiesJson is not null));
    }

    [Fact]
    public void KeyStoreIdentifiersAndReferencesMatchExtraction()
    {
        ImmutableArray<OnlineStoreBatchOneExportDefinition> exports = OnlineStoreBatchOneCatalog.Exports;

        OnlineStoreBatchOneExportDefinition mainStorefront = Assert.Single(exports, static e => e.ExportName == "DA_StoreView_MainStorefront");
        Assert.Equal("Online.Store.View.MainStorefront", mainStorefront.IdentifierTagName);
        Assert.Equal(1644408129, mainStorefront.AssetId);

        OnlineStoreBatchOneExportDefinition battlePassSection = Assert.Single(exports, static e => e.ExportName == "DA_Store_View_Section_BattlePass");
        Assert.Equal("Online.Store.View.Section.Battlepass", battlePassSection.IdentifierTagName);
        Assert.Equal(-45726755, battlePassSection.AssetId);

        OnlineStoreBatchOneExportDefinition configurableGrid = Assert.Single(exports, static e => e.ExportName == "StoreSectionBaseNew_1");
        Assert.Equal("Configurable grid type", configurableGrid.DevName);
        Assert.Equal("/Game/Pioneer/Online/Store/Views/Sections/DA_Store_View_Section_ConfigurableGrid.DA_Store_View_Section_ConfigurableGrid", configurableGrid.PersistenceDataAssetRef);

        OnlineStoreBatchOneExportDefinition storeRoot = Assert.Single(exports, static e => e.ExportName == "DA_Store");
        Assert.Null(storeRoot.IdentifierTagName);
        Assert.Null(storeRoot.AssetId);
    }
}
