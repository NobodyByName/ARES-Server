using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class GadgetsBatchTwoCatalogTests
{
    [Fact]
    public void All_contains_the_five_unique_extracted_gadgets()
    {
        Assert.Equal(5, GadgetsBatchTwoCatalog.All.Count);
        Assert.Equal(5, GadgetsBatchTwoCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, GadgetsBatchTwoCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        foreach (GadgetBatchTwoEntry e in GadgetsBatchTwoCatalog.All)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Gadgets/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemActorClass, StringComparison.Ordinal);
            Assert.StartsWith("/Game/Pioneer/Items/Gadgets/", e.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.StartsWith("DialogueBucketParameter.Item.", e.DialogueObjectTag, StringComparison.Ordinal);
            Assert.Equal(9, e.ItemCategory);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.NotNull(e.ReleaseTag);
            Assert.Contains("Inventory.ItemType.Gadget", e.InventoryItemTypeTags);
            Assert.NotNull(e.DropTags);
            Assert.NotNull(e.DisplayTags);
            Assert.NotNull(e.QuestTags);
            Assert.NotNull(e.UndecodedEffectPaths);
        }
    }

    [Fact]
    public void PhotoelectricCloak_matches_extracted_values_and_leaves_undecoded_fields_null()
    {
        GadgetBatchTwoEntry item = GadgetsBatchTwoCatalog.PhotoelectricCloak;
        Assert.Equal("ARCFriendifierGadgetV2", item.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.PhotoelectricCloak", item.DialogueObjectTag);
        Assert.Equal(3.0, item.Weight);
        Assert.Equal(1, item.Purpose);
        Assert.Equal(0.35, item.EquipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeToItemsSeconds);
        Assert.Null(item.DurabilityConsumedOnUse);
        Assert.Equal(0.00115, item.DurabilityConsumedPerSecondWhileUsed);
        Assert.Null(item.DurabilityConsumedPerSecondWhileSecondaryUsed);
        Assert.Null(item.EnablesZoom);
        Assert.Null(item.EnablesPrediction);
        Assert.Equal("Online.Release.Base", item.ReleaseTag);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget"], item.DropTags);
        Assert.Empty(item.DisplayTags);
        Assert.Empty(item.QuestTags);
        Assert.Equal(5, item.OnUsePositionSource);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_ARCFriendifier_Use.DA_ARCFriendifier_Use", item.OnUseEffectDataAsset);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_ARCFriendifier_EndUse.DA_ARCFriendifier_EndUse", item.OnUseEndedEffectDataAsset);
        Assert.Null(item.ActivationCost);
        Assert.Null(item.FailedAttemptActivationCostFraction);
        Assert.Null(item.DestroyWhenConsumed);
        Assert.Null(item.EnableChargeTimer);
        Assert.Null(item.ChargeTimerDurationSeconds);
        Assert.Null(item.BaseCameraZoomTimeSeconds);
        Assert.Null(item.WalkOnSecondaryUse);
        Assert.Null(item.BlockSprintAfterPrimaryUseDurationSeconds);
        Assert.Null(item.SprayCollisionScale);
        Assert.Null(item.ForwardSprayOffset);
        Assert.Null(item.ScaleOnEquip);
        Assert.Equal(60.0, item.GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds);
        Assert.Null(item.Effects);
        Assert.Equal(["/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/GE_ContinuousPowerDrain_ARCFriendifierV2"], item.UndecodedEffectPaths);
        Assert.Null(item.TetherAnchor);
    }

    [Fact]
    public void PoweredDescender_matches_extracted_values()
    {
        GadgetBatchTwoEntry item = GadgetsBatchTwoCatalog.PoweredDescender;
        Assert.Equal("PoweredDescender", item.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.PoweredDescender", item.DialogueObjectTag);
        Assert.Equal(5.0, item.Weight);
        Assert.Equal(1, item.Purpose);
        Assert.Equal(0.35, item.EquipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeToItemsSeconds);
        Assert.Equal(0.005, item.DurabilityConsumedPerSecondWhileUsed);
        Assert.Equal("Online.Release.1.26", item.ReleaseTag);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget.Traversal"], item.DropTags);
        Assert.Equal(5, item.OnUsePositionSource);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_PoweredDescender_Start.DA_PoweredDescender_Start", item.OnUseEffectDataAsset);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_PoweredDescender_Stop.DA_PoweredDescender_Stop", item.OnUseEndedEffectDataAsset);
        Assert.True(item.ScaleOnEquip);
        Assert.Null(item.ActivationCost);
        Assert.Null(item.Effects);
        Assert.Empty(item.UndecodedEffectPaths);
        Assert.Null(item.TetherAnchor);
    }

    [Fact]
    public void FlameSpray_matches_extracted_values_and_burning_effect()
    {
        GadgetBatchTwoEntry item = GadgetsBatchTwoCatalog.FlameSpray;
        Assert.Equal("SprayCan_Fire", item.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.FlameSpray", item.DialogueObjectTag);
        Assert.Equal(1.0, item.Weight);
        Assert.Null(item.Purpose);
        Assert.Equal(0.2, item.EquipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeToItemsSeconds);
        Assert.Equal(0.05, item.DurabilityConsumedPerSecondWhileUsed);
        Assert.Equal(0.10000000149011612, item.DurabilityConsumedPerSecondWhileSecondaryUsed);
        Assert.Equal("Online.Release.Base", item.ReleaseTag);
        Assert.Equal(["Item.Drop.Category.Area.Raider"], item.DropTags);
        Assert.Equal(["UI.HUD.Durability"], item.DisplayTags);
        Assert.Equal(["Quest.Groups.Items.FireDamageItems"], item.QuestTags);
        Assert.Equal(3, item.OnUsePositionSource);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/FireSpray/DA_FireSpray_Use.DA_FireSpray_Use", item.OnUseEffectDataAsset);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/FireSpray/DA_FireSpray_EndUse.DA_FireSpray_EndUse", item.OnUseEndedEffectDataAsset);
        Assert.False(item.DestroyWhenConsumed);
        Assert.Equal(4.5, item.SprayCollisionScale);
        Assert.Equal((10.0, 0.0, 8.5), item.ForwardSprayOffset);
        Assert.Empty(item.UndecodedEffectPaths);
        Assert.Null(item.TetherAnchor);

        Assert.NotNull(item.Effects);
        GadgetEffectDefinition effect = Assert.Single(item.Effects);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/SprayCan_Fire/GE_SprayCan_Fire.GE_SprayCan_Fire_C", effect.EffectClass);
        Assert.Equal("Infinite", effect.DurationPolicy);
        Assert.Null(effect.DurationSeconds);
        Assert.Equal(0.10000000149011612, effect.PeriodSeconds);
        Assert.True(effect.ExecutePeriodicOnApplication);
        Assert.Equal("NeverReset", effect.PeriodInhibitionPolicy);
        Assert.True(effect.IsPeriodic);
        Assert.Equal(["Status.Burning"], effect.GrantedTags);
    }

    [Fact]
    public void TetherLauncher_and_TetherAnchor_match_extracted_values()
    {
        Assert.Equal("TetherGun", GadgetsBatchTwoCatalog.TetherLauncher.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.TetherLauncher", GadgetsBatchTwoCatalog.TetherLauncher.DialogueObjectTag);
        Assert.Equal(5.0, GadgetsBatchTwoCatalog.TetherLauncher.Weight);
        Assert.Equal(2, GadgetsBatchTwoCatalog.TetherLauncher.Purpose);
        Assert.Equal(0.35, GadgetsBatchTwoCatalog.TetherLauncher.EquipTimeSeconds);
        Assert.Equal(0.2, GadgetsBatchTwoCatalog.TetherLauncher.UnequipTimeSeconds);
        Assert.Equal(0.2, GadgetsBatchTwoCatalog.TetherLauncher.UnequipTimeToItemsSeconds);
        Assert.Equal(0.03, GadgetsBatchTwoCatalog.TetherLauncher.DurabilityConsumedOnUse);
        Assert.True(GadgetsBatchTwoCatalog.TetherLauncher.EnablesZoom);
        Assert.True(GadgetsBatchTwoCatalog.TetherLauncher.EnablesPrediction);
        Assert.Equal("Online.Release.2.0", GadgetsBatchTwoCatalog.TetherLauncher.ReleaseTag);
        Assert.Equal(["UI.Crosshair.TetherLauncher"], GadgetsBatchTwoCatalog.TetherLauncher.DisplayTags);
        Assert.Null(GadgetsBatchTwoCatalog.TetherLauncher.OnUsePositionSource);
        Assert.Null(GadgetsBatchTwoCatalog.TetherLauncher.OnUseEffectDataAsset);
        Assert.Null(GadgetsBatchTwoCatalog.TetherLauncher.OnUseEndedEffectDataAsset);
        Assert.Equal(55.0, GadgetsBatchTwoCatalog.TetherLauncher.ActivationCost);
        Assert.Equal(0.3, GadgetsBatchTwoCatalog.TetherLauncher.FailedAttemptActivationCostFraction);
        Assert.False(GadgetsBatchTwoCatalog.TetherLauncher.DestroyWhenConsumed);
        Assert.Equal(1.0, GadgetsBatchTwoCatalog.TetherLauncher.ChargeTimerDurationSeconds);
        Assert.Equal(0.2, GadgetsBatchTwoCatalog.TetherLauncher.BaseCameraZoomTimeSeconds);
        Assert.True(GadgetsBatchTwoCatalog.TetherLauncher.WalkOnSecondaryUse);
        Assert.Null(GadgetsBatchTwoCatalog.TetherLauncher.Effects);
        Assert.Empty(GadgetsBatchTwoCatalog.TetherLauncher.UndecodedEffectPaths);

        Assert.NotNull(GadgetsBatchTwoCatalog.TetherLauncher.TetherAnchor);
        TetherAnchorDefinition anchor = GadgetsBatchTwoCatalog.TetherLauncher.TetherAnchor;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/BP_WItem_TetherAnchor", anchor.BlueprintPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/BP_WItem_TetherAnchor.BP_WItem_TetherAnchor_C", anchor.ClassPath);
        Assert.Equal(10.0, anchor.MaxHealth);
        Assert.True(anchor.FriendlyFire);
        Assert.Equal(1000.0, anchor.BreakLength);
        Assert.Equal(10.0, anchor.TimeToLiveSeconds);
        Assert.Equal(2.0, anchor.Springiness);
        Assert.Equal(17.0, anchor.HealthLossPerMetre);
        Assert.Equal(-6.0, anchor.EndACharacterSurfaceOffset);
        Assert.Equal(-10.0, anchor.EndBCharacterSurfaceOffset);
        Assert.Null(anchor.DefaultObjectDecoded);
    }

    [Fact]
    public void GrapplingHook_matches_extracted_values()
    {
        GadgetBatchTwoEntry item = GadgetsBatchTwoCatalog.GrapplingHook;
        Assert.Equal("GrapplingHook", item.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.GrapplingHook", item.DialogueObjectTag);
        Assert.Equal(5.0, item.Weight);
        Assert.Equal(2, item.Purpose);
        Assert.Equal(0.35, item.EquipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeToItemsSeconds);
        Assert.Equal(0.02, item.DurabilityConsumedOnUse);
        Assert.Null(item.EnablesZoom);
        Assert.Null(item.EnablesPrediction);
        Assert.Equal("Online.Release.2.0", item.ReleaseTag);
        Assert.Empty(item.DropTags);
        Assert.Equal(["UI.Crosshair.Snaphook"], item.DisplayTags);
        Assert.Equal(0.0, item.ActivationCost);
        Assert.Null(item.FailedAttemptActivationCostFraction);
        Assert.False(item.DestroyWhenConsumed);
        Assert.True(item.EnableChargeTimer);
        Assert.Equal(5.0, item.ChargeTimerDurationSeconds);
        Assert.Equal(0.425, item.BlockSprintAfterPrimaryUseDurationSeconds);
        Assert.Null(item.Effects);
        Assert.Empty(item.UndecodedEffectPaths);
        Assert.Null(item.TetherAnchor);
    }
}
