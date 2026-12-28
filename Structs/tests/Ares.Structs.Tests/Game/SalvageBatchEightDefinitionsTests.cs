using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchEightDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchEightDefinitions.Items.Count);
        Assert.Equal(10, SalvageBatchEightDefinitions.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "ExodusBook",
            "ExodusPrototype",
            "ExpiredSecurityCode",
            "ExplosiveMixture",
            "Extractor_Part",
            "Fabric",
            "Fertilizer",
            "FilmReel_01",
            "FineWristwatch_01",
            "FireballPart",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchEightItemDefinition item = Assert.Contains(name, SalvageBatchEightDefinitions.ByTechnicalName);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(12, item.Purpose);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.NotEmpty(item.Tags);
        }
    }

    [Fact]
    public void Absent_fields_and_non_drop_security_code_match_extraction()
    {
        SalvageBatchEightItemDefinition expiredCode = SalvageBatchEightDefinitions.ByTechnicalName["ExpiredSecurityCode"];
        Assert.Equal(0.5, expiredCode.Weight);
        Assert.Null(expiredCode.MaxStackCount);
        Assert.Equal(14, expiredCode.ItemCategory);
        Assert.False(expiredCode.CanDrop);
        Assert.Null(expiredCode.DropTags);
        Assert.Equal("DialogueBucketParameter.Item.ExpiredSecurityCode", expiredCode.DialogueObjectTag);
        Assert.Equal(["Online.Release.1.17"], expiredCode.Tags);

        SalvageBatchEightItemDefinition extractorPart = SalvageBatchEightDefinitions.ByTechnicalName["Extractor_Part"];
        Assert.Equal(0.5, extractorPart.Weight);
        Assert.Null(extractorPart.MaxStackCount);
        Assert.Equal(14, extractorPart.ItemCategory);
        Assert.Null(extractorPart.CanDrop);
        Assert.Null(extractorPart.DropTags);
        Assert.Equal("DialogueBucketParameter.Item.AssessorMatrix", extractorPart.DialogueObjectTag);
        Assert.Equal(["Online.Release.1.22"], extractorPart.Tags);
    }

    [Fact]
    public void Category_overrides_and_remaining_items_match_extraction()
    {
        SalvageBatchEightItemDefinition exodusBook = SalvageBatchEightDefinitions.ByTechnicalName["ExodusBook"];
        Assert.Equal(0.5, exodusBook.Weight);
        Assert.Equal(5, exodusBook.MaxStackCount);
        Assert.Equal(14, exodusBook.ItemCategory);
        Assert.Null(exodusBook.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.ExodusTechnicalHandbook", exodusBook.DialogueObjectTag);
        Assert.Equal(["Online.Release.2.0", "Research.ItemType.Study"], exodusBook.Tags);
        Assert.NotNull(exodusBook.DropTags);
        Assert.Equal(3, exodusBook.DropTags.Count);

        SalvageBatchEightItemDefinition exodusPrototype = SalvageBatchEightDefinitions.ByTechnicalName["ExodusPrototype"];
        Assert.Equal(1, exodusPrototype.Weight);
        Assert.Equal(3, exodusPrototype.MaxStackCount);
        Assert.Equal(14, exodusPrototype.ItemCategory);
        Assert.Null(exodusPrototype.CanDrop);
        Assert.NotNull(exodusPrototype.DropTags);

        SalvageBatchEightItemDefinition explosiveMixture = SalvageBatchEightDefinitions.ByTechnicalName["ExplosiveMixture"];
        Assert.Equal(0.5, explosiveMixture.Weight);
        Assert.Equal(10, explosiveMixture.MaxStackCount);
        Assert.Equal(6, explosiveMixture.ItemCategory);
        Assert.Null(explosiveMixture.CanDrop);
        Assert.Equal(["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised"], explosiveMixture.InventoryItemTypeTags);
        Assert.NotNull(explosiveMixture.DropTags);

        SalvageBatchEightItemDefinition fabric = SalvageBatchEightDefinitions.ByTechnicalName["Fabric"];
        Assert.Equal(0.1, fabric.Weight);
        Assert.Equal(50, fabric.MaxStackCount);
        Assert.Equal(2, fabric.ItemCategory);
        Assert.Null(fabric.CanDrop);
        Assert.Equal(["Inventory.ItemType.Improvised", "Inventory.ItemType.Consumable"], fabric.InventoryItemTypeTags);
        Assert.NotNull(fabric.DropTags);

        SalvageBatchEightItemDefinition fertilizer = SalvageBatchEightDefinitions.ByTechnicalName["Fertilizer"];
        Assert.Equal(0.4, fertilizer.Weight);
        Assert.Equal(5, fertilizer.MaxStackCount);
        Assert.Equal(14, fertilizer.ItemCategory);
        Assert.Null(fertilizer.CanDrop);
        Assert.NotNull(fertilizer.DropTags);

        SalvageBatchEightItemDefinition filmReel = SalvageBatchEightDefinitions.ByTechnicalName["FilmReel_01"];
        Assert.Equal(0.2, filmReel.Weight);
        Assert.Equal(3, filmReel.MaxStackCount);
        Assert.Equal(14, filmReel.ItemCategory);
        Assert.Null(filmReel.CanDrop);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], filmReel.InventoryItemTypeTags);
        Assert.NotNull(filmReel.DropTags);

        SalvageBatchEightItemDefinition wristwatch = SalvageBatchEightDefinitions.ByTechnicalName["FineWristwatch_01"];
        Assert.Equal(0.2, wristwatch.Weight);
        Assert.Equal(3, wristwatch.MaxStackCount);
        Assert.Equal(14, wristwatch.ItemCategory);
        Assert.Null(wristwatch.CanDrop);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "ItemSize.Small", "Online.Release.Base"], wristwatch.Tags);
        Assert.NotNull(wristwatch.DropTags);

        SalvageBatchEightItemDefinition fireballPart = SalvageBatchEightDefinitions.ByTechnicalName["FireballPart"];
        Assert.Equal(0.5, fireballPart.Weight);
        Assert.Equal(3, fireballPart.MaxStackCount);
        Assert.Equal(6, fireballPart.ItemCategory);
        Assert.Null(fireballPart.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.FireballBurner", fireballPart.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised"], fireballPart.InventoryItemTypeTags);
        Assert.NotNull(fireballPart.DropTags);
    }
}
