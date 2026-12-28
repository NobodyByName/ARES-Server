using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted Salvage quest item definitions from <c>next-batch-salvage-21.json</c> and explicit nulls.</summary>
public sealed class SalvageBatchTwentyOneCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_quest_salvage_items_with_shared_metadata_and_unresolved_imports()
    {
        Assert.Equal(10, SalvageBatchTwentyOneCatalog.All.Length);
        Assert.Equal(10, SalvageBatchTwentyOneCatalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentyOneCatalog.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentyOneCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(SalvageBatchTwentyOneCatalog.All, item =>
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Misc.Trinket"], item.InventoryItemTypeTags);
            Assert.Contains("Item.Flag.QuestSpecific", item.Tags);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void First_eight_items_leave_weight_and_can_drop_null_and_mementos_carries_quest_drop_tag()
    {
        SalvageBatchTwentyOneDefinition[] weightlessItems =
        [
            SalvageBatchTwentyOneCatalog.QuestEsrAnalyzer,
            SalvageBatchTwentyOneCatalog.QuestEspressoMachineParts,
            SalvageBatchTwentyOneCatalog.QuestFirstWaveCamcorder,
            SalvageBatchTwentyOneCatalog.QuestFirstWaveCompass,
            SalvageBatchTwentyOneCatalog.QuestFirstWaveRations,
            SalvageBatchTwentyOneCatalog.QuestLiDarScanner,
            SalvageBatchTwentyOneCatalog.QuestLibraryBook,
            SalvageBatchTwentyOneCatalog.QuestMementos,
        ];

        Assert.All(weightlessItems, item =>
        {
            Assert.Null(item.Weight);
            Assert.Null(item.CanDrop);
            Assert.Contains("Online.Release.Base", item.Tags);
        });

        Assert.Contains("Item.Drop.Type.QuestItem", SalvageBatchTwentyOneCatalog.QuestMementos.Tags);
    }

    [Fact]
    public void Moisture_probe_and_nomad_tech_item_preserve_weight_can_drop_and_release_tags()
    {
        SalvageBatchTwentyOneDefinition probe = SalvageBatchTwentyOneCatalog.QuestMoistureProbe;
        Assert.Equal(0.5, probe.Weight);
        Assert.Null(probe.CanDrop);
        Assert.Contains("Online.Release.1.7", probe.Tags);
        Assert.Equal("DialogueBucketParameter.Item.MoistureMeter", probe.DialogueObjectTag);

        SalvageBatchTwentyOneDefinition nomad = SalvageBatchTwentyOneCatalog.QuestNomadTechItem;
        Assert.Equal(0.5, nomad.Weight);
        Assert.False(nomad.CanDrop);
        Assert.Contains("Online.Release.2.0", nomad.Tags);
        Assert.Equal("DialogueBucketParameter.Item.NomadTechItem", nomad.DialogueObjectTag);
    }
}
