using Ares.Common.Maps;
using Ares.GameDataExtract.Bodies;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>Reads where a Harvester's core burns raiders (<see cref="HarvesterHeat"/>): the simple collision of its damage volume's mesh.</summary>
internal sealed class HarvesterHeatReader
{
    private const int LocationDigits = 2;
    private const int RotationDigits = 3;

    private readonly MapRuleSources _sources;
    private readonly SceneResolver _scenes;
    private readonly ComponentReader _components;
    private readonly BodyLibrary _bodies;

    /// <summary>A reader over the game's assets.</summary>
    /// <param name="sources">The packages and script layouts.</param>
    /// <param name="scenes">Resolves world transforms.</param>
    public HarvesterHeatReader(MapRuleSources sources, SceneResolver scenes)
    {
        _sources = sources;
        _scenes = scenes;
        _components = new ComponentReader(sources.Packages);
        _bodies = new BodyLibrary(sources.Packages, CollisionTraceFlag.UseDefault);
    }

    /// <summary>Where the core <paramref name="core"/> burns raiders.</summary>
    /// <exception cref="InvalidDataException">It applies another effect than the known burn, or its volume has no boxes and capsules or other shapes too.</exception>
    public HarvesterHeat Read(ExportRef core)
    {
        ExportRef effect = _sources.Asset(core, HarvesterCoreClasses.VentingEffect);
        if (effect.Path != GameNames.BurningEffects.HarvesterVenting)
        {
            throw new InvalidDataException($"{core.Path} burns with {effect.Path}");
        }

        ExportRef volume = PoweredActors.Component(core.Package, core.Export, HarvesterCoreClasses.DamageVolume);
        if (_components.StaticMesh(volume.Package, volume.Export) is not { } mesh
            || _bodies.GetMeshBody(mesh.Path).Body is not { Spheres.IsEmpty: true, ConvexHulls.IsEmpty: true, TriangleMeshes.IsEmpty: true } body
            || body.Boxes.Length + body.Capsules.Length == 0)
        {
            throw new InvalidDataException($"{volume.Path} is not made of boxes and capsules");
        }

        Transform world = _scenes.WorldTransform(volume.Package, volume.Export);
        Vector3D source = PlacedRoot.Read(_scenes, PoweredActors.Component(core.Package, core.Export, HarvesterCoreClasses.CoreRoot), tilted: true).Location;
        return new HarvesterHeat(source, [.. body.Boxes.Select(box => Box(box, world))], [.. body.Capsules.Select(capsule => Capsule(capsule, world))]);
    }

    private static TriggerBox Box(CollisionBox box, Transform world)
    {
        Transform placed = TransformMath.Compose(new Transform(new Quaternion(box.Rotation.X, box.Rotation.Y, box.Rotation.Z, box.Rotation.W),
            new Vector3D(box.Center.X, box.Center.Y, box.Center.Z), Vector3D.One), world);
        return new TriggerBox(Location(placed), Rotation(placed), DecimalRounding.Round(new Vector3D(
            box.HalfExtents.X * Math.Abs(world.Scale3D.X),
            box.HalfExtents.Y * Math.Abs(world.Scale3D.Y),
            box.HalfExtents.Z * Math.Abs(world.Scale3D.Z)), LocationDigits));
    }

    // A capsule stays one under any scale: its radius grows with the larger of the scales across it, its height with the one along it.
    private static TriggerCapsule Capsule(CollisionCapsule capsule, Transform world)
    {
        Transform placed = TransformMath.Compose(new Transform(new Quaternion(capsule.Rotation.X, capsule.Rotation.Y, capsule.Rotation.Z, capsule.Rotation.W),
            new Vector3D(capsule.Center.X, capsule.Center.Y, capsule.Center.Z), Vector3D.One), world);
        double halfHeight = (capsule.HalfLength + (double)capsule.Radius) * Math.Abs(world.Scale3D.Z);
        double radius = Math.Min(capsule.Radius * Math.Max(Math.Abs(world.Scale3D.X), Math.Abs(world.Scale3D.Y)), halfHeight);
        return new TriggerCapsule(Location(placed), Rotation(placed), DecimalRounding.Round(halfHeight - radius, LocationDigits), DecimalRounding.Round(radius, LocationDigits));
    }

    private static Vector3D Location(Transform placed) => DecimalRounding.Round(placed.Translation, LocationDigits);

    private static Rotator Rotation(Transform placed) => DecimalRounding.Round(TransformMath.ToRotator(placed.Rotation), RotationDigits);
}
