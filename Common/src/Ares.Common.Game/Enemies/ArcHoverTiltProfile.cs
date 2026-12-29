namespace Ares.Common.Game.Enemies;

/// <summary>
/// How the body of a hovering ARC tilts: with the ground under its thrusters, and toward the ones it lost. Its thrusters
/// also turn the legs they sit on to the ground, for an ARC that shows it.
/// </summary>
/// <param name="Thrusters">Where its thrusters are, in the order of their parts.</param>
/// <param name="Reach">How far above or below the slope it stands on the ground under a thruster may be to count, in centimetres.</param>
/// <param name="SettleSeconds">How long the last bit of a tilt takes.</param>
/// <param name="Rate">Fastest it tilts by balancing itself, in degrees per second.</param>
/// <param name="Play">How far off the ground's slope its thrusters let it be, in degrees: beyond, they push it back at once.</param>
/// <param name="LostThrusterLeans">How far it leans over, in degrees: the first entry with one thruster lost, the second with two, and so on; the last one also with more.</param>
/// <param name="GroundedHeight">How far its middle is above the ground once it lost all thrusters and lies there, in centimetres; below 0 when its middle is under its body.</param>
public sealed record ArcHoverTiltProfile(IReadOnlyList<ArcThrusterPlace> Thrusters, double Reach, double SettleSeconds, double Rate, double Play,
    IReadOnlyList<double> LostThrusterLeans, double GroundedHeight);

/// <summary>Where a thruster is on an ARC's body.</summary>
/// <param name="Ahead">How far ahead of its middle, in centimetres.</param>
/// <param name="Right">How far to the right of its middle, in centimetres.</param>
public readonly record struct ArcThrusterPlace(double Ahead, double Right);
