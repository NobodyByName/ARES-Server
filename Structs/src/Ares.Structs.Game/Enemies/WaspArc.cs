using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Wasp is: a light flying drone with four thrusters and a rifle.</summary>
public static class WaspArc
{
    /// <summary>The Wasp.</summary>
    public static ArcClass Class { get; } = new(
        "wasp",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/LightDrone/Wasp/C_LightDrone_02.C_LightDrone_02_C",
            "/Game/Pioneer/Enemies/LightDrone/Wasp/C_LightDrone_02.Default__C_LightDrone_02_C"),
        "DA_EnemyType_LightDrone_02",
        new ArcBlackboard(14, 20, 6, 4, 7, 0, 2, 1, 4,
        [
            new PendulumVariable(0, 0, 8, ArcDamageTable.DescriptorId, []),
            new PendulumVariable(1, 8, 5, ArcTurretAim.DescriptorId, []),
            new PendulumVariable(2, 13, 4, ArcDebrisList.DescriptorId, []),
            new PendulumVariable(3, 17, 1, 29, []),
            new PendulumVariable(4, 18, 1, ArcAiState.DescriptorId, []),
            new PendulumVariable(5, 19, 1, 25, []),
            new PendulumVariable(6, 20, 1, ArcTransform.DescriptorId, []),
            new PendulumVariable(7, 21, 1, ArcCombatRecord.DescriptorId, []),
            new PendulumVariable(8, 22, 1, 33, []),
        ]),
        ArcAttributeSets.OnePartSet,
        30000,
        new Dictionary<string, ProceduralTurretStates>(StringComparer.Ordinal) { [WaspRifle.StateMachineClass] = WaspRifle.States });
}

/// <summary>The Wasp's rifle: its capability and its state machine.</summary>
public static class WaspRifle
{
    /// <summary>The rifle's capability id.</summary>
    public const byte CapabilityId = 0;

    /// <summary>Class path of its state machine.</summary>
    public const string StateMachineClass = "/Game/Pioneer/Enemies/LightDrone/Wasp/CSM_LightDrone_02_Rifle.CSM_LightDrone_02_Rifle_C";

    /// <summary>The states of its state machine.</summary>
    public static ProceduralTurretStates States { get; } = new(
        Windup: new CapabilityStatePath([40, 48]),
        Ready: new CapabilityStatePath([40, 37]),
        Shot: new CapabilityStatePath([40, 22]),
        Wait: new CapabilityStatePath([40, 5]),
        PatternEnd: new CapabilityStatePath([40, 14]),
        Cooldown: new CapabilityStatePath([40, 17]),
        Idle: new CapabilityStatePath([40, 45]),
        Interrupted: new CapabilityStatePath([40, 19]));
}
