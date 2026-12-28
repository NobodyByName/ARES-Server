using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineQuestsBatchThreeCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchThreeCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueInteractQuests()
    {
        ImmutableArray<OnlineQuestBatchThreeDefinition> all = OnlineQuestsBatchThreeCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, q => Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_InteractQuest_", q.DataAssetPackage, StringComparison.Ordinal));
    }

    [Fact]
    public void OptionalDisplayNameAndLimitFlags_PreserveExplicitNulls()
    {
        ImmutableArray<OnlineQuestBatchThreeDefinition> all = OnlineQuestsBatchThreeCatalog.All;

        Assert.Equal(2, all.Count(q => q.DisplayName is null));
        Assert.Equal(3, all.Count(q => q.LimitInteractionToQuestHavers is null));
        Assert.Equal(22, all.Count(q => q.LimitInteractionToQuestHavers == true));
        Assert.Null(OnlineQuestsBatchThreeCatalog.InteractBreachDoor.LimitInteractionToQuestHavers);
        Assert.Equal("BreachDoor", OnlineQuestsBatchThreeCatalog.InteractBreachDoor.DisplayName);
        Assert.Null(OnlineQuestsBatchThreeCatalog.InteractBuriedCity_LifeOfPharma1_1_Photo.DisplayName);
        Assert.Null(OnlineQuestsBatchThreeCatalog.InteractBuriedCity_LifeOfPharma1_1_Photo.LimitInteractionToQuestHavers);
        Assert.Null(OnlineQuestsBatchThreeCatalog.InteractBuriedCity_LifeOfPharma1_2_Photo.DisplayName);
        Assert.Null(OnlineQuestsBatchThreeCatalog.InteractBuriedCity_LifeOfPharma1_2_Photo.LimitInteractionToQuestHavers);
    }

    [Fact]
    public void RepresentativeQuests_MatchCookedIdentifiersAndAssetIds()
    {
        Assert.Equal("A New Type Of Plant 1", OnlineQuestsBatchThreeCatalog.InteractANewTypeOFPlant1_1.DisplayName);
        Assert.Equal(-1962130308, OnlineQuestsBatchThreeCatalog.InteractANewTypeOFPlant1_1.AssetId);
        Assert.Equal("Online.Quest.Interact.BuriedCity.EastTower.FuelCell", OnlineQuestsBatchThreeCatalog.InteractBuriedCity_Com_Outpost1.IdentifierTag);
        Assert.Equal("Online.Quest.Interact.BuriedCity.PiazzaArbusto.LifeOfPharma1_3", OnlineQuestsBatchThreeCatalog.InteractBuriedCity_LifeOfPharma1_3.IdentifierTag);
        Assert.Equal(-1735602742, OnlineQuestsBatchThreeCatalog.InteractBuriedCity_LifeOfPharma1_3.AssetId);
    }
}
