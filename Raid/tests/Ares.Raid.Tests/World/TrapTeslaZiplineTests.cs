using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted Tesla Coil, LaserTrap variants, and Zipline definitions.</summary>
public sealed class TrapTeslaZiplineTests
{
    [Fact]
    public void Catalog_contains_only_the_six_expected_definitions()
    {
        Assert.Equal(6, TrapTeslaZiplineCatalog.All.Count);
        Assert.True(TrapTeslaZiplineCatalog.TryGet("DA_Item_EmitterTrap_TeslaCoil", out TrapTeslaZiplineDefinition? tesla));
        Assert.True(TrapTeslaZiplineCatalog.TryGet("DA_Item_LaserTrap_DoTGrenade", out TrapTeslaZiplineDefinition? dot));
        Assert.True(TrapTeslaZiplineCatalog.TryGet("DA_Item_LaserTrap_SmokeGrenade", out TrapTeslaZiplineDefinition? smoke));
        Assert.True(TrapTeslaZiplineCatalog.TryGet("DA_Item_LaserTrap_StaminaDoT", out TrapTeslaZiplineDefinition? gas));
        Assert.True(TrapTeslaZiplineCatalog.TryGet("DA_Item_LaserTrap_ThrowableDecoy", out TrapTeslaZiplineDefinition? decoy));
        Assert.True(TrapTeslaZiplineCatalog.TryGet("DA_Item_Zipline", out TrapTeslaZiplineDefinition? zipline));
        Assert.False(TrapTeslaZiplineCatalog.TryGet("DA_Item_DeployableBarricade", out _));
        Assert.False(TrapTeslaZiplineCatalog.TryGet("DA_Item_Deployable_SoundTrap", out _));
        Assert.False(TrapTeslaZiplineCatalog.TryGet("DA_Item_Deployable_RemoteFlareTrap", out _));

        Assert.NotNull(tesla);
        Assert.NotNull(dot);
        Assert.NotNull(smoke);
        Assert.NotNull(gas);
        Assert.NotNull(decoy);
        Assert.NotNull(zipline);
    }

    [Fact]
    public void Tesla_coil_matches_extracted_properties()
    {
        TrapTeslaZiplineDefinition def = TrapTeslaZiplineCatalog.TeslaCoil;
        Assert.Equal("DA_Item_EmitterTrap_TeslaCoil", def.TechnicalName);
        Assert.Equal("DialogueBucketParameter.Item.SurgeCoil", def.DialogueObjectTag);
        Assert.Equal("/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/BP_Item_EmitterTrap_TeslaCoil.BP_Item_EmitterTrap_TeslaCoil_C", def.ItemClassPath);
        Assert.Equal("/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/BP_ItemActor_EmitterTrap_TeslaCoil.BP_ItemActor_EmitterTrap_TeslaCoil_C", def.ItemActorClassPath);
        Assert.Equal("Online.Release.1.22", def.ReleaseTag);
        Assert.Equal(0.4, def.Weight);
        Assert.Equal(7, def.ItemCategory);
        Assert.Equal(4, def.Purpose);
        Assert.Equal(0.25, def.EquipTimeSeconds);
        Assert.Equal(0.3, def.UnequipTimeSeconds);
        Assert.Equal(0.25, def.ReEquipTimeSeconds);
        Assert.True(def.ConsumedOnUse);
        Assert.Equal(3, def.MaxStackCount);
        Assert.Equal("ID_INGAMEINTERACTIONS_DEPLOY", def.ContextActionKey);
        Assert.Equal(["Item.Drop.Type.Consumable.Deployable", "Item.Drop.Tier.High"], def.DropTags);
        Assert.Equal(["Quest.Groups.Items.Deployable.AllTrapsAndMines"], def.QuestTags);
        Assert.Null(def.OnUseEffectPath);

        Assert.Equal(300, def.DeployRange);
        Assert.Equal(1, def.DeploymentTimeSeconds);
        Assert.Equal(100, def.DeploymentLocationMaxDivergence);
        Assert.Null(def.ChargeTimerDurationSeconds);
        Assert.True(def.UsePreviewMesh);
        Assert.True(def.WalkOnPrimaryUse);
        Assert.Null(def.AllowAttachingGoOffables);

        Assert.Equal(3, def.ArmingTimeSeconds);
        Assert.Equal(0.5, def.EffectApplicationIntervalSeconds);
        Assert.True(def.ShouldTargetOwner);
        Assert.Equal(1, def.SelfDamagePerZap);
        Assert.Equal(50, def.ZapRadius);
        Assert.False(def.SelfDamageAffectedByOcclusion);
        Assert.True(def.CanDamageInstigator);

        Assert.NotNull(def.Placement);
        Assert.True(def.Placement.AlignToSurface);
        Assert.True(def.Placement.AlignForwardWithCamera);
        Assert.False(def.Placement.LevelSurfacesOnly);
        Assert.Equal(300, def.Placement.GroundTraceDistance);
        Assert.Equal(4, def.Placement.BlockedPlacementClasses.Count);

        Assert.NotNull(def.Health);
        Assert.Equal(40, def.Health.MaxHealth);
        Assert.True(def.Health.FriendlyFire);
        Assert.Null(def.SpawnOnTrigger);
        Assert.Null(def.ZiplineDeploy);

        Assert.NotNull(def.ServerTriggers);
        Assert.Equal(3, def.ServerTriggers.Count);
        DeployableTrapTriggerStep onHealth = def.ServerTriggers[0];
        Assert.Equal("OnHealthDepleted_Server", onHealth.Name);
        Assert.Equal(3, onHealth.TriggerType);
        Assert.Equal(0, onHealth.DelaySeconds);
        Assert.False(onHealth.DestroyItem);
        Assert.Equal(["WorldItem.Status.Dead"], onHealth.RequiredTags);
        Assert.Empty(onHealth.TagsToAdd);
        Assert.Equal(["DestroyActor_Server"], onHealth.NextTriggers);
        Assert.Equal(["WorldItem.Status.Disarmed"], def.ServerTriggers[2].TagsToAdd);
    }

