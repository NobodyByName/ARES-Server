using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>The Queen's <c>SmartObjectShockwave</c> shakes off players standing on top of her.</summary>
public sealed class QueenShakeOffTests
{
    private const double RiderHeight = 700;

    [Fact]
    public void Queen_registers_smart_object_shockwave_as_shake_off()
    {
        Assert.Contains(QueenArc.Class.Shockwaves, static ability => ability.CapabilityId == QueenArc.SmartObjectShockwaveCapabilityId);
        ArcShockwaveProfile shakeOff = Assert.Single(TestGameData.Arc(QueenArc.Class).Profile.Shockwaves, static profile => profile.CapabilityId == QueenArc.SmartObjectShockwaveCapabilityId);
        Assert.True(shakeOff.ShakeOff);
        Assert.True(shakeOff.MaxDistance > 0);
        Assert.True(shakeOff.AgainSeconds > 0);
    }

    [Fact]
    public void A_player_standing_on_the_queen_triggers_the_shake_off_shockwave()
    {
        WalkerYard yard = new(QueenArc.Class, shutIn: false);
        Vector3D at = yard.Pose.Location;
        yard.Players.Add(Rider(new Vector3D(at.X, at.Y, at.Z + RiderHeight), PlayerStateStatus.Alive));

        yard.Until(() => yard.Started().Contains(QueenArc.SmartObjectShockwaveCapabilityId), 10);

        Assert.Contains(QueenArc.SmartObjectShockwaveCapabilityId, yard.Started());
        yard.Until(() => yard.Arcs.DamageEvents.Any(static entry => entry.Name == ArcShockwavesAndJumps.ShockwaveEventName), 6);
        Assert.Contains(yard.Blasts, static blast => blast.Player.Target == WalkerYard.Target);
    }

    [Fact]
    public void A_downed_player_on_top_also_triggers_the_shake_off_shockwave()
    {
        WalkerYard yard = new(QueenArc.Class, shutIn: false);
        Vector3D at = yard.Pose.Location;
        yard.Players.Add(Rider(new Vector3D(at.X, at.Y, at.Z + RiderHeight), PlayerStateStatus.Dbno));

        yard.Until(() => yard.Started().Contains(QueenArc.SmartObjectShockwaveCapabilityId), 10);

        Assert.Contains(QueenArc.SmartObjectShockwaveCapabilityId, yard.Started());
    }

    [Fact]
    public void A_player_on_top_outside_body_radius_does_not_trigger_the_shake_off_shockwave()
    {
        WalkerYard yard = new(QueenArc.Class, shutIn: false);
        Vector3D at = yard.Pose.Location;
        yard.Players.Add(Rider(new Vector3D(at.X + 3000, at.Y, at.Z + RiderHeight), PlayerStateStatus.Alive));

        yard.Run(6);

        Assert.DoesNotContain(QueenArc.SmartObjectShockwaveCapabilityId, yard.Started());
    }

    [Fact]
    public void Shake_off_respects_its_again_seconds_cooldown()
    {
        WalkerYard yard = new(QueenArc.Class, shutIn: false);
        Vector3D at = yard.Pose.Location;
        yard.Players.Add(Rider(new Vector3D(at.X, at.Y, at.Z + RiderHeight), PlayerStateStatus.Alive));

        yard.Until(() => yard.Arcs.DamageEvents.Any(static entry => entry.Name == ArcShockwavesAndJumps.ShockwaveEventName), 10);
        int afterFirst = yard.Started().Count(static id => id == QueenArc.SmartObjectShockwaveCapabilityId);
        Assert.Equal(1, afterFirst);

        yard.Run(6);

        Assert.Equal(1, yard.Started().Count(static id => id == QueenArc.SmartObjectShockwaveCapabilityId));
    }

    private static ArcSensedPlayer Rider(Vector3D location, PlayerStateStatus status) =>
        new(WalkerYard.Target, location, default, status == PlayerStateStatus.Dbno ? CharacterStance.Dbno : CharacterStance.Stand, false, LocoMode.Still, null)
        {
            Status = status,
        };
}
