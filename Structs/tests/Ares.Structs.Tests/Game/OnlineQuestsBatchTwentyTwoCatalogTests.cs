using Ares.Structs.Game.Quests;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatchTwentyTwoCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_unique_assets()
    {
        Assert.Equal(25, OnlineQuestsBatchTwentyTwoCatalog.Assets.Count);
        Assert.Equal(25, OnlineQuestsBatchTwentyTwoCatalog.ByAssetName.Count);
        Assert.Equal(25, OnlineQuestsBatchTwentyTwoCatalog.Assets.Select(a => a.AssetId).Distinct().Count());
        Assert.Equal(19, OnlineQuestsBatchTwentyTwoCatalog.Assets.Count(a => a.Name is not null));
        Assert.Equal(13, OnlineQuestsBatchTwentyTwoCatalog.Assets.Count(a => a.LimitInteractionToQuestHavers is true));
        Assert.Equal(6, OnlineQuestsBatchTwentyTwoCatalog.Assets.Count(a => a.Name is null && a.LimitInteractionToQuestHavers is null));
    }

    [Fact]
    public void Exact_verbatim_strings_and_nullables_match_extraction()
    {
        OnlineQuestBatchTwentyTwoDefinition farmhouses = OnlineQuestsBatchTwentyTwoCatalog.ByAssetName["DA_OutpostProject_Photograph_Farmhouses"];
        Assert.Equal("Online", farmhouses.Identifier);
        Assert.Equal(-953810689, farmhouses.AssetId);
        Assert.Null(farmhouses.Name);
        Assert.Null(farmhouses.LimitInteractionToQuestHavers);

        OnlineQuestBatchTwentyTwoDefinition groundbreaking = OnlineQuestsBatchTwentyTwoCatalog.ByAssetName["DA_InteractQuest_Groundbreaking1_0"];
        Assert.Equal("Paving the Way 1", groundbreaking.Name);
        Assert.Equal(1296726786, groundbreaking.AssetId);
        Assert.True(groundbreaking.LimitInteractionToQuestHavers);

        OnlineQuestBatchTwentyTwoDefinition unlockBunker = OnlineQuestsBatchTwentyTwoCatalog.ByAssetName["DA_InteractQuest_HiddenBunker_UnlockBunker"];
        Assert.Equal("Unlock Bunker", unlockBunker.Name);
        Assert.Equal(-778201156, unlockBunker.AssetId);
        Assert.Null(unlockBunker.LimitInteractionToQuestHavers);
    }
}