    [Fact]
    public void Laser_trap_base_placement_matches_extracted_properties()
    {
        DeployablePlacementSpec placement = TrapTeslaZiplineCatalog.LaserTrapBasePlacement;
        Assert.True(placement.AlignToSurface);
        Assert.True(placement.AlignForwardWithCamera);
        Assert.False(placement.LevelSurfacesOnly);
        Assert.Null(placement.GroundTraceDistance);
        Assert.Equal(
            [
                "/Script/Angelscript.Pickup",
                "/Script/EmbarkCharacter.EmbarkCharacterBase",
                "/Script/Angelscript.CarryableBase",
                "/Script/Angelscript.LandedExtractor",
            ],
            placement.BlockedPlacementClasses);
    }

    [Fact]
    public void Laser_trap_variants_match_extracted_properties_and_leave_undecoded_fields_null()
    {
        TrapTeslaZiplineDefinition[] variants =
        [
            TrapTeslaZiplineCatalog.LaserTrapDoTGrenade,
            TrapTeslaZiplineCatalog.LaserTrapSmokeGrenade,
            TrapTeslaZiplineCatalog.LaserTrapStaminaDoT,
            TrapTeslaZiplineCatalog.LaserTrapThrowableDecoy,
        ];

        Assert.Equal("DialogueBucketParameter.Item.LaserTrapFire", variants[0].DialogueObjectTag);
        Assert.Equal(0.3, variants[0].Weight);
        Assert.Equal(["Quest.Groups.Items.Deployable.AllTrapsAndMines", "Quest.Groups.Items.FireDamageItems"], variants[0].QuestTags);

        Assert.Equal("DialogueBucketParameter.Item.LaserTrapSmoke", variants[1].DialogueObjectTag);
        Assert.Equal(0.3, variants[1].Weight);
        Assert.Equal(["Quest.Groups.Items.Deployable.AllTrapsAndMines"], variants[1].QuestTags);

        Assert.Equal("DialogueBucketParameter.Item.LaserTrapGas", variants[2].DialogueObjectTag);
        Assert.Equal(0.25, variants[2].Weight);
        Assert.Equal(["Quest.Groups.Items.Deployable.AllTrapsAndMines"], variants[2].QuestTags);

        Assert.Equal("DialogueBucketParameter.Item.LaserTrapLure", variants[3].DialogueObjectTag);
        Assert.Equal(0.25, variants[3].Weight);
        Assert.Equal(["Quest.Groups.Items.Deployable.LaserTrap.Decoy", "Quest.Groups.Items.Deployable.AllTrapsAndMines"], variants[3].QuestTags);

        foreach (TrapTeslaZiplineDefinition def in variants)
        {
            Assert.Equal("Online.Release.Base", def.ReleaseTag);
            Assert.Equal(7, def.ItemCategory);
            Assert.Equal(1, def.Purpose);
            Assert.Equal(3, def.MaxStackCount);
            Assert.Equal("ID_INGAMEINTERACTIONS_DEPLOY", def.ContextActionKey);
            Assert.Equal(["Item.Drop.Type.Consumable.Deployable"], def.DropTags);
            Assert.Equal(500, def.DeployRange);
            Assert.Equal(1, def.DeploymentTimeSeconds);
            Assert.Equal(100, def.DeploymentLocationMaxDivergence);
            Assert.True(def.UsePreviewMesh);
            Assert.False(def.AllowAttachingGoOffables);
            Assert.Same(TrapTeslaZiplineCatalog.LaserTrapBasePlacement, def.Placement);

            Assert.NotNull(def.Health);
            Assert.Equal(5, def.Health.MaxHealth);
            Assert.Null(def.Health.FriendlyFire);

            Assert.NotNull(def.SpawnOnTrigger);
            Assert.Equal("OnTriggered_Server", def.SpawnOnTrigger.ActivationTriggerName);
            Assert.Equal("Grenade", def.SpawnOnTrigger.PositionComponentName);
            Assert.True(def.SpawnOnTrigger.SpawnWithSimulatedPhysicsEnabled);

            Assert.Null(def.ArmingTimeSeconds);
            Assert.Null(def.ZapRadius);
            Assert.Null(def.ZiplineDeploy);
            Assert.Null(def.ServerTriggers);
        }
    }

