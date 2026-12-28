using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete <c>DA_InteractQuest_TheDam_*</c> exports from <c>next-batch-online-quests-17.json</c>.</summary>
public sealed class OnlineQuestsBatchSeventeenCatalogTests
{
    [Fact]
    public void Quests_contains_twenty_five_complete_unique_packages()
    {
        Assert.Equal(25, OnlineQuestsBatchSeventeenCatalog.Quests.Length);
        Assert.Equal(25, OnlineQuestsBatchSeventeenCatalog.Quests.Select(q => q.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, OnlineQuestsBatchSeventeenCatalog.Quests.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, OnlineQuestsBatchSeventeenCatalog.Quests.Select(q => q.AssetId).Distinct().Count());

        foreach (OnlineQuestBatchSeventeenDefinition quest in OnlineQuestsBatchSeventeenCatalog.Quests)
        {
            Assert.True(quest.SerialSize > 0);
            Assert.True(quest.DataAssetReadComplete);
            Assert.True(quest.LimitInteractionToQuestHavers);
            Assert.False(string.IsNullOrEmpty(quest.Name));
            Assert.Null(quest.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Quests_preserve_exact_verbatim_cooked_names_and_identifiers()
    {
        OnlineQuestBatchSeventeenDefinition pump = OnlineQuestsBatchSeventeenCatalog.Quests
            .Single(q => q.ExportName == "DA_InteractQuest_TheDam_TheLeague1_1_Pump");
        Assert.Equal("TheDam_TheLeague Football", pump.Name);
        Assert.Equal("Online.Quest.Interact.TheDam.TheLeague1_1.Pump", pump.IdentifierTag);
        Assert.Equal(1614703880, pump.AssetId);

        OnlineQuestBatchSeventeenDefinition cleanDream = OnlineQuestsBatchSeventeenCatalog.Quests
            .Single(q => q.ExportName == "DA_InteractQuest_TheDam_TheCleanDream1_1");
        Assert.Equal("The Clean Dream", cleanDream.Name);
        Assert.Equal("Online.Quest.Interact.TheCleanDream", cleanDream.IdentifierTag);
        Assert.Equal(-1517499326, cleanDream.AssetId);

        OnlineQuestBatchSeventeenDefinition memorial = OnlineQuestsBatchSeventeenCatalog.Quests
            .Single(q => q.ExportName == "DA_InteractQuest_TheDam_Memorial1_2");
        Assert.Equal("Memorial2", memorial.Name);
        Assert.Equal(157230831, memorial.AssetId);
    }

    [Fact]
    public void Straight_record_series_contains_four_artifacts_and_five_emp_entries()
    {
        OnlineQuestBatchSeventeenDefinition[] straightRecord =
        [
            .. OnlineQuestsBatchSeventeenCatalog.Quests
                .Where(q => q.ExportName.StartsWith("DA_InteractQuest_TheDam_StraightRecord", StringComparison.Ordinal)),
        ];
        Assert.Equal(9, straightRecord.Length);
        Assert.Equal(4, straightRecord.Count(q => q.Name.StartsWith("Collect Artifact ", StringComparison.Ordinal)));
        Assert.Equal(2, straightRecord.Count(q => q.Name.StartsWith("EMP Device ", StringComparison.Ordinal)));
        Assert.Equal(3, straightRecord.Count(q => q.Name.StartsWith("EMP Trigger ", StringComparison.Ordinal)));
    }
}
