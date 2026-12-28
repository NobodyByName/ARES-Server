using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchOneCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(9, ItemsCharactersBatchOneCatalog.PersistenceItems.Length);
        Assert.Equal(2, ItemsCharactersBatchOneCatalog.ArchetypeItems.Length);
        Assert.Equal(7, ItemsCharactersBatchOneCatalog.BackpackAttachmentItems.Length);
        Assert.Equal(7, ItemsCharactersBatchOneCatalog.UiMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(ItemsCharactersBatchOneCatalog.UiMetaDataItems, static item =>
        {
            Assert.Equal(ItemsCharactersBatchOneCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            if (item.ItemName is not null)
            {
                Assert.Null(item.ItemName.Source);
            }
        });

        Assert.All(ItemsCharactersBatchOneCatalog.ArchetypeItems, static item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });

        Assert.All(ItemsCharactersBatchOneCatalog.BackpackAttachmentItems, static item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndValuesArePreserved()
    {
        ItemsCharactersBatch1PersistenceItem char01 = Assert.Single(ItemsCharactersBatchOneCatalog.PersistenceItems, static x => x.AssetName == "DA_OI_Character_01_Persistence");
        Assert.Equal("Online.Character", char01.IdentifierTag);
        Assert.Equal(-1406551826, char01.AssetId);

        ItemsCharactersBatch1PersistenceItem scrappy = Assert.Single(ItemsCharactersBatchOneCatalog.PersistenceItems, static x => x.AssetName == "DA_OI_Scrappy_Rooster_Persistence");
        Assert.Equal("Online.Character.Archetype.Scrappy_Rooster", scrappy.IdentifierTag);
        Assert.Equal(-684951495, scrappy.AssetId);

        ItemsCharactersBatch1PersistenceItem blanketRoll = Assert.Single(ItemsCharactersBatchOneCatalog.PersistenceItems, static x => x.AssetName == "DA_OI_BackpackAttachment_BlanketRoll_Persistence");
        Assert.Equal("Online.Character.BackpackCharm.BlanketRoll", blanketRoll.IdentifierTag);
        Assert.Equal(-40690569, blanketRoll.AssetId);

        ItemsCharactersBatch1PersistenceItem bucket = Assert.Single(ItemsCharactersBatchOneCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_BackpackAttachment_Bucket_01_A");
        Assert.Equal("Online.Character.BackpackAttachment.Bucket_01_A", bucket.IdentifierTag);
        Assert.Equal(-1099728399, bucket.AssetId);
    }
}