    [Fact]
    public void Zipline_matches_extracted_properties_and_leaves_undecoded_fields_null()
    {
        TrapTeslaZiplineDefinition def = TrapTeslaZiplineCatalog.Zipline;
        Assert.Equal("DA_Item_Zipline", def.TechnicalName);
        Assert.Equal("DialogueBucketParameter.Item.Zipline", def.DialogueObjectTag);
        Assert.Equal("/Game/Pioneer/Items/Deployables/Zipline/BP_Item_Zipline.BP_Item_Zipline_C", def.ItemClassPath);
        Assert.Equal("/Game/Pioneer/Items/Deployables/Zipline/BP_ItemActor_Zipline.BP_ItemActor_Zipline_C", def.ItemActorClassPath);
        Assert.Equal("Online.Release.Base", def.ReleaseTag);
        Assert.Equal(0.4, def.Weight);
        Assert.Equal(7, def.ItemCategory);
        Assert.Equal(1, def.Purpose);
        Assert.Equal(0.25, def.EquipTimeSeconds);
        Assert.Equal(0.3, def.UnequipTimeSeconds);
        Assert.Equal(0.25, def.ReEquipTimeSeconds);
        Assert.True(def.ConsumedOnUse);
        Assert.Equal(3, def.MaxStackCount);
        Assert.Equal("ID_INGAMEINTERACTIONS_PLACE_FAR_ANCHOR", def.ContextActionKey);
        Assert.Equal(["Item.Drop.Type.Consumable.Deployable.Traversal", "Item.Drop.Tier.Mid"], def.DropTags);
        Assert.Null(def.QuestTags);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_ItemDeploymentMarker.DA_ItemDeploymentMarker", def.OnUseEffectPath);
        Assert.Equal(3, def.ChargeTimerDurationSeconds);

        Assert.NotNull(def.ZiplineDeploy);
        Assert.Equal(6000, def.ZiplineDeploy.MaxDistanceFromPlayerToPlace);
        Assert.Equal(500, def.ZiplineDeploy.MinDistance);
        Assert.Equal(6000, def.ZiplineDeploy.MaxDistance);
        Assert.True(def.ZiplineDeploy.ScaleOnEquip);
        Assert.Equal(0.3, def.ZiplineDeploy.StartScale);
        Assert.Equal(0.5, def.ZiplineDeploy.ScaleTimeHorizonSeconds);

        Assert.Null(def.DeployRange);
        Assert.Null(def.DeploymentTimeSeconds);
        Assert.Null(def.Placement);
        Assert.Null(def.Health);
        Assert.Null(def.SpawnOnTrigger);
        Assert.Null(def.ServerTriggers);
    }
}
