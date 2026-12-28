using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the six extracted deployable/trap definitions.</summary>
public sealed class DeployableBatchOneTests
{
    [Fact]
    public void Catalog_contains_only_the_six_extracted_deployables()
    {
        Assert.Equal(6, DeployableBatchOneCatalog.All.Count);
        Assert.True(DeployableBatchOneCatalog.TryGet("DA_Item_DeployableBarricade", out DeployableBatchOneDefinition? barricade));
        Assert.True(DeployableBatchOneCatalog.TryGet("DA_Item_DoorBlocker", out DeployableBatchOneDefinition? blocker));
        Assert.True(DeployableBatchOneCatalog.TryGet("DA_Item_Deployable_RemoteFlareTrap", out DeployableBatchOneDefinition? flare));
        Assert.True(DeployableBatchOneCatalog.TryGet("DA_Item_Deployable_SoundTrap", out DeployableBatchOneDefinition? soundTrap));
        Assert.True(DeployableBatchOneCatalog.TryGet("DA_Item_TimedMine_Explosive", out DeployableBatchOneDefinition? deadline));
        Assert.True(DeployableBatchOneCatalog.TryGet("DA_Item_WhiteFlag", out DeployableBatchOneDefinition? whiteFlag));
        Assert.False(DeployableBatchOneCatalog.TryGet("DA_Item_Unknown", out _));

        Assert.NotNull(barricade);
        Assert.NotNull(blocker);
        Assert.NotNull(flare);
        Assert.NotNull(soundTrap);
        Assert.NotNull(deadline);
        Assert.NotNull(whiteFlag);
    }

