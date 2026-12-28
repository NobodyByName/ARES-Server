using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineQuestsBatchTwoCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchTwoCatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveDistinctQuestDefinitionsWithExpectedKindCounts()
    {
        ImmutableArray<OnlineQuestBatchTwoDefinition> all = OnlineQuestsBatchTwoCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());

        Assert.Equal(6, all.Count(q => q.Kind == "InteractionQuest"));
        Assert.Equal(15, all.Count(q => q.Kind == "PhotoObjective"));
        Assert.Equal(4, all.Count(q => q.Kind == "QuestArea"));
    }

    [Fact]
    public void AbsentFields_RemainExplicitlyNullOnPhotoAndAreaEntries()
    {
        ImmutableArray<OnlineQuestBatchTwoDefinition> all = OnlineQuestsBatchTwoCatalog.All;

        Assert.Equal(6, all.Count(q => q.DisplayName is not null));
        Assert.Equal(19, all.Count(q => q.DisplayName is null));
        Assert.Equal(6, all.Count(q => q.LimitInteractionToQuestHavers == true));
        Assert.Equal(19, all.Count(q => q.LimitInteractionToQuestHavers is null));
    }

    [Fact]
    public void NonStandardTagMappings_ArePreservedVerbatim()
    {
        Assert.Equal("Online.Quest.TakePhoto.NomadQuestline2_2", OnlineQuestsBatchTwoCatalog.PhotoNomadsQuestline2_2.IdentifierTag);
        Assert.Equal(-623920490, OnlineQuestsBatchTwoCatalog.PhotoNomadsQuestline2_2.AssetId);

        Assert.Equal("Online.Quest.TakePhoto.NomadQuestline2_1", OnlineQuestsBatchTwoCatalog.PhotoNomadsQuestline2_1.IdentifierTag);
        Assert.Equal(265921410, OnlineQuestsBatchTwoCatalog.PhotoNomadsQuestline2_1.AssetId);

        Assert.Equal("Online.Quest.TakePhoto.BigFallenARC1_1", OnlineQuestsBatchTwoCatalog.PhotoBigFallenArc1_1.IdentifierTag);
        Assert.Equal("Online.Quest.TakePhoto.ReducedToRubble1_Highway", OnlineQuestsBatchTwoCatalog.PhotoReducedToRubble1Highway.IdentifierTag);
        Assert.Equal("Online.Quest.Area.StellaMontis.Comms", OnlineQuestsBatchTwoCatalog.AreaStellaMontisHiddenBunkerComms.IdentifierTag);
    }
}
