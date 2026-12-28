using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatchEightCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchEightCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueLootInteractQuests()
    {
        ImmutableArray<OnlineQuestBatchEightDefinition> all = OnlineQuestsBatchEightCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.All(all, q =>
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_InteractQuest_Loot", q.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(q.LimitInteractionToQuestHavers);
        });
    }

    [Fact]
    public void RepresentativeLootInteractQuests_PreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.Equal("LootArcPop", OnlineQuestsBatchEightCatalog.LootArcPop.Name);
        Assert.Equal(1427291136, OnlineQuestsBatchEightCatalog.LootArcPop.AssetId);
        Assert.Equal("LootArcSentinel", OnlineQuestsBatchEightCatalog.LootArcSentinel01.Name);
        Assert.Equal("Online.Quest.Interact.LootArc.Sentinel", OnlineQuestsBatchEightCatalog.LootArcSentinel01.IdentifierTag);
        Assert.Equal("LootFrozenRaiderCache", OnlineQuestsBatchEightCatalog.LootFrozenRaiderCaches.Name);
        Assert.Equal("Online.Quest.Interact.LootFrozenRaiderCache", OnlineQuestsBatchEightCatalog.LootFrozenRaiderCaches.IdentifierTag);
        Assert.Equal("LootHuskAny", OnlineQuestsBatchEightCatalog.LootHuskAny.Name);
        Assert.Equal("Online.Quest.Interact.LootHusk", OnlineQuestsBatchEightCatalog.LootHuskAny.IdentifierTag);
        Assert.Equal(-2080558679, OnlineQuestsBatchEightCatalog.LootHuskRocketeer.AssetId);
    }
}
