using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class LaunchersFinalBatchCatalogTests
{
    [Fact]
    public void All_contains_eleven_unique_extracted_launcher_variants()
    {
        Assert.Equal(11, LaunchersFinalBatchCatalog.All.Length);
        Assert.Equal(11, LaunchersFinalBatchCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(11, LaunchersFinalBatchCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(LaunchersFinalBatchCatalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Launchers/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemActorClass, StringComparison.Ordinal);
            Assert.Equal(3, e.BaseQualityLevel);
            Assert.True(e.IsUpgradedVariation);
            Assert.True(e.EnablesZoom);
            Assert.True(e.EnablesPrediction);
            Assert.Equal(1, e.ItemCategory);
            Assert.Equal(8, e.Purpose);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.Equal(0.25, e.UnequipTimeToItemsSeconds);
            Assert.Null(e.MaxStackCount);
            Assert.Null(e.DropTags);
            Assert.Equal(["Item.Classification.Rifle"], e.Classifications);
            Assert.Equal(["UI.Crosshair.Firearm.Pistol"], e.DisplayTags);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], e.InventoryItemTypeTags);
            Assert.Contains("Item.Flag.Upgraded", e.Tags);
            Assert.Contains("Online.Release.2.0", e.Tags);
        });
    }

    [Fact]
    public void Medium_and_single_shot_stats_visuals_and_can_drop_match_extracted_values()
    {
        ImmutableArray<LaunchersFinalBatchEntry> medium =
        [
            LaunchersFinalBatchCatalog.MediumIncendiaryRounds,
            LaunchersFinalBatchCatalog.MediumIncendiaryRoundsMagReload,
            LaunchersFinalBatchCatalog.MediumMagReload,
        ];
        foreach (LaunchersFinalBatchEntry e in medium)
        {
            Assert.Equal(7.0, e.Weight);
            Assert.Equal(1.05, e.EquipTimeSeconds);
            Assert.Equal(0.45, e.UnequipTimeSeconds);
            Assert.False(e.CanDrop);
            Assert.Equal("DialogueBucketParameter.Item.Weapon.Hullcracker", e.DialogueObjectTag);
            Assert.Contains("ItemSkin.SkinnableItem.LauncherAntiArcMedium01", e.Tags);
            Assert.Contains("Quest.Groups.Items.SpecificWeapon.Hullcracker", e.QuestTags);
        }
        Assert.EndsWith("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_Ascended_Default_A", LaunchersFinalBatchCatalog.MediumIncendiaryRounds.WeaponVisualsOverride, StringComparison.Ordinal);
        Assert.EndsWith("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_MagReload_A", LaunchersFinalBatchCatalog.MediumIncendiaryRoundsMagReload.WeaponVisualsOverride, StringComparison.Ordinal);
        Assert.EndsWith("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_MagReload_A", LaunchersFinalBatchCatalog.MediumMagReload.WeaponVisualsOverride, StringComparison.Ordinal);

        Assert.All(
            LaunchersFinalBatchCatalog.All.Where(e => e.AssetKey.StartsWith("Launcher_AntiArc_SingleShot_01_", StringComparison.Ordinal)),
            e =>
            {
                Assert.Equal(4.0, e.Weight);
                Assert.Equal(0.65, e.EquipTimeSeconds);
                Assert.Equal(0.4, e.UnequipTimeSeconds);
                Assert.Null(e.CanDrop);
                Assert.Equal("DialogueBucketParameter.Item.Weapon.Rascal", e.DialogueObjectTag);
                Assert.EndsWith("DA_WeaponVisuals_Launcher_AntiArc_SingleShot_01_Ascended_Default_A_02", e.WeaponVisualsOverride, StringComparison.Ordinal);
                Assert.Contains("Quest.Groups.Items.SpecificWeapon.Rascal", e.QuestTags);
            });
    }
}
