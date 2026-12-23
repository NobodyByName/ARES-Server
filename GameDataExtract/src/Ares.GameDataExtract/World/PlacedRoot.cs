using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;

namespace Ares.GameDataExtract.World;

/// <summary>Reads where the levels place an actor, which stands upright unless its reader says otherwise, from its root component.</summary>
internal static class PlacedRoot
{
    private const double MaxCoordinate = 1e7;
    private const double MaxTilt = 1e-3;
    private const int LocationDigits = 4;
    private const int RotationDigits = 4;

    /// <summary>
    /// The world location and rotation of root component <paramref name="root"/>: as the level stores them, or, for an
    /// actor attached to another one of its level, composed with its parents' and rounded.
    /// </summary>
    /// <param name="scenes">Resolves the component.</param>
    /// <param name="root">The component.</param>
    /// <param name="tilted">Whether the actor may be tilted.</param>
    /// <exception cref="InvalidDataException">The component has no location, or it is tilted and may not be.</exception>
    public static (Vector3D Location, Rotator Rotation) Read(SceneResolver scenes, ExportRef root, bool tilted = false)
    {
        SceneMembers scene = scenes.Scene(root.Package, root.Export);
        (Vector3D? location, Rotator rotation) = scene.Parent is null or 0
            ? (scene.Location, scene.Rotation ?? default)
            : Attached(scenes.WorldTransform(root.Package, root.Export));
        return location is { } at && Math.Abs(at.X) < MaxCoordinate && Math.Abs(at.Y) < MaxCoordinate && Math.Abs(at.Z) < MaxCoordinate
            && (tilted || Math.Abs(rotation.Pitch) + Math.Abs(rotation.Roll) <= MaxTilt)
            ? (new Vector3D(at.X + 0.0, at.Y + 0.0, at.Z + 0.0), new Rotator(rotation.Pitch + 0.0, rotation.Yaw + 0.0, rotation.Roll + 0.0))
            : throw new InvalidDataException($"{root.Path} is at {location} with rotation {rotation}: not an upright place in the level");
    }

    private static (Vector3D? Location, Rotator Rotation) Attached(Transform world) =>
        (DecimalRounding.Round(world.Translation, LocationDigits), DecimalRounding.Round(TransformMath.ToRotator(world.Rotation), RotationDigits));
}
