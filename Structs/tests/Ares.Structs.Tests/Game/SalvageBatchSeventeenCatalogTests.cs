using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchSeventeenCatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchSeventeenCatalog.Items.Count);
        Assert.Equal(10, SalvageBatchSeventeenCatalog.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "ModComponents",
            "MonkPart",
            "Monolith_Part",
            "Motor",
            "MountainCompound_UtilityKey1",
            "MountainCompound_UtilityKey3",
            "MountainCompound_UtilityKey4",
            "MountainCompound_Utilitykey2",
            "MusicAlbum_01",
            "MusicBox_01",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchSeventeenItemDefinition item = Assert.Contains(name, SalvageBatchSeventeenCatalog.ByTechnicalName);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.NotEmpty(item.Tags);
            Assert.NotEmpty(item.DropTags);
        }
    }

    [Fact]
    public void Mountain_compound_keys_preserve_verbatim_casing_and_null_fields()
    {
        (string Name, string DialogueTag, string RarityTag)[] expectedKeys =
        [
            ("MountainCompound_UtilityKey1", "DialogueBucketParameter.Item.StellaMontisSecurityTowerKey", "Item.Drop.Rarity.03Rare"),
            ("MountainCompound_UtilityKey3", "DialogueBucketParameter.Item.StellaMontisArchivesKey", "Item.Drop.Rarity.04Epic"),
            ("MountainCompound_UtilityKey4", "DialogueBucketParameter.Item.StellaMontisAssemblyAdminKey", "Item.Drop.Rarity.02Uncommon"),
            ("MountainCompound_Utilitykey2", "DialogueBucketParameter.Item.StellaMontisMedicalStorageKey", "Item.Drop.Rarity.02Uncommon"),
        ];

        foreach ((string name, string dialogueTag, string rarityTag) in expectedKeys)
        {
            SalvageBatchSeventeenItemDefinition item = SalvageBatchSeventeenCatalog.ByTechnicalName[name];
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Equal(dialogueTag, item.DialogueObjectTag);
            Assert.Equal(["Online.Release.1.1"], item.Tags);
            Assert.Contains(rarityTag, item.DropTags);
        }
    }

    [Fact]
    public void Material_and_trinket_items_match_extraction()
    {
        Assert.Equal(1, SalvageBatchSeventeenCatalog.ByTechnicalName["ModComponents"].Weight);
        Assert.Equal(5, SalvageBatchSeventeenCatalog.ByTechnicalName["ModComponents"].MaxStackCount);

        Assert.Equal(1, SalvageBatchSeventeenCatalog.ByTechnicalName["MonkPart"].Weight);
        Assert.Equal(3, SalvageBatchSeventeenCatalog.ByTechnicalName["MonkPart"].MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.BombardierCell", SalvageBatchSeventeenCatalog.ByTechnicalName["MonkPart"].DialogueObjectTag);

        Assert.Equal(0.5, SalvageBatchSeventeenCatalog.ByTechnicalName["Monolith_Part"].Weight);
        Assert.Equal(["Online.Release.1.26"], SalvageBatchSeventeenCatalog.ByTechnicalName["Monolith_Part"].Tags);

        Assert.Equal(3, SalvageBatchSeventeenCatalog.ByTechnicalName["Motor"].Weight);
        Assert.Equal(3, SalvageBatchSeventeenCatalog.ByTechnicalName["Motor"].MaxStackCount);

        Assert.Equal(0.3, SalvageBatchSeventeenCatalog.ByTechnicalName["MusicAlbum_01"].Weight);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchSeventeenCatalog.ByTechnicalName["MusicAlbum_01"].InventoryItemTypeTags);

        Assert.Equal(0.4, SalvageBatchSeventeenCatalog.ByTechnicalName["MusicBox_01"].Weight);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchSeventeenCatalog.ByTechnicalName["MusicBox_01"].InventoryItemTypeTags);
    }
}
