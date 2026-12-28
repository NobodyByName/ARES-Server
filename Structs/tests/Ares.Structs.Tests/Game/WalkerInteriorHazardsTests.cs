using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the extracted fallen Emperor (<c>LI_Walker_01_Int_04</c>) hazard definitions and that native-only fields remain null.</summary>
public sealed class WalkerInteriorHazardsTests
{
    [Fact]
    public void Laser_matches_verified_damage_curves_blocker_and_leaves_native_fields_null()
    {
        WalkerLaserDefinition laser = WalkerInteriorHazards.Laser;
        Assert.Equal(WalkerInteriorClasses.LaserClass, laser.NativeClass);
        Assert.Equal(WalkerInteriorClasses.Lasers, laser.Blueprints);
        Assert.Equal(5.0, laser.DamagePerBeam);
        Assert.Same(WalkerInteriorHazards.Burning, laser.BurnEffect);

        Assert.True(laser.SweepCurve.IsCubic);
        Assert.Equal(3, laser.SweepCurve.Keys.Length);
        Assert.Equal(new WalkerCurveKey(0.0, 0.0, 0.0, 0.0), laser.SweepCurve.Keys[0]);
        Assert.Equal(new WalkerCurveKey(3.0, 580.0, 0.0, 0.0), laser.SweepCurve.Keys[1]);
        Assert.Equal(new WalkerCurveKey(8.0, 0.0, 0.0, 0.0), laser.SweepCurve.Keys[2]);

        Assert.False(laser.RotationCurve.IsCubic);
        Assert.Equal(2, laser.RotationCurve.Keys.Length);
        Assert.Equal(new WalkerCurveKey(25.0, 360.0, 0.0, 0.0), laser.RotationCurve.Keys[1]);

        Assert.Equal(new Vector3D(160.0, 60.0, 60.0), laser.Blocker.BoxExtentCm);
        Assert.Null(laser.BeamSoundFadeSeconds);
        Assert.Null(laser.BeamSoundStartOffsetMax);
        Assert.Null(laser.ClipBeamsAgainstStaticGeometry);
        Assert.Null(laser.OnlyDesignatedBlockersClip);
        Assert.Null(laser.BeamClipUpdateInterval);
        Assert.Null(laser.BeamClipLengthTolerance);
        Assert.Null(laser.BeamEmitterAtPositiveAxisEnd);
    }

    [Fact]
    public void Compactor_matches_verified_activation_offsets_curve_and_volumes()
    {
        WalkerCompactorDefinition compactor = WalkerInteriorHazards.Compactor;
        Assert.Equal(WalkerInteriorClasses.CompactorClass, compactor.NativeClass);
        Assert.Equal(WalkerInteriorClasses.Compactors, compactor.Blueprints);
        Assert.Equal(3.0, compactor.KillboxCompactorActivationOffsetSeconds);
        Assert.Equal(5.5, compactor.KillboxMachineryActivationOffsetSeconds);
        Assert.Null(compactor.PauseTimeSeconds);

        Assert.True(compactor.TravelCurve.IsCubic);
        Assert.Equal(2, compactor.TravelCurve.Keys.Length);
        Assert.Equal(30.0, compactor.TravelCurve.Keys[1].Time);
        Assert.Equal(945.0, compactor.TravelCurve.Keys[1].Value);

        Assert.Equal(new Vector3D(100.0, 3060.0, 700.0), compactor.Volumes01.KillboxCompactorExtentCm);
        Assert.Equal(150.0, compactor.Volumes01.KillboxMachineryExtentXCm);
        Assert.Equal(2320.0, compactor.Volumes01.KillboxMachineryExtentYCm);
        Assert.Equal(100.0, compactor.Volumes01.KillboxMachineryExtentZCm);
        Assert.Equal(950.0, compactor.Volumes01.TriggerboxExtentXCm);
        Assert.Equal(3100.0, compactor.Volumes01.TriggerboxExtentYCm);

        Assert.Equal(new Vector3D(150.0, 3060.0, 150.0), compactor.Volumes02.KillboxCompactorExtentCm);
        Assert.Equal(296.131, compactor.Volumes02.KillboxMachineryExtentXCm);
        Assert.Equal(2320.0, compactor.Volumes02.KillboxMachineryExtentYCm);
        Assert.Null(compactor.Volumes02.KillboxMachineryExtentZCm);
    }

