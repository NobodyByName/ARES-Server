using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatchSixCatalogTests
{
    [Fact]
    public void Quests_match_all_twenty_five_extracted_packages()
    {
        Assert.Equal(25, OnlineQuestsBatchSixCatalog.Quests.Length);
        foreach (OnlineQuestBatchSixDefinition quest in OnlineQuestsBatchSixCatalog.Quests)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_InteractQuest_", quest.PackagePath);
            Assert.StartsWith("Online.Quest.Interact.", quest.IdentifierTag);
            Assert.Equal("ScriptImport:38cd1f39d2172669", quest.ClassImport);
            Assert.NotEqual(0, quest.AssetId);
        }
    }

    [Fact]
    public void Absent_fields_remain_explicitly_null()
    {
        OnlineQuestBatchSixDefinition harvester = Assert.Single(
            OnlineQuestsBatchSixCatalog.Quests,
            q => q.Name == "DA_InteractQuest_Harvester_Core");
        Assert.Null(harvester.DisplayName);
        Assert.Null(harvester.LimitInteractionToQuestHavers);

        Assert.Equal(2, OnlineQuestsBatchSixCatalog.Quests.Count(q => q.LimitInteractionToQuestHavers == true));
        Assert.Equal(23, OnlineQuestsBatchSixCatalog.Quests.Count(q => q.LimitInteractionToQuestHavers is null));
    }

    [Fact]
    public void Monolith_variants_preserve_exact_display_name()
    {
        OnlineQuestBatchSixDefinition[] monoliths =
        [
            .. OnlineQuestsBatchSixCatalog.Quests
                .Where(q => q.Name.StartsWith("DA_InteractQuest_LootArc_Monolith", StringComparison.Ordinal)),
        ];
        Assert.Equal(4, monoliths.Length);
        Assert.All(monoliths, q => Assert.Equal("LootArcMonolithFrame", q.DisplayName));
    }
}
