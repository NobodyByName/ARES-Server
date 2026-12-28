using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete <c>DA_QuestArea_*</c> exports from <c>next-batch-online-quests-21.json</c> and explicit nulls.</summary>
public sealed class OnlineQuestsBatchTwentyOneCatalogTests
{
    [Fact]
    public void Quests_contains_twenty_five_complete_unique_areas_with_explicit_nulls()
    {
        Assert.Equal(25, OnlineQuestsBatchTwentyOneCatalog.Quests.Length);
        Assert.Equal(25, OnlineQuestsBatchTwentyOneCatalog.Quests.Select(q => q.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, OnlineQuestsBatchTwentyOneCatalog.Quests.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, OnlineQuestsBatchTwentyOneCatalog.Quests.Select(q => q.AssetId).Distinct().Count());

        Assert.All(OnlineQuestsBatchTwentyOneCatalog.Quests, quest =>
        {
            Assert.Equal(24, quest.SerialSize);
            Assert.True(quest.DataAssetReadComplete);
            Assert.Null(quest.Name);
            Assert.Null(quest.LimitInteractionToQuestHavers);
            Assert.Null(quest.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Quests_preserve_exact_source_spellings_and_identifiers()
    {
        OnlineQuestBatchTwentyOneDefinition formicia = OnlineQuestsBatchTwentyOneCatalog.Quests
            .Single(q => q.ExportName == "DA_QuestArea_FormiciaOutpost");
        Assert.Equal("Online.Quest.Area.Dam.FormicaiOutpost", formicia.IdentifierTag);
        Assert.Equal(-491506355, formicia.AssetId);

        OnlineQuestBatchTwentyOneDefinition modifiedWreck = OnlineQuestsBatchTwentyOneCatalog.Quests
            .Single(q => q.ExportName == "DA_QuestArea_POI_BG_ModifiedWreck");
        Assert.Equal("Online.Quest.Area.BlueGate.ModdedWreck", modifiedWreck.IdentifierTag);
        Assert.Equal(1103150348, modifiedWreck.AssetId);

        OnlineQuestBatchTwentyOneDefinition alcantara = OnlineQuestsBatchTwentyOneCatalog.Quests
            .Single(q => q.ExportName == "DA_QuestArea_POI_Alcantara");
        Assert.Equal("Online.Quest.Area.Dam", alcantara.IdentifierTag);
        Assert.Equal(71235951, alcantara.AssetId);
    }

    [Fact]
    public void Blue_gate_poi_areas_account_for_fourteen_entries()
    {
        OnlineQuestBatchTwentyOneDefinition[] blueGatePoi =
        [
            .. OnlineQuestsBatchTwentyOneCatalog.Quests
                .Where(q => q.ExportName.StartsWith("DA_QuestArea_POI_BG_", StringComparison.Ordinal)),
        ];
        Assert.Equal(14, blueGatePoi.Length);
        Assert.All(blueGatePoi, quest => Assert.StartsWith("Online.Quest.Area.BlueGate.", quest.IdentifierTag, StringComparison.Ordinal));
    }
}
