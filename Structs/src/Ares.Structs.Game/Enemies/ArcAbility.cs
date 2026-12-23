namespace Ares.Structs.Game.Enemies;

/// <summary>A capability of an ARC that runs one ability.</summary>
/// <param name="CapabilityId">The capability id.</param>
/// <param name="States">The states of its state machine.</param>
public sealed record ArcAbility(byte CapabilityId, AbilityStates States);
