using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatchTwelveCatalogTests
{
    [Fact]
    public void Quests_match_all_twenty_five_extracted_packages()
    {
        Assert.Equal(25, OnlineQuestsBatchTwelveCatalog.Quests.Length);
        foreach (OnlineQuestBatchTwelveDefinition quest in OnlineQuestsBatchTwelveCatalog.Quests)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_InteractQuest_", quest.PackagePath);
            Assert.StartsWith("Online.Quest.Interact.", quest.IdentifierTag);
            Assert.Equal("ScriptImport:38cd1f39d2172669", quest.ClassImport);
            Assert.NotEqual(0, quest.AssetId);
        }
    }

    [Fact]
    public void Absent_limit_flags_remain_explicitly_null()
    {
        Assert.Equal(21, OnlineQuestsBatchTwelveCatalog.Quests.Count(q => q.LimitInteractionToQuestHavers == true));
        Assert.Equal(4, OnlineQuestsBatchTwelveCatalog.Quests.Count(q => q.LimitInteractionToQuestHavers is null));
    }

    [Fact]
    public void Verbatim_display_names_are_preserved()
    {
        OnlineQuestBatchTwelveDefinition android = Assert.Single(
            OnlineQuestsBatchTwelveCatalog.Quests,
            q => q.Name == "DA_InteractQuest_SM_AndroidInteract1_1");
        Assert.Equal("Androind interaction", android.DisplayName);

        OnlineQuestBatchTwelveDefinition photoRover = Assert.Single(
            OnlineQuestsBatchTwelveCatalog.Quests,
            q => q.Name == "DA_InteractQuest_SM_Intro3_PhotoRover");
        OnlineQuestBatchTwelveDefinition securityPapers = Assert.Single(
            OnlineQuestsBatchTwelveCatalog.Quests,
            q => q.Name == "DA_InteractQuest_SM_Intro3_SecurityPapers");
        Assert.Equal("Security Papers", photoRover.DisplayName);
        Assert.Equal("Security Papers", securityPapers.DisplayName);
    }
}
