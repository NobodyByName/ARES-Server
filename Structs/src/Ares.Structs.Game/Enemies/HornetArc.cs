using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Hornet is: an armored flying drone with four thrusters and a taser that fires one slow bolt at a time.</summary>
public static class HornetArc
{
    /// <summary>The Hornet.</summary>
    public static ArcClass Class { get; } = new(
        "hornet",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/EliteDrone/Hornet/C_LightDrone_Elite.C_LightDrone_Elite_C",
            "/Game/Pioneer/Enemies/EliteDrone/Hornet/C_LightDrone_Elite.Default__C_LightDrone_Elite_C"),
        "DA_EnemyType_LightDroneElite",
        new ArcBlackboard(14, 20, 7, 4, 8, 0, 2, 1, 4,
        [
            new PendulumVariable(0, 0, 8, ArcDamageTable.DescriptorId, []),
            new PendulumVariable(1, 8, 5, ArcTurretAim.DescriptorId, []),
            new PendulumVariable(2, 13, 4, ArcDebrisList.DescriptorId, []),
            new PendulumVariable(3, 17, 1, 29, []),
            new PendulumVariable(4, 18, 1, ArcAiState.DescriptorId, []),
            new PendulumVariable(5, 19, 1, 25, []),
            new PendulumVariable(6, 20, 1, 19, []),
            new PendulumVariable(7, 21, 1, ArcTransform.DescriptorId, []),
            new PendulumVariable(8, 22, 1, ArcCombatRecord.DescriptorId, []),
        ]),
        ArcAttributeSets.OnePartSet,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal) { [HornetTaser.StateMachineClass] = HornetTaser.States })
    {
        TurretAimKind = 2,
    };
}

/// <summary>The Hornet's taser: its capability and its state machine.</summary>
public static class HornetTaser
{
    /// <summary>The taser's capability id.</summary>
    public const byte CapabilityId = 0;

    /// <summary>Class path of its state machine.</summary>
    public const string StateMachineClass = "/Game/Pioneer/Enemies/EliteDrone/Hornet/Behavior/CSM_EliteDroneTaser.CSM_EliteDroneTaser_C";

    /// <summary>
    /// The states of its state machine. Its own interrupted state is not known: a shot cut short enters the cool-down, which
    /// ends the wind-up on the client all the same.
    /// </summary>
    public static TurretStates States { get; } = new(
        Windup: new CapabilityStatePath([40, 20]),
        Ready: new CapabilityStatePath([40, 72]),
        Shot: new CapabilityStatePath([40, 50]),
        Wait: new CapabilityStatePath([40, 23]),
        PatternEnd: new CapabilityStatePath([40, 21]),
        Cooldown: new CapabilityStatePath([40, 62]),
        Idle: new CapabilityStatePath([40, 65]),
        Interrupted: new CapabilityStatePath([40, 62]));
}
