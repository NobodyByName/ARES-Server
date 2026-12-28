using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class NpcFinalBatchCatalogTests
{
    [Fact]
    public void Catalog_contains_all_eight_distinct_npc_items()
    {
        Assert.Equal(8, NpcFinalBatchCatalog.All.Length);
        Assert.Equal(8, NpcFinalBatchCatalog.All.Select(static x => x.Name).Distinct().Count());
        Assert.Equal(8, NpcFinalBatchCatalog.All.Select(static x => x.DataAssetPackage).Distinct().Count());
        Assert.Equal(8, NpcFinalBatchCatalog.All.Select(static x => x.BackgroundActorTag).Distinct().Count());
    }

    [Fact]
    public void All_entries_match_shared_cooked_metadata_and_leave_absent_fields_null()
    {
        foreach (NpcFinalBatchItemDefinition item in NpcFinalBatchCatalog.All)
        {
            Assert.True(item.DataAssetReadComplete);
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.ItemCategory);
            Assert.Null(item.Purpose);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.CanDrop);
            Assert.Null(item.DialogueObjectTag);
            Assert.Null(item.InventoryItemTypeTags);
            Assert.Null(item.DropTags);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Juanito_includes_release_1_26_and_unlock_flag()
    {
        Assert.Equal("FE.Actors.NPC.Juanito", NpcFinalBatchCatalog.Juanito.BackgroundActorTag);
        Assert.Equal(53, NpcFinalBatchCatalog.Juanito.SerialSize);
        Assert.Equal(["Item.NPC.Juanito", "Online.Release.1.26", "Item.Flag.Unlock"], NpcFinalBatchCatalog.Juanito.Tags);
    }

    [Theory]
    [InlineData("NPC_Apollo", "FE.Actors.NPC.Apollo", "Item.NPC.Apollo")]
    [InlineData("NPC_Bilguun", "FE.Actors.NPC.Bilguun", "Item.NPC.Bilguun")]
    [InlineData("NPC_Celeste", "FE.Actors.NPC.Celeste", "Item.NPC.Celeste")]
    [InlineData("NPC_Lance", "FE.Actors.NPC.Lance", "Item.NPC.Lance")]
    [InlineData("NPC_Posh", "FE.Actors.NPC.Posh", "Item.NPC.Posh")]
    [InlineData("NPC_Shani", "FE.Actors.NPC.Shani", "Item.NPC.Shani")]
    [InlineData("NPC_TianWen", "FE.Actors.NPC.TianWen", "Item.NPC.TianWen")]
    public void Base_release_npcs_match_expected_tags_and_serial_size(
        string name,
        string expectedBackgroundActorTag,
        string expectedNpcTag)
    {
        NpcFinalBatchItemDefinition item = NpcFinalBatchCatalog.All.Single(x => x.Name == name);
        Assert.Equal(expectedBackgroundActorTag, item.BackgroundActorTag);
        Assert.Equal([expectedNpcTag, "Online.Release.Base"], item.Tags);
        Assert.Equal(45, item.SerialSize);
    }
}
