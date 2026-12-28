using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class AscendedFirearmsFinalBatchCatalogTests
{
    [Fact]
    public void All_contains_eleven_unique_extracted_ascended_firearms()
    {
        Assert.Equal(11, AscendedFirearmsFinalBatchCatalog.All.Length);
        Assert.Equal(11, AscendedFirearmsFinalBatchCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(11, AscendedFirearmsFinalBatchCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(AscendedFirearmsFinalBatchCatalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Firearms/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemActorClass, StringComparison.Ordinal);
            Assert.True(e.IsUpgradedVariation);
            Assert.True(e.EnablesZoom);
            Assert.True(e.EnablesPrediction);
            Assert.Equal(1, e.ItemCategory);
            Assert.Equal(8, e.Purpose);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.False(e.CanDrop);
            Assert.Equal(0.25, e.UnequipTimeToItemsSeconds);
            Assert.Null(e.MaxStackCount);
            Assert.Null(e.Rarity);
            Assert.Null(e.DropTags);
            Assert.Equal(["Item.Classification.Rifle"], e.Classifications);
            Assert.Equal(["Item.Flag.Upgraded", "Online.Release.2.0"], e.Tags);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], e.InventoryItemTypeTags);
            Assert.Contains("Quest.Groups.Items.EnergyAmmoWeapon", e.QuestTags);
        });
    }

    [Fact]
    public void Equalizer_and_jupiter_stats_scopes_and_visuals_match_extracted_values()
    {
        Assert.All(
            AscendedFirearmsFinalBatchCatalog.All.Where(e => e.AssetKey.StartsWith("Special_BeamRifle_01_", StringComparison.Ordinal)),
            e =>
            {
                Assert.Equal(14.0, e.Weight);
                Assert.Equal(1.3, e.EquipTimeSeconds);
                Assert.Equal(0.7, e.UnequipTimeSeconds);
                Assert.Equal("DialogueBucketParameter.Item.Weapon.Equalizer", e.DialogueObjectTag);
                Assert.Equal(["UI.Crosshair.Firearm.SMG"], e.DisplayTags);
                Assert.EndsWith("DA_WeaponVisuals_Special_BeamRifle_01_Ascended_Default_A", e.WeaponVisualsOverride, StringComparison.Ordinal);
                Assert.Contains("Quest.Groups.Items.SpecificWeapon.Equalizer", e.QuestTags);
            });

        Assert.All(
            AscendedFirearmsFinalBatchCatalog.All.Where(e => e.AssetKey.StartsWith("Special_Railgun_01_", StringComparison.Ordinal)),
            e =>
            {
                Assert.Equal(9.0, e.Weight);
                Assert.Equal(1.05, e.EquipTimeSeconds);
                Assert.Equal(0.75, e.UnequipTimeSeconds);
                Assert.Equal("DialogueBucketParameter.Item.Weapon.Jupiter", e.DialogueObjectTag);
                Assert.Contains("Quest.Groups.Items.SpecificWeapon.Jupiter", e.QuestTags);
                if (e.AssetKey.Contains("Scoped", StringComparison.Ordinal))
                {
                    Assert.Equal(["UI.Crosshair.Scope.Sniper.Jupiter"], e.DisplayTags);
                    Assert.EndsWith("DA_WeaponVisuals_Special_SniperRifle_Railgun_01_Ascended_Scoped_A", e.WeaponVisualsOverride, StringComparison.Ordinal);
                }
                else
                {
                    Assert.Equal(["UI.Crosshair.Firearm.SMG"], e.DisplayTags);
                    Assert.EndsWith("DA_WeaponVisuals_Special_SniperRifle_Railgun_01_Ascended_Default_A", e.WeaponVisualsOverride, StringComparison.Ordinal);
                }
            });
    }
}
