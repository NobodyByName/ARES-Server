using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatchEighteenCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchEighteenCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueQuests()
    {
        ImmutableArray<OnlineQuestBatchEighteenDefinition> all = OnlineQuestsBatchEighteenCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(18, all.Count(q => q.LimitInteractionToQuestHavers is true));
        Assert.Equal(7, all.Count(q => q.LimitInteractionToQuestHavers is null));
        Assert.Equal(7, all.Count(q => q.Name is null));
    }

    [Fact]
    public void RepresentativeQuests_PreserveVerbatimSpellingAndNullFields()
    {
        Assert.Equal("DA_InteractionQuest_StableHouseing1_4", OnlineQuestsBatchEighteenCatalog.StableHouseing14.AssetName);
        Assert.Equal("Stable Housing", OnlineQuestsBatchEighteenCatalog.StableHouseing14.Name);
        Assert.Equal("Online.Quest.Interact.StellaMontis.StableHousing.Interaction4", OnlineQuestsBatchEighteenCatalog.StableHouseing14.IdentifierTag);
        Assert.Null(OnlineQuestsBatchEighteenCatalog.AreaDamPowerControl.Name);
        Assert.Null(OnlineQuestsBatchEighteenCatalog.AreaDamPowerControl.LimitInteractionToQuestHavers);
        Assert.Equal(1014720552, OnlineQuestsBatchEighteenCatalog.LastEntry13.AssetId);
    }
}
