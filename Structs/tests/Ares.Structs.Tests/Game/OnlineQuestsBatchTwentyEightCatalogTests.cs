using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete <c>DA_QuestArea_*</c> exports from <c>next-batch-online-quests-28.json</c> and explicit nulls.</summary>
public sealed class OnlineQuestsBatchTwentyEightCatalogTests
{
    [Fact]
    public void Quests_contains_twenty_five_complete_unique_areas_with_explicit_nulls()
    {
        Assert.Equal(25, OnlineQuestsBatchTwentyEightCatalog.Quests.Length);
        Assert.Equal(25, OnlineQuestsBatchTwentyEightCatalog.Quests.Select(q => q.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, OnlineQuestsBatchTwentyEightCatalog.Quests.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, OnlineQuestsBatchTwentyEightCatalog.Quests.Select(q => q.AssetId).Distinct().Count());

        Assert.All(OnlineQuestsBatchTwentyEightCatalog.Quests, quest =>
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
        OnlineQuestBatchTwentyEightDefinition flightControl = OnlineQuestsBatchTwentyEightCatalog.Quests
            .Single(q => q.ExportName == "DA_QuestArea_Spaceport_FlightControlBuilding_UpperFloor");
        Assert.Equal("Online.Quest.Area.Spaceport.Online.Quest.Area.Spaceport.FlightControlBuilding_UpperFloor", flightControl.IdentifierTag);
        Assert.Equal(-1466498006, flightControl.AssetId);

        OnlineQuestBatchTwentyEightDefinition waterTowers = OnlineQuestsBatchTwentyEightCatalog.Quests
            .Single(q => q.ExportName == "DA_QuestArea_POI_TheDam_WaterTowers");
        Assert.Equal("Location.POI.TheDam.Building.WaterTowers", waterTowers.IdentifierTag);
        Assert.Equal(1028683082, waterTowers.AssetId);

        OnlineQuestBatchTwentyEightDefinition outskirtsBunker = OnlineQuestsBatchTwentyEightCatalog.Quests
            .Single(q => q.ExportName == "DA_QuestArea_Spaceport_OutskirtsBunker");
        Assert.Equal("Online.Quest.Area.Spaceport", outskirtsBunker.IdentifierTag);
        Assert.Equal(963503585, outskirtsBunker.AssetId);
    }

    [Fact]
    public void Spaceport_areas_account_for_ten_entries()
    {
        OnlineQuestBatchTwentyEightDefinition[] spaceport =
        [
            .. OnlineQuestsBatchTwentyEightCatalog.Quests
                .Where(q => q.ExportName.StartsWith("DA_QuestArea_Spaceport_", StringComparison.Ordinal)),
        ];
        Assert.Equal(10, spaceport.Length);
        Assert.All(spaceport, quest => Assert.StartsWith("Online.Quest.Area.Spaceport", quest.IdentifierTag, StringComparison.Ordinal));
    }
}
