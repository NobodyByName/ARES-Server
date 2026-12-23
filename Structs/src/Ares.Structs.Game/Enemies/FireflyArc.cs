using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Firefly is: an armored flying drone with four shielded thrusters and a flamethrower.</summary>
public static class FireflyArc
{
    /// <summary>The Firefly.</summary>
    public static ArcClass Class { get; } = new(
        "firefly",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/C_EliteDrone_Flamethrower.C_EliteDrone_Flamethrower_C",
            "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/C_EliteDrone_Flamethrower.Default__C_EliteDrone_Flamethrower_C"),
        "DA_EnemyType_EliteDrone_Flamethrower",
        new ArcBlackboard(14, 20, 6, 4, 8, 0, 2, 1, 4,
        [
            new PendulumVariable(0, 0, 8, ArcDamageTable.DescriptorId, []),
            new PendulumVariable(1, 8, 5, ArcTurretAim.DescriptorId, []),
            new PendulumVariable(2, 13, 4, ArcDebrisList.DescriptorId, []),
            new PendulumVariable(3, 17, 1, 29, []),
            new PendulumVariable(4, 18, 1, ArcAiState.DescriptorId, []),
            new PendulumVariable(5, 19, 1, 25, []),
            new PendulumVariable(6, 20, 1, ArcTransform.DescriptorId, []),
            new PendulumVariable(7, 21, 1, 19, []),
            new PendulumVariable(8, 22, 1, ArcCombatRecord.DescriptorId, []),
        ]),
        ArcAttributeSets.OnePartSet,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal))
    {
        Flamethrower = new ArcFlamethrower(
            "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Capabilities/GA_EliteDrone_Flamethrower.GA_EliteDrone_Flamethrower_C",
            "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Capabilities/CSM_EliteDrone_Flamethrower.CSM_EliteDrone_Flamethrower_C",
            [
                new FlamePatternStates(new CapabilityStatePath([52, 47]), new TurretStates(
                    Windup: new CapabilityStatePath([52, 51]),
                    Ready: new CapabilityStatePath([52, 95]),
                    Shot: new CapabilityStatePath([52, 76]),
                    Wait: new CapabilityStatePath([52, 101]),
                    PatternEnd: new CapabilityStatePath([52, 94]),
                    Cooldown: new CapabilityStatePath([52, 8]),
                    Idle: new CapabilityStatePath([52, 44]),
                    Interrupted: new CapabilityStatePath([52, 83]))),

                // Its pattern end is the likeliest of its states. Its interrupted state is not known: cut short, it enters
                // the cool-down instead.
                new FlamePatternStates(new CapabilityStatePath([100, 69]), new TurretStates(
                    Windup: new CapabilityStatePath([100, 38]),
                    Ready: new CapabilityStatePath([100, 98]),
                    Shot: new CapabilityStatePath([100, 66]),
                    Wait: new CapabilityStatePath([100, 31]),
                    PatternEnd: new CapabilityStatePath([100, 84]),
                    Cooldown: new CapabilityStatePath([100, 42]),
                    Idle: new CapabilityStatePath([100, 92]),
                    Interrupted: new CapabilityStatePath([100, 42]))),
            ]),
    };
}

/// <summary>An ARC's flamethrower as clients know it.</summary>
/// <param name="AbilityClass">Class path of its ability, which the gameplay cue of its flame names.</param>
/// <param name="StateMachineClass">Class path of its state machine.</param>
/// <param name="Patterns">The states of each pattern its state machine can run, the shortest pattern first.</param>
public sealed record ArcFlamethrower(string AbilityClass, string StateMachineClass, IReadOnlyList<FlamePatternStates> Patterns)
{
    /// <summary>Whether its parts turn to the target by themselves; else the ARC turns to it.</summary>
    public bool AimsItsParts { get; init; } = true;
}

/// <summary>The states of one of a flamethrower's patterns.</summary>
/// <param name="Entry">The state it enters on the update after its start, before it winds up; null when it winds up right then.</param>
/// <param name="States">The states of its turret.</param>
public sealed record FlamePatternStates(CapabilityStatePath? Entry, TurretStates States)
{
    /// <summary>The state it enters when cut short in its pattern's end; null for the cool-down.</summary>
    public CapabilityStatePath? EndInterrupted { get; init; }
}
