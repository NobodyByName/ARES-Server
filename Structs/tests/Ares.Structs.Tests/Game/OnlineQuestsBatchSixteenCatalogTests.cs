using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatchSixteenCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchSixteenCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueQuests()
    {
        ImmutableArray<OnlineQuestBatchSixteenDefinition> all = OnlineQuestsBatchSixteenCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(24, all.Count(q => q.LimitInteractionToQuestHavers is true));
        Assert.Equal(1, all.Count(q => q.LimitInteractionToQuestHavers is null));
        Assert.Equal(1, all.Count(q => q.Name is null));
    }

    [Fact]
    public void RepresentativeQuests_PreserveVerbatimTagsAndNullFields()
    {
        Assert.Equal("Online.Quest.Interact.BlueGate.WalkingTheGrid.GuardTower", OnlineQuestsBatchSixteenCatalog.WakingTheGrid11.IdentifierTag);
        Assert.Equal("Online.Quest.Interact.BlueGate.WalkingTheGrid.CuttingWire", OnlineQuestsBatchSixteenCatalog.WakingTheGrid14.IdentifierTag);
        Assert.Null(OnlineQuestsBatchSixteenCatalog.AreaPOIFieldDepotDustOnTheWire.Name);
        Assert.Null(OnlineQuestsBatchSixteenCatalog.AreaPOIFieldDepotDustOnTheWire.LimitInteractionToQuestHavers);
        Assert.Equal(1389541503, OnlineQuestsBatchSixteenCatalog.AreaPOIFieldDepotDustOnTheWire.AssetId);
        Assert.Equal("Line in the Sand", OnlineQuestsBatchSixteenCatalog.LineInTheSand13.Name);
    }
}
