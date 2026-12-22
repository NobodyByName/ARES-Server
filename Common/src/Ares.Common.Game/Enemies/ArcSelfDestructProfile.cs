namespace Ares.Common.Game.Enemies;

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
public sealed record ArcSelfDestructProfile(double TriggerDistance, double SensedSeconds, double WindUpExtraSeconds, bool CarryOnWithoutTarget)
{
    /// <summary>The shipped values, for profiles made in code.</summary>
    public static ArcSelfDestructProfile Default { get; } = new(TriggerDistance: 200, SensedSeconds: 0.5, WindUpExtraSeconds: 0.1, CarryOnWithoutTarget: true);
}
