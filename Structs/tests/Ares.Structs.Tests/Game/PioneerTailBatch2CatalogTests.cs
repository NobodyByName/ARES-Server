using Ares.Structs.Game.Pioneer;

namespace Ares.Structs.Tests.Game;

public sealed class PioneerTailBatch2CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(20, PioneerTailBatch2Catalog.PackageCount);
        Assert.Equal(166, PioneerTailBatch2Catalog.ExportCount);
        Assert.Equal(35, PioneerTailBatch2Catalog.CompleteExportCount);
        Assert.Equal(1, PioneerTailBatch2Catalog.PrefixExportCount);
        Assert.Equal(130, PioneerTailBatch2Catalog.ErrorExportCount);
        Assert.Equal(20, PioneerTailBatch2Catalog.Packages.Count);
        Assert.Equal(166, PioneerTailBatch2Catalog.Exports.Count);
    }

    [Fact]
    public void AllTenCategoriesHaveTwoPackagesEach()
    {
        string[] expectedCategories = new[]
        {
            "Audio/Drones",
            "Characters/Bodies",
            "Core/UI",
            "InventoryAssets/Augment",
            "Items/MobilityGadgets",
            "MaterialLibrary/Effects",
            "Online/RoundsExtracted",
            "Online/RoundsPlayed",
            "Option",
            "UI/EndOfRound",
        };

        foreach (string category in expectedCategories)
        {
            int count = PioneerTailBatch2Catalog.Packages.Count(p => p.Category == category);
            Assert.Equal(2, count);
        }
    }

    [Fact]
    public void PersistenceExportsPreserveVerbatimIdentifiersAndUndecodedExportsRemainNull()
    {
        PioneerTailBatch2ExportRecord augment = PioneerTailBatch2Catalog.Exports
            .Single(e => e.AssetName == "DA_Persistence_AugmentContainer");
        Assert.Equal("Online.Item.Inventory.AugmentContainer", augment.IdentifierTagName);
        Assert.Equal(-1101416870, augment.AssetId);

        PioneerTailBatch2ExportRecord snapHook = PioneerTailBatch2Catalog.Exports
            .Single(e => e.AssetName == "DA_Persistence_SnapHook");
        Assert.Equal("Online.Item.Gadget.Motion.SnapHook", snapHook.IdentifierTagName);
        Assert.Equal(-1963108876, snapHook.AssetId);

        PioneerTailBatch2ExportRecord spray = PioneerTailBatch2Catalog.Exports
            .Single(e => e.AssetName == "DA_Persistence_SprayTagDefault");
        Assert.Equal("Online.Item.Spray.Default", spray.IdentifierTagName);
        Assert.Equal(1105015384, spray.AssetId);

        PioneerTailBatch2ExportRecord extracted = PioneerTailBatch2Catalog.Exports
            .Single(e => e.AssetName == "DA_Persistence_RoundsExtracted");
        Assert.Equal("Online.Item.Meta.RoundsExtracted", extracted.IdentifierTagName);
        Assert.Equal(573822120, extracted.AssetId);

        PioneerTailBatch2ExportRecord played = PioneerTailBatch2Catalog.Exports
            .Single(e => e.AssetName == "DA_Persistence_RoundsPlayed");
        Assert.Equal("Online.Item.Meta.RoundsPlayed", played.IdentifierTagName);
        Assert.Equal(-1869396984, played.AssetId);

        Assert.All(
            PioneerTailBatch2Catalog.Exports.Where(e => e.SchemaStatus.StartsWith("error:", StringComparison.Ordinal)),
            e =>
            {
                Assert.Null(e.IdentifierTagName);
                Assert.Null(e.AssetId);
            });
    }
}
