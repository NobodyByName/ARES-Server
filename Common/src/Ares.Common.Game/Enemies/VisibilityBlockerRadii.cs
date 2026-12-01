using System.Collections.Frozen;
using Ares.Structs.Game;

namespace Ares.Common.Game.Enemies;

/// <summary>
/// The shape of the map's visibility blockers, which the game data places but does not size: each is a sphere around its
/// socket whose radius depends on its tag, times the socket's scale.
/// </summary>
/// <param name="DefaultRadius">Radius of a blocker whose tag has none of its own, in centimetres.</param>
/// <param name="Radii">
/// Radius by tag, in centimetres; a key is the tag below <see cref="GameNames.SocketTags.AiVisibilityBlocker"/> (for example
/// <c>Sphere.Small</c>) and compares without case, as gameplay tags do.
/// </param>
public sealed record VisibilityBlockerRadii(double DefaultRadius, FrozenDictionary<string, double> Radii)
{
    /// <summary>The radius of a blocker of a tag at unit scale.</summary>
    /// <param name="tag">The blocker's full tag name.</param>
    /// <returns>The tag's own radius, or <see cref="DefaultRadius"/>.</returns>
    public double RadiusOf(string tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        return Radii.GetValueOrDefault(KeyOf(tag), DefaultRadius);
    }

    /// <summary>The key of a full tag name: the part below <see cref="GameNames.SocketTags.AiVisibilityBlocker"/>, or the whole name when it is not below it.</summary>
    /// <param name="tag">The full tag name.</param>
    public static string KeyOf(string tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        const string Root = GameNames.SocketTags.AiVisibilityBlocker + ".";
        return tag.StartsWith(Root, StringComparison.OrdinalIgnoreCase) ? tag[Root.Length..] : tag;
    }
}
