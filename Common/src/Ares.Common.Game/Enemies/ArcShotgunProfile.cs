namespace Ares.Common.Game.Enemies;

/// <summary>
/// When an ARC fires the shotgun it has next to its gun, from its file in the ARES content (the pellets come from the game
/// data, <see cref="Ares.Common.GameData.ArcPellets"/>). In combat it fires as soon as its target is near, and again once it
/// has cooled down. What its pellets hit and who sees them is in its <see cref="ArcShootingProfile"/>.
/// </summary>
/// <param name="MaxDistance">Farthest target it fires at, in centimetres.</param>
/// <param name="SensedSeconds">It fires only at a target it sensed at most this many seconds ago.</param>
public sealed record ArcShotgunProfile(double MaxDistance, double SensedSeconds);