    [Fact]
    public void Deployable_barricade_matches_extracted_properties()
    {
        DeployableBatchOneDefinition def = DeployableBatchOneCatalog.DeployableBarricade;
        Assert.Equal("DA_Item_DeployableBarricade", def.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_Item_DeployableBarricade.BP_Item_DeployableBarricade_C", def.ItemClassPath);
        Assert.Equal("/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_ItemActor_DeployableBarricade.BP_ItemActor_DeployableBarricade_C", def.ItemActorClassPath);
        Assert.Equal("Online.Release.Base", def.ReleaseTag);
        Assert.Equal(0.4, def.Weight);
        Assert.Equal(0.25, def.EquipTimeSeconds);
        Assert.Equal(0.3, def.UnequipTimeSeconds);
        Assert.Equal(0.25, def.ReEquipTimeSeconds);
        Assert.True(def.ConsumedOnUse);
        Assert.Equal(3, def.MaxStackCount);
        Assert.Null(def.SecondaryUsableWhileConsumed);
        Assert.Equal(500, def.DeployRange);
        Assert.Equal(1, def.DeploymentTimeSeconds);
        Assert.Null(def.ChargeTimerDurationSeconds);
        Assert.True(def.UsePreviewMesh);
        Assert.True(def.WalkOnPrimaryUse);
        Assert.Equal(0.5, def.DamagedMeshThreshold);
        Assert.Null(def.InteractionPromptKey);

        Assert.NotNull(def.Health);
        Assert.Equal(500, def.Health.MaxHealth);
        Assert.True(def.Health.FriendlyFire);
        Assert.Null(def.Damage);
        Assert.Null(def.RadialForce);
        Assert.Null(def.InitEffect);

        Assert.NotNull(def.ServerTriggers);
        Assert.Equal(3, def.ServerTriggers.Count);
        DeployableTriggerStep onHealth = def.ServerTriggers[0];
        Assert.Equal("OnHealthDepleted", onHealth.Name);
        Assert.Equal(3, onHealth.TriggerType);
        Assert.Equal(0, onHealth.DelaySeconds);
        Assert.False(onHealth.DestroyItem);
        Assert.Equal(["WorldItem.Status.Dead"], onHealth.RequiredTags);
        Assert.Empty(onHealth.TagsToAdd);
        Assert.Equal(["OnDestroy"], onHealth.NextTriggers);
    }

    [Fact]
    public void Door_blocker_matches_extracted_properties_and_leaves_absent_fields_null()
    {
        DeployableBatchOneDefinition def = DeployableBatchOneCatalog.DoorBlocker;
        Assert.Equal("DA_Item_DoorBlocker", def.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Deployables/DoorBlocker/BP_Item_DoorBlocker.BP_Item_DoorBlocker_C", def.ItemClassPath);
        Assert.Equal("/Game/Pioneer/Items/Deployables/DoorBlocker/BP_ItemActor_DoorBlocker.BP_ItemActor_DoorBlocker_C", def.ItemActorClassPath);
        Assert.Equal("Online.Release.Base", def.ReleaseTag);
        Assert.Equal(0.2, def.Weight);
        Assert.Equal(3, def.MaxStackCount);
        Assert.Null(def.DeployRange);
        Assert.Null(def.Health);
        Assert.Null(def.ServerTriggers);
    }

    [Fact]
    public void Remote_flare_trap_matches_extracted_properties()
    {
        DeployableBatchOneDefinition def = DeployableBatchOneCatalog.RemoteFlareTrap;
        Assert.Equal("DA_Item_Deployable_RemoteFlareTrap", def.TechnicalName);
        Assert.Equal(0.2, def.Weight);
        Assert.Equal(3, def.MaxStackCount);
        Assert.True(def.SecondaryUsableWhileConsumed);
        Assert.Equal(400, def.DeployRange);
        Assert.True(def.WalkOnPrimaryUse);

        Assert.NotNull(def.Health);
        Assert.Equal(15, def.Health.MaxHealth);
        Assert.Null(def.Health.FriendlyFire);

        Assert.NotNull(def.ServerTriggers);
        Assert.Equal(6, def.ServerTriggers.Count);
        DeployableTriggerStep disarmed = def.ServerTriggers[5];
        Assert.Equal("OnDisarmed", disarmed.Name);
        Assert.Equal(["WorldItem.Status.Disarmed"], disarmed.TagsToAdd);
    }

    [Fact]
    public void Sound_trap_matches_extracted_properties()
    {
        DeployableBatchOneDefinition def = DeployableBatchOneCatalog.SoundTrap;
        Assert.Equal("DA_Item_Deployable_SoundTrap", def.TechnicalName);
        Assert.Equal(0.3, def.Weight);
        Assert.Equal(3, def.MaxStackCount);
        Assert.Equal("ID_INTERACTION_DISARM", def.InteractionPromptKey);
        Assert.Null(def.DeployRange);
        Assert.Null(def.Health);
    }

    [Fact]
    public void Timed_mine_explosive_matches_extracted_properties_and_init_effect()
    {
        DeployableBatchOneDefinition def = DeployableBatchOneCatalog.TimedMineExplosive;
        Assert.Equal("DA_Item_TimedMine_Explosive", def.TechnicalName);
        Assert.Equal("Online.Release.1.2", def.ReleaseTag);
        Assert.Equal(1, def.Weight);
        Assert.Null(def.MaxStackCount);
        Assert.Equal(300, def.DeployRange);
        Assert.Equal(2, def.DeploymentTimeSeconds);
        Assert.Equal(2, def.ChargeTimerDurationSeconds);
        Assert.True(def.UsePreviewMesh);

        Assert.NotNull(def.Damage);
        Assert.Equal("Detonate_Server", def.Damage.ActivationTriggerName);
        Assert.True(def.Damage.CanDamageInstigator);

        Assert.NotNull(def.RadialForce);
        Assert.Equal("Detonate_Server", def.RadialForce.ActivationTriggerName);
        Assert.Equal(4, def.RadialForce.ForceMagnitude);
        Assert.Equal(4, def.RadialForce.RadiusMagnitude);

        Assert.NotNull(def.InitEffect);
        Assert.Equal("Instant", def.InitEffect.DurationPolicy);
        Assert.Equal("ExplosiveDamage", def.InitEffect.Attribute);
        Assert.Equal("Override", def.InitEffect.Operation);
        Assert.Equal("ScalableFloat", def.InitEffect.MagnitudeKind);
        Assert.Equal(1000, def.InitEffect.Coefficient);
        Assert.False(def.InitEffect.IsPeriodic);
    }

    [Fact]
    public void White_flag_matches_extracted_properties()
    {
        DeployableBatchOneDefinition def = DeployableBatchOneCatalog.WhiteFlag;
        Assert.Equal("DA_Item_WhiteFlag", def.TechnicalName);
        Assert.Equal("Online.Release.1.26", def.ReleaseTag);
        Assert.Equal(0.2, def.Weight);
        Assert.Equal(5, def.MaxStackCount);
        Assert.Equal(400, def.DeployRange);
        Assert.True(def.WalkOnPrimaryUse);
        Assert.Null(def.Health);
        Assert.Null(def.InitEffect);
    }
}
