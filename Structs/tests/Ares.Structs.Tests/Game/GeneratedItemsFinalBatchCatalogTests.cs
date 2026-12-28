using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class GeneratedItemsFinalBatchCatalogTests
{
    [Fact]
    public void All_contains_five_unique_extracted_generated_items()
    {
        Assert.Equal(5, GeneratedItemsFinalBatchCatalog.All.Length);
        Assert.Equal(5, GeneratedItemsFinalBatchCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, GeneratedItemsFinalBatchCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(GeneratedItemsFinalBatchCatalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/_GENERATED_/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.Contains("Online.Release.Base", e.Tags);
        });
    }

    [Fact]
    public void Optional_and_null_fields_match_extracted_values()
    {
        Assert.Null(GeneratedItemsFinalBatchCatalog.CommonBinoculars.CanDrop);
        Assert.Null(GeneratedItemsFinalBatchCatalog.StunGrenade.CanDrop);
        Assert.Null(GeneratedItemsFinalBatchCatalog.KeyItemRaiderHatchKey.CanDrop);
        Assert.False(GeneratedItemsFinalBatchCatalog.BasicMeleeWeapon.CanDrop);
        Assert.False(GeneratedItemsFinalBatchCatalog.GrindCurrency.CanDrop);

        Assert.Equal(5, GeneratedItemsFinalBatchCatalog.StunGrenade.MaxStackCount);
        Assert.Equal(2000000000, GeneratedItemsFinalBatchCatalog.GrindCurrency.MaxStackCount);
        Assert.Null(GeneratedItemsFinalBatchCatalog.CommonBinoculars.MaxStackCount);
        Assert.Null(GeneratedItemsFinalBatchCatalog.KeyItemRaiderHatchKey.MaxStackCount);
        Assert.Null(GeneratedItemsFinalBatchCatalog.BasicMeleeWeapon.MaxStackCount);

        Assert.Null(GeneratedItemsFinalBatchCatalog.BasicMeleeWeapon.Purpose);
        Assert.Null(GeneratedItemsFinalBatchCatalog.BasicMeleeWeapon.Weight);
        Assert.Null(GeneratedItemsFinalBatchCatalog.BasicMeleeWeapon.UnequipTimeSeconds);
        Assert.Null(GeneratedItemsFinalBatchCatalog.BasicMeleeWeapon.DropTags);

        Assert.Null(GeneratedItemsFinalBatchCatalog.GrindCurrency.Purpose);
        Assert.Null(GeneratedItemsFinalBatchCatalog.GrindCurrency.Weight);
        Assert.Null(GeneratedItemsFinalBatchCatalog.GrindCurrency.DefaultPickupMesh);
        Assert.Null(GeneratedItemsFinalBatchCatalog.GrindCurrency.DropTags);
        Assert.Null(GeneratedItemsFinalBatchCatalog.GrindCurrency.InventoryItemTypeTags);
        Assert.Contains("Item.Flag.Persistent", GeneratedItemsFinalBatchCatalog.GrindCurrency.Tags);
        Assert.Contains("Item.Flag.Unique", GeneratedItemsFinalBatchCatalog.GrindCurrency.Tags);
    }
}
