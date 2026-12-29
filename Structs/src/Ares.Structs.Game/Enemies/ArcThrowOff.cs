namespace Ares.Structs.Game.Enemies;

/// <summary>How an ARC throws players off who stand on it.</summary>
/// <param name="CapabilityId">The capability's id.</param>
/// <param name="PartId">The part it needs.</param>
public sealed record ArcThrowOff(byte CapabilityId, int PartId)
{
    /// <summary>The states of its state machine, numbered the same for every ARC that has one.</summary>
    public static AbilityStates States { get; } = new(
        WindUp: new CapabilityStatePath([2, 21]),
        Ready: new CapabilityStatePath([2, 23]),
        Active: new CapabilityStatePath([2, 30]),
        Success: new CapabilityStatePath([2, 27]),
        Failure: new CapabilityStatePath([2, 22]),
        Ending: new CapabilityStatePath([2, 11]),
        EndingFailed: new CapabilityStatePath([2, 6]),
        WindDown: new CapabilityStatePath([2, 19]),
        WindDownFailed: new CapabilityStatePath([2, 1]),
        Idle: new CapabilityStatePath([2, 34]));
}
