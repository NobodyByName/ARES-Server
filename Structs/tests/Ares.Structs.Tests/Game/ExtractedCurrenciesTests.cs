using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted currency definitions in batch 1 and explicit nulls for absent fields.</summary>
public sealed class ExtractedCurrenciesTests
{
    [Fact]
    public void All_contains_ten_distinct_currencies_with_absent_fields_null()
    {
        Assert.Equal(10, ExtractedCurrencies.All.Length);
        Assert.Equal(10, ExtractedCurrencies.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedCurrencies.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedCurrencies.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        foreach (ExtractedCurrencyDefinition item in ExtractedCurrencies.All)
        {
            Assert.Equal(17, item.ItemCategory);
            Assert.Null(item.Purpose);
            Assert.Null(item.Weight);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.False(item.CanDrop);
            Assert.True(item.MustBeUniqueInInventory);
            Assert.Contains("Item.Flag.Persistent", item.Tags);
            Assert.Contains("Item.Flag.Unique", item.Tags);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Reward_pass_and_hard_currencies_match_extracted_effects_and_meshes()
    {
        ExtractedCurrencyDefinition[] withEffects =
        [
            ExtractedCurrencies.BaseRewardPassPoints,
            ExtractedCurrencies.BattlePassPoints,
            ExtractedCurrencies.FlickeringFlamesRewardPassPoints,
            ExtractedCurrencies.FrozenTrailRewardPassPoints,
            ExtractedCurrencies.LegacyRewardPassPoints,
            ExtractedCurrencies.Hard,
        ];

        foreach (ExtractedCurrencyDefinition item in withEffects)
        {
            Assert.Equal(2000000000, item.MaxStackCount);
            Assert.Equal("DialogueBucketParameter.Item", item.DialogueObjectTag);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
        }

        Assert.Equal("/Game/Pioneer/Items/Currency/HardCurrency/SM_RaiderToken_01_A.SM_RaiderToken_01_A", ExtractedCurrencies.Hard.DefaultPickupMesh);
        Assert.Equal(6, ExtractedCurrencies.Hard.AmountBasedPickupMeshCount);
        Assert.Contains("Online.Release.2.9", ExtractedCurrencies.FlickeringFlamesRewardPassPoints.Tags);
        Assert.Contains("Online.Release.Base", ExtractedCurrencies.BattlePassPoints.Tags);
        Assert.Contains("Online.Release.2.0", ExtractedCurrencies.BaseRewardPassPoints.Tags);
        Assert.Contains("Online.Release.2.0", ExtractedCurrencies.FrozenTrailRewardPassPoints.Tags);
        Assert.Contains("Online.Release.2.0", ExtractedCurrencies.LegacyRewardPassPoints.Tags);
        Assert.Null(ExtractedCurrencies.BaseRewardPassPoints.DefaultPickupMesh);
        Assert.Null(ExtractedCurrencies.BaseRewardPassPoints.AmountBasedPickupMeshCount);
    }

    [Fact]
    public void Milestone_expedition_and_live_event_currencies_match_extracted_limits_and_nulls()
    {
        ExtractedCurrencyDefinition[] withoutEffects =
        [
            ExtractedCurrencies.MilestonePoints,
            ExtractedCurrencies.ExpeditionReward,
            ExtractedCurrencies.LiveEvent03,
            ExtractedCurrencies.LiveEvent04,
        ];

        foreach (ExtractedCurrencyDefinition item in withoutEffects)
        {
            Assert.Null(item.DefaultPickupMesh);
            Assert.Null(item.AmountBasedPickupMeshCount);
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Null(item.PickupEffectsImport);
            Assert.Null(item.DropEffectsImport);
        }

        Assert.Null(ExtractedCurrencies.MilestonePoints.DialogueObjectTag);
        Assert.Equal(2000000000, ExtractedCurrencies.MilestonePoints.MaxStackCount);

        Assert.Equal(20, ExtractedCurrencies.ExpeditionReward.MaxStackCount);
        Assert.Contains("Online.Release.1.29", ExtractedCurrencies.ExpeditionReward.Tags);

        Assert.Equal(2000000000, ExtractedCurrencies.LiveEvent03.MaxStackCount);
        Assert.Contains("Online.Release.1.15", ExtractedCurrencies.LiveEvent03.Tags);

        Assert.Equal(2000000000, ExtractedCurrencies.LiveEvent04.MaxStackCount);
        Assert.Contains("Online.Release.1.22", ExtractedCurrencies.LiveEvent04.Tags);
    }
}
