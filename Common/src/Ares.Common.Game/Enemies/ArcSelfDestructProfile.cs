namespace Ares.Common.Game.Enemies;

/// <summary>
/// How an ARC leaps at its target just before it blows itself up: in one bound toward where the target is at that moment. It
/// does not steer in the air, so a target that moves away in time is missed, and the ARC explodes where it ends up.
/// </summary>
/// <param name="ForwardSpeed">Level speed it leaps with, in cm/s.</param>
/// <param name="UpSpeed">Upward speed it leaps with, in cm/s.</param>
/// <param name="StartSeconds">Seconds from the leap to the start of the self-destruct, whose wind-up then follows.</param>
public sealed record ArcLeapProfile(double ForwardSpeed, double UpSpeed, double StartSeconds);

/// <summary>
/// When an ARC blows itself up on its target, for what the game data does not hold (the explosion's own timing, reach and
/// damage come from the game data).
/// </summary>
/// <param name="TriggerDistance">Farthest target it starts on, in centimetres.</param>
/// <param name="SensedSeconds">It starts only on a target it sensed at most this many seconds ago.</param>
/// <param name="WindUpExtraSeconds">Seconds added to the explosion's wind-up before it is ready.</param>
/// <param name="CarryOnWithoutTarget">
/// Whether it blows up all the same when its target gets out of the trigger distance or it loses the target while it winds
/// up; otherwise it stops, winds down and may start again.
/// </param>
/// <param name="Leap">How it leaps at its target first, or null to stop beside it.</param>
public sealed record ArcSelfDestructProfile(double TriggerDistance, double SensedSeconds, double WindUpExtraSeconds, bool CarryOnWithoutTarget, ArcLeapProfile? Leap = null)
{
    /// <summary>The shipped values, for profiles made in code.</summary>
    public static ArcSelfDestructProfile Default { get; } = new(TriggerDistance: 200, SensedSeconds: 0.5, WindUpExtraSeconds: 0.1, CarryOnWithoutTarget: true,
        Leap: new ArcLeapProfile(ForwardSpeed: 460, UpSpeed: 350, StartSeconds: 0.27));
}
