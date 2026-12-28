using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatchElevenCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchElevenCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueInteractionQuests()
    {
        ImmutableArray<OnlineQuestBatchElevenDefinition> all = OnlineQuestsBatchElevenCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(24, all.Count(q => q.LimitInteractionToQuestHavers is true));
        Assert.Equal(1, all.Count(q => q.LimitInteractionToQuestHavers is null));
        Assert.All(all, q => Assert.StartsWith("/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_", q.DataAssetPackage, StringComparison.Ordinal));
    }

    [Fact]
    public void RepresentativeInteractionQuests_PreserveVerbatimNamesAndNullLimitFlag()
    {
        Assert.Equal("BG  Scan Android", OnlineQuestsBatchElevenCatalog.HomeToRoost11.Name);
        Assert.Equal("Nomad Recording", OnlineQuestsBatchElevenCatalog.NomadSideStory11.Name);
        Assert.Equal("Nomad Recording", OnlineQuestsBatchElevenCatalog.NomadSideStory14.Name);
        Assert.Equal("Stella Montis Enable Power", OnlineQuestsBatchElevenCatalog.HiddenBunkerStellaMontisPowerFailure.Name);
        Assert.Equal("Stella Montis Enable Power", OnlineQuestsBatchElevenCatalog.HiddenBunkerStellaMontisEnablePower.Name);
        Assert.Null(OnlineQuestsBatchElevenCatalog.FrigateSpecialCargoLoot.LimitInteractionToQuestHavers);
        Assert.Equal(1107336078, OnlineQuestsBatchElevenCatalog.FrigateSpecialCargoLoot.AssetId);
    }
}