    [Fact]
    public void Electrofield_matches_verified_curves_volumes_and_leaves_native_fields_null()
    {
        WalkerElectrofieldDefinition field = WalkerInteriorHazards.Electrofield;
        Assert.Equal(WalkerInteriorClasses.ElectrofieldClass, field.NativeClass);
        Assert.Equal(WalkerInteriorClasses.Electrofields[0], field.Blueprint);
        Assert.Same(WalkerInteriorHazards.CollectorStun, field.StunEffect);
        Assert.Same(WalkerInteriorHazards.CollectorBurn01, field.BurnEffect);

        Assert.False(field.FastRotationCurve.IsCubic);
        Assert.Equal(new WalkerCurveKey(2.0, 360.0, 0.0, 0.0), field.FastRotationCurve.Keys[1]);

        Assert.True(field.SlowRotationCurve.IsCubic);
        Assert.Equal(12.0, field.SlowRotationCurve.Keys[1].Time);
        Assert.Equal(360.0, field.SlowRotationCurve.Keys[1].Value);

        Assert.Equal(new Vector3D(1400.0, 700.0, 600.0), field.BlockerDimensionsCm);
        Assert.Equal(3000.0, field.TriggerHalfHeightCm);
        Assert.Equal(950.0, field.TriggerRadiusCm);
        Assert.Equal(2050.0, field.TriggerRelativeLocationZCm);

        Assert.Null(field.WalkableCollisionProfile);
        Assert.Null(field.SpinSymmetryFoldCount);
        Assert.Null(field.SpinStartSeconds);
        Assert.Null(field.WindDownStartSeconds);
    }

    [Fact]
    public void Paired_gameplay_effects_and_piston_curve_match_extracted_values()
    {
        Assert.Equal((1.0, 0.1, 0.5), (WalkerInteriorHazards.CollectorBurn01.DurationSeconds, WalkerInteriorHazards.CollectorBurn01.PeriodSeconds, WalkerInteriorHazards.CollectorBurn01.ModifierMagnitude));
        Assert.Equal((1.5, 0.1, 1.125), (WalkerInteriorHazards.Burning.DurationSeconds, WalkerInteriorHazards.Burning.PeriodSeconds, WalkerInteriorHazards.Burning.ModifierMagnitude));
        Assert.Equal((2.0, 0.1), (WalkerInteriorHazards.CollectorStun.DurationSeconds, WalkerInteriorHazards.CollectorStun.PeriodSeconds));
        Assert.Equal(13, WalkerInteriorHazards.CollectorStun.GrantedTags.Length);
        Assert.Equal(2, WalkerInteriorHazards.CollectorStun.ImmunityTags.Length);
        Assert.Contains("Status.Electrified", WalkerInteriorHazards.CollectorStun.GrantedTags);
        Assert.Contains("Status.Immunity.DirectStun", WalkerInteriorHazards.CollectorStun.ImmunityTags);
        Assert.Equal(60.0, WalkerInteriorHazards.WalkerPayloadExplosive.DamageMagnitude);
        Assert.Null(WalkerInteriorHazards.WalkerPayloadExplosive.DurationSeconds);

        Assert.True(WalkerInteriorHazards.PistonCurve.IsCubic);
        Assert.Equal(8.0, WalkerInteriorHazards.PistonCurve.Keys[1].Time);
        Assert.Equal(-1800.0, WalkerInteriorHazards.PistonCurve.Keys[1].Value);
    }
}
