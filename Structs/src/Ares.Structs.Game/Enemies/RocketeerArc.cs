using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Rocketeer is: a heavy, armored flying drone with four thrusters and a launcher that fires one missile at a time.</summary>
public static class RocketeerArc
{
    /// <summary>Slot of its animations (<see cref="ArcAnimations"/>).</summary>
    public const int AnimationsSlot = 8;

    /// <summary>How many animations it has.</summary>
    public const int AnimationCount = 3;

    /// <summary>
    /// The Rocketeer. It has more parts than the damage table of a small ARC holds, so its table is the larger one
    /// (<see cref="ArcDamageTable.LargeDescriptorId"/>) and its parts fill a second part set. It has no
    /// <see cref="ArcBlackboard.CombatRecordSlot"/> (-1): the variable other ARCs keep it in holds its three animations.
    /// </summary>
    public static ArcClass Class { get; } = new(
        "rocketeer",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/C_HeavyDrone_Missile.C_HeavyDrone_Missile_C",
            "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/C_HeavyDrone_Missile.Default__C_HeavyDrone_Missile_C"),
        "DA_EnemyType_HeavyDroneMissile",
        new ArcBlackboard(14, 20, 6, 4, -1, 0, 2, 1, 4,
        [
            new PendulumVariable(0, 0, 16, ArcDamageTable.LargeDescriptorId, []),
            new PendulumVariable(1, 16, 5, ArcTurretAim.DescriptorId, []),
            new PendulumVariable(2, 21, 4, ArcDebrisList.DescriptorId, []),
            new PendulumVariable(3, 25, 1, 32, []),
            new PendulumVariable(4, 26, 1, ArcAiState.DescriptorId, []),
            new PendulumVariable(5, 27, 1, 25, []),
            new PendulumVariable(6, 28, 1, ArcTransform.DescriptorId, []),
            new PendulumVariable(7, 29, 1, ArcExplosions.DescriptorId, []),
            new PendulumVariable(AnimationsSlot, 30, 1, ArcAnimations.DescriptorId, ArcAnimations.Unplayed(AnimationCount).Values()),
            new PendulumVariable(9, 31, 1, 33, []),
        ]),
        ArcAttributeSets.TwoPartSets,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal) { [RocketeerLauncher.StateMachineClass] = RocketeerLauncher.States });
}

/// <summary>The Rocketeer's missile launcher: its capability and its state machine.</summary>
public static class RocketeerLauncher
{
    /// <summary>The launcher's capability id.</summary>
    public const byte CapabilityId = 0;

    /// <summary>Class path of its state machine.</summary>
    public const string StateMachineClass =
        "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/Capabilities/CSM_HeavyDroneMissile_Prefire.CSM_HeavyDroneMissile_Prefire_C";

    /// <summary>
    /// The states of its state machine. Its own interrupted state is not known: a shot cut short enters the cool-down, which
    /// ends the wind-up on the client all the same.
    /// </summary>
    public static TurretStates States { get; } = new(
        Windup: new CapabilityStatePath([40, 144]),
        Ready: new CapabilityStatePath([40, 150]),
        Shot: new CapabilityStatePath([40, 196]),
        Wait: new CapabilityStatePath([40, 59]),
        PatternEnd: new CapabilityStatePath([40, 210]),
        Cooldown: new CapabilityStatePath([40, 75]),
        Idle: new CapabilityStatePath([40, 214]),
        Interrupted: new CapabilityStatePath([40, 75]));
}
