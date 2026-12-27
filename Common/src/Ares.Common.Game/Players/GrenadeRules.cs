namespace Ares.Common.Game.Players;

/// <summary>The tuning values of grenades raiders throw that the game files do not hold, loaded from <c>grenades.json</c>.</summary>
/// <param name="CullDistance">How far from a player a grenade is replicated, in centimetres.</param>
/// <param name="Radius">Collision sphere radius of the thrown grenade, in centimetres.</param>
/// <param name="Bounciness">Share of inward normal velocity reflected on each bounce (0 to 1).</param>
/// <param name="Friction">Share of tangential velocity lost relative to the normal impulse on bounce.</param>
/// <param name="MovementInterval">Minimum seconds between unreliable <c>MovementBunch</c> updates.</param>
/// <param name="UpwardBoost">Upward speed added when throwing, in centimetres per second.</param>
/// <param name="ChargeSeconds">Seconds of holding fire to reach full throw charge when no curve is extracted.</param>
/// <param name="ShoulderRight">Horizontal shoulder spawn offset to the right of the player, in centimetres.</param>
/// <param name="ShoulderUp">Vertical shoulder spawn offset above the player's position, in centimetres.</param>
/// <param name="ShoulderForward">Forward shoulder spawn offset in the aim direction, in centimetres.</param>
public sealed record GrenadeRules(
    double CullDistance,
    double Radius,
    double Bounciness,
    double Friction,
    double MovementInterval,
    double UpwardBoost,
    double ChargeSeconds,
    double ShoulderRight,
    double ShoulderUp,
    double ShoulderForward)
{
    /// <summary>Default values matching the shipped <c>content/grenades.json</c>.</summary>
    public static GrenadeRules Default { get; } = new(
        CullDistance: 15000,
        Radius: 10,
        Bounciness: 0.35,
        Friction: 0.45,
        MovementInterval: 0.1,
        UpwardBoost: 450,
        ChargeSeconds: 0.75,
        ShoulderRight: 25,
        ShoulderUp: 150,
        ShoulderForward: 80);
}
