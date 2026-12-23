namespace Ares.Structs.Game.Enemies;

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
