namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The states of a capability that winds up, runs one ability and winds down, such as a jump or a grab. One that works goes
/// through <see cref="Success"/> and <see cref="Ending"/>, where it stays for as long as the ability runs; one that does not
/// goes through <see cref="Failure"/> and <see cref="EndingFailed"/>.
/// </summary>
/// <param name="WindUp">Winding up.</param>
/// <param name="Ready">Wound up.</param>
/// <param name="Active">The ability starts.</param>
/// <param name="Success">The ability works.</param>
/// <param name="Failure">The ability does not work.</param>
/// <param name="Ending">The ability that works runs to its end.</param>
/// <param name="EndingFailed">The ability that does not work ends.</param>
/// <param name="WindDown">Winding down after one that worked.</param>
/// <param name="WindDownFailed">Winding down after one that did not.</param>
/// <param name="Idle">Not running (sent with Stop).</param>
public sealed record AbilityStates(
    CapabilityStatePath WindUp,
    CapabilityStatePath Ready,
    CapabilityStatePath Active,
    CapabilityStatePath Success,
    CapabilityStatePath Failure,
    CapabilityStatePath Ending,
    CapabilityStatePath EndingFailed,
    CapabilityStatePath WindDown,
    CapabilityStatePath WindDownFailed,
    CapabilityStatePath Idle);
