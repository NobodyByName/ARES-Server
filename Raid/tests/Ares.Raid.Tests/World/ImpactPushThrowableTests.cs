using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted Snowball, VolcanicRock, CrashPad, and InflatableCrashPad definitions.</summary>
public sealed class ImpactPushThrowableTests
{
    [Fact]
    public void Catalog_contains_only_the_three_extracted_throwables()
    {
        Assert.Equal(3, ImpactPushThrowableCatalog.All.Count);
        Assert.True(ImpactPushThrowableCatalog.TryGet("DA_Item_Snowball", out ImpactPushThrowableDefinition? snowball));
        Assert.True(ImpactPushThrowableCatalog.TryGet("DA_Item_Throwable_VolcanicRock", out ImpactPushThrowableDefinition? volcanicRock));
        Assert.True(ImpactPushThrowableCatalog.TryGet("DA_Item_CrashPad", out ImpactPushThrowableDefinition? crashPad));
        Assert.False(ImpactPushThrowableCatalog.TryGet("DA_Item_Unknown", out _));

        Assert.NotNull(snowball);
        Assert.NotNull(volcanicRock);
        Assert.NotNull(crashPad);
    }

    [Fact]
    public void Snowball_matches_extracted_properties_and_inherited_base_defaults()
    {
        ImpactPushThrowableDefinition def = ImpactPushThrowableCatalog.Snowball;
        Assert.Equal("DA_Item_Snowball", def.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Throwable/Snowball/BP_WItem_Snowball", def.WorldItemPath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/Snowball/BP_Item_Snowball", def.ItemClassPath);
        Assert.Equal(ImpactPushThrowableCatalog.SimpleThrowableBasePath, def.SuperClassPath);
        Assert.Null(def.MaxBounces);
        Assert.Null(def.MaxChance);
        Assert.Null(def.MaxLaunchVelocity);
        Assert.Null(def.WorldItemToSpawn);
        Assert.Null(def.SpawnedPad);

        Assert.Equal("OnImpact", def.Damage.ActivationTriggerName);
        Assert.True(def.Damage.CanDamageInstigator);
        Assert.Equal("/Game/Pioneer/Items/Throwable/Snowball/GETT_Snowball.GETT_Snowball_C", def.Damage.TargetTypePath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/Snowball/GE_Init_Snowball.GE_Init_Snowball_C", def.Damage.AttributeInitEffectPath);

        Assert.Equal("OnImpact", def.RadialForce.ActivationTriggerName);
        Assert.Equal(1, def.RadialForce.ForceMagnitude);
        Assert.Equal(1, def.RadialForce.RadiusMagnitude);

        Assert.Equal("OnImpact", def.Noise.ActivationTriggerName);
        Assert.Equal("AI.Audio.Explosion.Small", def.Noise.SoundTag);

        ImpactThrowableTriggerStep onImpact = Assert.Single(def.ServerTriggers);
        Assert.Equal("OnImpact", onImpact.Name);
        Assert.Equal(1, onImpact.TriggerType);
        Assert.Equal(0, onImpact.DelaySeconds);
        Assert.False(onImpact.Repeatable);
        Assert.True(onImpact.DestroyItem);
    }

    [Fact]
    public void Volcanic_rock_matches_extracted_bounce_and_trigger_chain()
    {
        ImpactPushThrowableDefinition def = ImpactPushThrowableCatalog.VolcanicRock;
        Assert.Equal("DA_Item_Throwable_VolcanicRock", def.TechnicalName);
        Assert.Equal(ImpactPushThrowableCatalog.SimpleThrowableBasePath, def.SuperClassPath);
        Assert.Equal(2, def.MaxBounces);
        Assert.Null(def.MaxChance);
        Assert.Null(def.MaxLaunchVelocity);
        Assert.Null(def.WorldItemToSpawn);
        Assert.Null(def.SpawnedPad);

        Assert.Equal(3, def.ServerTriggers.Count);

        ImpactThrowableTriggerStep? onImpact = ImpactPushThrowableCatalog.FindTrigger(def, "OnImpact");
        Assert.NotNull(onImpact);
        Assert.True(onImpact.Repeatable);
        Assert.False(onImpact.DestroyItem);
        Assert.Equal(["OnFirstImpact"], onImpact.NextTriggers);

        ImpactThrowableTriggerStep? onFirstImpact = ImpactPushThrowableCatalog.FindTrigger(def, "OnFirstImpact");
        Assert.NotNull(onFirstImpact);
        Assert.False(onFirstImpact.Repeatable);
        Assert.False(onFirstImpact.DestroyItem);
        Assert.Empty(onFirstImpact.NextTriggers);

        ImpactThrowableTriggerStep? onDestroy = ImpactPushThrowableCatalog.FindTrigger(def, "OnDestroy");
        Assert.NotNull(onDestroy);
        Assert.False(onDestroy.Repeatable);
        Assert.True(onDestroy.DestroyItem);

        Assert.Equal("OnFirstImpact", def.Damage.ActivationTriggerName);
        Assert.True(def.Damage.CanDamageInstigator);
        Assert.Equal("/Game/Pioneer/Items/Throwable/VolcanicRock/GETT_Throwable_VolcanicRock.GETT_Throwable_VolcanicRock_C", def.Damage.TargetTypePath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/VolcanicRock/GE_Init_Throwable_VolcanicRock.GE_Init_Throwable_VolcanicRock_C", def.Damage.AttributeInitEffectPath);

        Assert.Equal("AI.Audio.SoundTrap.Loud", def.Noise.SoundTag);
        Assert.Equal("OnFirstImpact", def.RadialForce.ActivationTriggerName);
        Assert.Equal(1, def.RadialForce.ForceMagnitude);
        Assert.Null(def.RadialForce.RadiusMagnitude);
    }

    [Fact]
    public void Crash_pad_and_inflatable_crash_pad_match_extracted_properties()
    {
        Assert.Equal("DA_Item_CrashPad", ImpactPushThrowableCatalog.CrashPad.TechnicalName);
        Assert.Equal("/Script/Angelscript.CrashPadGrenadeWorldItem", ImpactPushThrowableCatalog.CrashPad.SuperClassPath);
        Assert.Equal(1000, ImpactPushThrowableCatalog.CrashPad.MaxChance);
        Assert.Equal(2160, ImpactPushThrowableCatalog.CrashPad.MaxLaunchVelocity);
        Assert.Equal("/Game/Pioneer/Items/Throwable/CrashPad/BP_WItem_InflatableCrashPad.BP_WItem_InflatableCrashPad_C", ImpactPushThrowableCatalog.CrashPad.WorldItemToSpawn);
        Assert.Null(ImpactPushThrowableCatalog.CrashPad.MaxBounces);

        ImpactThrowableTriggerStep onImpact = Assert.Single(ImpactPushThrowableCatalog.CrashPad.ServerTriggers);
        Assert.Equal("OnImpact", onImpact.Name);
        Assert.False(onImpact.Repeatable);
        Assert.False(onImpact.DestroyItem);

        Assert.Equal("OnImpact", ImpactPushThrowableCatalog.CrashPad.Damage.ActivationTriggerName);
        Assert.True(ImpactPushThrowableCatalog.CrashPad.Damage.CanDamageInstigator);
        Assert.Null(ImpactPushThrowableCatalog.CrashPad.Damage.TargetTypePath);
        Assert.Null(ImpactPushThrowableCatalog.CrashPad.Damage.AttributeInitEffectPath);

        Assert.Equal("OnImpact", ImpactPushThrowableCatalog.CrashPad.Noise.ActivationTriggerName);
        Assert.Equal("AI.Audio.Explosion.Small", ImpactPushThrowableCatalog.CrashPad.Noise.SoundTag);

        Assert.Equal("OnImpact", ImpactPushThrowableCatalog.CrashPad.RadialForce.ActivationTriggerName);
        Assert.Equal(1, ImpactPushThrowableCatalog.CrashPad.RadialForce.ForceMagnitude);
        Assert.Null(ImpactPushThrowableCatalog.CrashPad.RadialForce.RadiusMagnitude);

        InflatableCrashPadDefinition? pad = ImpactPushThrowableCatalog.CrashPad.SpawnedPad;
        Assert.NotNull(pad);
        Assert.Equal("/Game/Pioneer/Items/Throwable/CrashPad/BP_WItem_InflatableCrashPad", pad.BlueprintPath);
        Assert.Equal("/Script/Angelscript.InflatableCrashPad", pad.SuperClassPath);
        Assert.Equal(6, pad.DitherOutTimeBeforeRemoval);
        Assert.True(pad.UseUpVectorAsNormalIfNotSet);
    }

    [Fact]
    public void Find_trigger_returns_null_for_missing_trigger()
    {
        Assert.Null(ImpactPushThrowableCatalog.FindTrigger(ImpactPushThrowableCatalog.CrashPad, "MissingTrigger"));
    }
}
