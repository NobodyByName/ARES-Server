namespace Ares.Common.Game.Players;

/// <summary>The tuning values of grenades raiders throw that the game files do not hold, loaded from <c>grenades.json</c>.</summary>
/// <param name="CullDistance">How far from a player a grenade is replicated, in centimetres.</param>
/// <param name="Radius">Collision sphere radius of the thrown grenade, in centimetres.</param>
/// <param name="Bounciness">Share of inward normal velocity reflected on each bounce (0 to 1).</param>
/// <param name="Friction">Share of tangential velocity lost relative to the normal impulse on bounce.</param>
/// <param name="MovementInterval">Minimum seconds between unreliable <c>MovementBunch</c> updates.</param>
public sealed record GrenadeRules(double CullDistance, double Radius, double Bounciness, double Friction, double MovementInterval)
{
    /// <summary>Default values matching the shipped <c>content/grenades.json</c>.</summary>
    public static GrenadeRules Default { get; } = new(CullDistance: 15000, Radius: 10, Bounciness: 0.35, Friction: 0.45, MovementInterval: 0.1);
}
