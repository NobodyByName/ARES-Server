using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Bodies;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the sprays that heal (<see cref="HealthSprayDefinition"/>): every item of the catalogue whose class derives from
/// <c>UHealthSpray</c>, with the members of its class default object, or what the script class sets where its chain stores none, and the
/// collision of the shape it sprays with.
/// </summary>
/// <param name="sources">The game's assets.</param>
/// <param name="classes">The item classes.</param>
internal sealed class HealthSprayReader(ItemSources sources, ItemClasses classes)
{
    private const string SprayScript = "UHealthSpray";
    private const string DataAssetScript = "UItemDataAsset";
    private const string ShapeMember = "OverlapperShapeClass";

    // The component of AOverlapper whose mesh is the shape.
    private const string ShapeComponent = "StaticMeshComponent";
    private const int Decimals = 2;

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ComponentReader _components = new(sources.Packages);
    private readonly BodyLibrary _bodies = new(sources.Packages, CollisionTraceFlag.UseDefault);

    /// <summary>Every spray that heals of the catalogue, ordered by technical name (ordinal).</summary>
    /// <param name="items">The catalogue.</param>
    /// <returns>The sprays.</returns>
    /// <exception cref="InvalidDataException">A spray or its shape does not decode as expected.</exception>
    public ImmutableArray<HealthSprayDefinition> Read(IEnumerable<ItemAsset> items) =>
    [
        .. items.Where(item => sources.Derives(item.Class.ScriptClass, SprayScript))
            .OrderBy(item => item.Row.TechnicalName, StringComparer.Ordinal)
            .Select(item => Definition(sources, item.Row.TechnicalName, item.Class.Path, classes.Defaults(item.Class), item.Values, Balls(item.Class))),
    ];

    /// <summary>A spray from the resolved class default object of its item class and the members of its item asset.</summary>
    /// <param name="sources">The game's assets.</param>
    /// <param name="technicalName">The item's technical name.</param>
    /// <param name="itemClass">The item's class path.</param>
    /// <param name="values">The class default object.</param>
    /// <param name="asset">The item asset.</param>
    /// <param name="balls">What the shape it sprays with is made of.</param>
    /// <returns>The spray.</returns>
    /// <exception cref="InvalidDataException">A member holds a value of the wrong type, or walls stop the spray.</exception>
    public static HealthSprayDefinition Definition(ItemSources sources, string technicalName, string itemClass, PropertyBag values, PropertyBag asset,
        ImmutableArray<SprayBall> balls)
    {
        if (Flag("bLimitFromCollision", false))
        {
            throw new InvalidDataException($"Walls stop the spray of {technicalName}, which is not read");
        }

        return new HealthSprayDefinition(
            technicalName,
            itemClass,
            -Number("DamagePerApplication", -1),
            Number("HealingEffectPeriod", 0.1),
            sources.Number(asset, DataAssetScript, "DurabilityConsumedPerSecondWhileUsed", 0),
            sources.Number(asset, DataAssetScript, "DurabilityConsumedPerSecondWhileSecondaryUsed", 0),
            Flag("bWalkOnPrimaryUse", false),
            Flag("bWalkOnSecondaryUse", false),
            Flag("bBlockSprintDuringPrimaryUse", true),
            new SprayReach(
                Number("SprayCollisionForwardsOffset", 110),
                Number("SprayCollisionUpwardsOffset", 60),
                Number("SprayCollisionScale", 2.5),
                balls));

        double Number(string member, double fallback) => sources.Number(values, SprayScript, member, fallback);

        bool Flag(string member, bool fallback) => sources.Flag(values, SprayScript, member, fallback);
    }

    // The balls of the shape's collision, on the actor that overlaps.
    private ImmutableArray<SprayBall> Balls(ItemClass type)
    {
        if (sources.Holder(type.DefaultObject, ShapeMember) is not ({ } own, { } package)
            || sources.Packages.Reference(package, own.Get<ObjectReference>(ShapeMember).Value) is not { } shape)
        {
            throw new InvalidDataException($"{type.Path} names no {ShapeMember}");
        }

        ExportRef component = _blueprints.Component(shape, ShapeComponent) ?? throw new InvalidDataException($"{shape.Path} has no {ShapeComponent}");
        string mesh = _components.StaticMesh(component.Package, component.Export)?.Path ?? throw new InvalidDataException($"{component.Path} has no mesh");
        if (_bodies.GetMeshBody(mesh).Body is not { ConvexHulls: [], Boxes: [], Capsules: [], Spheres: { IsEmpty: false } spheres })
        {
            throw new InvalidDataException($"{mesh} is not made of balls only");
        }

        SceneMembers part = ScenePart.Read(component.Package, component.Export, StaticMeshComponentMembers.ScenePart, NativeTail.StaticMesh);
        (Vector3D location, Rotator rotation, Vector3D scale) = (part.Location ?? default, part.Rotation ?? default, part.Scale ?? Vector3D.One);
        double size = Math.Min(Math.Abs(scale.X), Math.Min(Math.Abs(scale.Y), Math.Abs(scale.Z)));
        return [.. spheres.Select(sphere => new SprayBall(Placed(sphere), Rounded(sphere.Radius * size)))];

        Vector3D Placed(CollisionSphere sphere)
        {
            Vector3D turned = rotation.Rotate(new Vector3D(sphere.Center.X * scale.X, sphere.Center.Y * scale.Y, sphere.Center.Z * scale.Z));
            return new Vector3D(Rounded(turned.X + location.X), Rounded(turned.Y + location.Y), Rounded(turned.Z + location.Z));
        }

        static double Rounded(double value) => Math.Round(value, Decimals) + 0.0;
    }
}
