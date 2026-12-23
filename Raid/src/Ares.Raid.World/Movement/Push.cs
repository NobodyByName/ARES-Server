using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.World.Movement;

/// <summary>
/// A push something gives a character or an ARC: how hard and which way. What pushes says so and nothing else; what the push
/// does is up to the one it hits.
/// </summary>
/// <param name="Strength">How hard it pushes.</param>
/// <param name="Direction">Which way it pushes; its length does not matter.</param>
public readonly record struct Push(ForceMagnitude Strength, Vector3D Direction)
{
    /// <summary>No push.</summary>
    public static Push None { get; } = new(ForceMagnitude.None, default);

    /// <summary>Whether it pushes at one of the five levels. A throw at a speed of its own is not among them.</summary>
    public bool HasLevel => Strength < ForceMagnitude.Custom && Direction != default;

    /// <summary>The one of two pushes on the same tick that counts: the harder one, the first of equals.</summary>
    /// <param name="other">The later push.</param>
    /// <returns>The push that counts.</returns>
    public Push Or(Push other) => other.HasLevel && (!HasLevel || other.Strength > Strength) ? other : this;
}
