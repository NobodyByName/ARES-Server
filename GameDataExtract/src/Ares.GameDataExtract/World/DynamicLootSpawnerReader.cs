using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Scripts;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's spawners of free-standing loot containers (<see cref="DynamicLootSpawner"/>): the
/// <c>AActorSpawner</c> actors of the persistent level and the cells whose weighted classes are all loot container
/// Blueprints (<c>BP_SocketContainer_*</c>, <c>BP_SalvageContainer_*</c>). Read every cell with <see cref="ReadCell"/>,
/// then <see cref="Build"/>.
/// </summary>
/// <remarks>
/// <para>
/// The spawner's component says where it places (<c>PlacementMethod</c>; the actor has a member of that name too, which
/// nothing uses): at the actor's own place, at the points of its point list (each composed over the root component's world
/// transform), or in the actor's <c>Volumes</c>. A point list or a volume the method does not ask for is left out. A
/// point's <c>bIsLocked</c> only keeps the editor from moving it; the spawner draws locked points like the others.
/// </para>
/// <para>
/// <c>RandomActorCount</c> stays unset when a block does not store it. The round options count when
/// <c>bUseRoundConfiguration</c> is set. Locations are rounded to 2 decimal places and rotations to 3.
/// </para>
/// </remarks>
internal sealed class DynamicLootSpawnerReader
{
    private const string SpawnerClass = "AActorSpawner";
    private const string PoweredSpawnerClass = "APoweredActorSpawner";
    private const string ComponentClass = "UActorSpawnerComponent";
    private const string ComponentName = "ActorSpawnerComponent";
    private const string PlacementEnum = "EActorSpawnerPlacementMethod";
    private const string RotationEnum = "EActorSpawnerRotationMethod";
    private const string ModeEnum = "EActorSpawnerMode";
    private const string VolumeEnum = "EActorSpawnerVolumeType";
    private const int LocationDigits = 2;
    private const int RotationDigits = 3;
    private const int PlacedActorChainLength = 3;

    // The script class defaults of members a block does not store.
    private const int DefaultAttempts = 50;
    private const double DefaultMaxTilt = 40;
    private const double DefaultWeight = 1;

    private static readonly Vector3D s_defaultHalfBounds = new(1000, 1000, 1000);
    private static readonly Rotator s_fullTurn = new(0, 360, 0);

    /// <summary>The placement method names in <c>EActorSpawnerPlacementMethod</c> order.</summary>
    private static readonly string[] s_placements = [nameof(Placement.SpawnerLocation), nameof(Placement.PointList), nameof(Placement.Volumes)];

    /// <summary>The members that tell which classes a spawner places.</summary>
    private static readonly string[] s_classMembers = ["ActorType", "ActorTypes", "WeightedActorTypes", "RoundOptions"];

    private static readonly string[] s_members =
    [
        "Root", "RotationMethod", "bSpawnOnBeginPlay", "bUseRoundConfiguration", "SpawnerMode", "RandomActorCount", "ActorType", "ActorTypes", "WeightedActorTypes",
        "RoundOptions", "Volumes", "MaxSpawnAttempts", "MaxAllowedSurfaceTiltAngle", "bSpawnOnNavmeshInVolume", "bBoundingBoxOverlapCheck", "BoundingBoxOverlapLeeway",
        "VolumeNavmeshToUse", "bRotateToSurfaceNormal", "RandomRotationRange",
    ];

    private static readonly PackageObjectIndex s_spawner = PackageObjectIndex.FromScriptPath("/Script/Angelscript.ActorSpawner");
    private static readonly PackageObjectIndex s_poweredSpawner = PackageObjectIndex.FromScriptPath("/Script/Angelscript.PoweredActorSpawner");

    private readonly SceneResolver _scenes;
    private readonly string _mapPackage;
    private readonly StructSchema _spawner;
    private readonly StructSchema _poweredSpawner;
    private readonly StructSchema _component;
    private readonly List<DynamicLootSpawner> _rows = [];

    /// <summary>
    /// A reader for the cells of map package <paramref name="mapPackage"/>, with the member chains of <paramref name="layouts"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">A class, struct or enum the reader needs changed.</exception>
    public DynamicLootSpawnerReader(SceneResolver scenes, ScriptLayouts layouts, string mapPackage)
    {
        _scenes = scenes;
        _mapPackage = mapPackage;
        ScriptMemberChain.ExpectEnum(layouts, PlacementEnum, s_placements);
        ScriptMemberChain.ExpectEnum(layouts, RotationEnum, "SpawnerRotation", "Random");
        ScriptMemberChain.ExpectEnum(layouts, ModeEnum, "RandomActor", "AllActors", "AllActorsAtOneLocation");
        ScriptMemberChain.ExpectEnum(layouts, VolumeEnum, nameof(DynamicLootVolumeShape.Cylinder), nameof(DynamicLootVolumeShape.Box));
        ScriptTypeSchemas schemas = layouts.Schemas();
        _spawner = schemas.Of(SpawnerClass);
        _poweredSpawner = schemas.Of(PoweredSpawnerClass);
        _component = schemas.Of(ComponentClass);
        foreach (string member in s_members)
        {
            _ = SchemaPrefix.IndexOf(_spawner, member);
        }
    }

    /// <summary>Where a spawner places its actors (<c>EActorSpawnerPlacementMethod</c>).</summary>
    private enum Placement
    {
        SpawnerLocation,
        PointList,
        Volumes,
    }

    /// <summary>Reads the loot spawners placed in <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A spawner or its component does not decode as expected.</exception>
    public void ReadCell(MapCell cell, CookedPackage package)
    {
        string cellName = MapCells.Name(cell, _mapPackage);
        foreach (ZenExport export in package.Exports.Where(export => export.Class == s_spawner || export.Class == s_poweredSpawner))
        {
            if (ExportChains.Chain(package, export).Count != PlacedActorChainLength)
            {
                continue;
            }

            try
            {
                if (!PlacesContainers(package, export, export.Class == s_spawner ? _spawner : _poweredSpawner))
                {
                    continue;
                }

                _rows.Add(export.Class == s_spawner
                    ? ReadSpawner(package, export, cellName, MapCells.DataLayer(cell))
                    : throw new InvalidDataException("a powered spawner places containers"));
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"{package.Header.ExportPath(export.Index)}: {error.Message}", error);
            }
        }
    }

    /// <summary>The spawners ordered by cell and actor name (ordinal).</summary>
    /// <exception cref="InvalidDataException">Two spawners share an actor name, or a stored count does not fit the points.</exception>
    public ImmutableArray<DynamicLootSpawner> Build()
    {
        DynamicLootSpawner[] spawners = [.. _rows.OrderBy(row => row.Cell, StringComparer.Ordinal).ThenBy(row => row.Actor, StringComparer.Ordinal)];
        foreach (DynamicLootSpawner spawner in spawners)
        {
            foreach (int count in (spawner.RoundOptions ?? []).Select(option => option.Count).Append(spawner.Count).OfType<int>())
            {
                if (count < 1 || (spawner.VolumePlacement is null && count > spawner.Points.Count))
                {
                    throw new InvalidDataException($"{spawner.Actor}: {count} actors from {spawner.Points.Count} points");
                }
            }
        }

        // The activity containers refer to spawners by actor name (soft paths into a level).
        return spawners.Select(spawner => spawner.Actor).Distinct(StringComparer.Ordinal).Count() == spawners.Length
            ? [.. spawners]
            : throw new InvalidDataException("Spawner actor names are not unique across cells");
    }

    /// <summary>Whether the classes of a spawner are loot containers.</summary>
    /// <exception cref="InvalidDataException">Only some of them are, or a member other than the weighted lists names one.</exception>
    private static bool PlacesContainers(CookedPackage package, ZenExport export, StructSchema spawner)
    {
        PropertyBag values = SchemaPrefix.Read(package, export, spawner, s_classMembers);
        IEnumerable<PropertyBag> weighted = values.Get<object[]>("RoundOptions", []).Cast<PropertyBag>().Append(values).SelectMany(Weighted);
        bool[] kinds = [.. weighted.Select(entry => IsContainer(ClassPath(package, entry.Get("ActorType", default(ObjectReference))))).Distinct()];
        if (values.Get<object[]>("ActorTypes", []).Cast<ObjectReference>().Append(values.Get("ActorType", default(ObjectReference))).Any(type => IsContainer(ClassPath(package, type))))
        {
            throw new InvalidDataException("a container class outside the weighted classes");
        }

        return kinds.Contains(true) && (kinds is [true] ? true : throw new InvalidDataException("container and other classes in one spawner"));
    }

    private DynamicLootSpawner ReadSpawner(CookedPackage package, ZenExport export, string cell, string? dataLayer)
    {
        PropertyBag values = SchemaPrefix.Read(package, export, _spawner, s_members);
        ExpectRandomActor(values);
        if (values.Get<object[]>("ActorTypes", []).Length != 0 || !values.Get("ActorType", default(ObjectReference)).IsNull)
        {
            throw new InvalidDataException("other class lists");
        }

        int root = values.Get("Root", default(ObjectReference)).Value;
        ZenExport rootExport = root > 0 && root <= package.Exports.Count ? package.Exports[root - 1] : throw new InvalidDataException("no Root export");
        Transform world = _scenes.WorldTransform(package, rootExport);
        ZenExport component = package.Child(export.Index, ComponentName) ?? throw new InvalidDataException($"no {ComponentName}");
        PropertyBag placement = PropertyReader.ReadExport(package, component, _component, ComponentNativeData.HeadSize);
        object[] list = placement.Get<object[]>("PlacementPointList", []);
        bool random = values.Get<byte>("RotationMethod", 0) != 0;
        IReadOnlyList<DynamicLootPoint> points = [];
        DynamicLootVolumePlacement? volumes = null;
        switch ((Placement)placement.Get<byte>("PlacementMethod", 0))
        {
            case Placement.SpawnerLocation:
                points = [Point(world, DefaultWeight)];
                break;
            case Placement.PointList when list.Length > 0:
                points = [.. list.Cast<PropertyBag>().Select(point => ReadPoint(point, world))];

                // Points keep their own rotation. With a single point the row would read like the spawner's own place.
                random &= points.Count > 1;
                break;
            case Placement.Volumes:
                volumes = ReadVolumes(values, world);
                break;
            default:
                throw new InvalidDataException("a point list placement without points, or an unknown placement");
        }

        if (random && points.Count <= 1)
        {
            ExpectFullTurn(values);
        }

        return new DynamicLootSpawner(cell, export.Name, dataLayer, Classes(package, values), points, Count(values), random, values.Get("bSpawnOnBeginPlay", false),
            values.Get("bUseRoundConfiguration", false) ? RoundOptions(package, values) : null, volumes);
    }

    /// <summary>The classes and counts the spawner uses in some rounds, or <see langword="null"/> without any.</summary>
    private static List<DynamicLootRoundOption>? RoundOptions(CookedPackage package, PropertyBag values)
    {
        List<DynamicLootRoundOption> options = [];
        foreach (PropertyBag option in values.Get<object[]>("RoundOptions", []).Cast<PropertyBag>())
        {
            ExpectRandomActor(option);
            string[] rounds = [.. ActivityTreeReader.RoundNames(option.Get<string[]>("ContentTags", []))];
            if (rounds.Length == 0 || options.Any(other => other.Rounds.Intersect(rounds, StringComparer.Ordinal).Any()))
            {
                throw new InvalidDataException("a round option for every round, or two for one round");
            }

            options.Add(new DynamicLootRoundOption(rounds, Classes(package, option), Count(option)));
        }

        return options.Count == 0 ? null : options;
    }

    private static DynamicLootClass[] Classes(CookedPackage package, PropertyBag values)
    {
        DynamicLootClass[] classes = [.. Weighted(values)
            .Select(entry => new DynamicLootClass(ClassPath(package, entry.Get("ActorType", default(ObjectReference)))!, NotNegative(entry.Get("Weight", DefaultWeight))))];
        return classes.Length > 0 ? classes : throw new InvalidDataException("no weighted class");
    }

    private static DynamicLootVolumePlacement ReadVolumes(PropertyBag values, Transform world)
    {
        DynamicLootVolume[] volumes = [.. values.Get<object[]>("Volumes", []).Cast<PropertyBag>().Select(volume => ReadVolume(volume, world))];
        bool onNavigationMesh = values.Get("bSpawnOnNavmeshInVolume", false);
        bool avoidOverlap = values.Get("bBoundingBoxOverlapCheck", true);
        if (volumes.Length == 0 || (onNavigationMesh && Array.Exists(volumes, volume => volume.Shape != DynamicLootVolumeShape.Cylinder)))
        {
            throw new InvalidDataException("a volume placement without volumes, or on the navigation mesh in a box");
        }

        if (values.Contains("VolumeNavmeshToUse") || values.Contains("BoundingBoxOverlapLeeway"))
        {
            throw new InvalidDataException("a volume placement with its own navigation mesh or overlap leeway");
        }

        return new DynamicLootVolumePlacement(volumes, onNavigationMesh, values.Get("MaxAllowedSurfaceTiltAngle", DefaultMaxTilt),
            values.Get("MaxSpawnAttempts", DefaultAttempts), avoidOverlap, values.Get("bRotateToSurfaceNormal", false));
    }

    /// <summary>A volume of the spawner at <paramref name="world"/>: moved by the spawner's location only, not turned by its rotation.</summary>
    private static DynamicLootVolume ReadVolume(PropertyBag volume, Transform world)
    {
        byte shape = volume.Get<byte>("Type", 0);
        Vector3D half = volume.Get("HalfBounds", s_defaultHalfBounds);
        Transform own = volume.Contains("Transform") ? ReadTransform(volume.Get<PropertyBag>("Transform")) : new Transform(Quaternion.Identity, default, Vector3D.One);
        Rotator rotation = DecimalRounding.Round(TransformMath.ToRotator(own.Rotation), RotationDigits);
        if (own.Scale3D != Vector3D.One || rotation is not { Pitch: 0, Roll: 0 })
        {
            throw new InvalidDataException("a loot volume that is scaled, or turned other than around the vertical");
        }

        Vector3D centre = new(world.Translation.X + own.Translation.X, world.Translation.Y + own.Translation.Y, world.Translation.Z + own.Translation.Z);
        return shape <= (byte)DynamicLootVolumeShape.Box && half is { X: > 0, Y: > 0, Z: > 0 }
            ? new DynamicLootVolume((DynamicLootVolumeShape)shape, DecimalRounding.Round(centre, LocationDigits),
                rotation.Yaw, DecimalRounding.Round(half, LocationDigits))
            : throw new InvalidDataException($"a volume of type {shape} and half size {half}");
    }

    private static DynamicLootPoint ReadPoint(PropertyBag point, Transform world) =>
        Point(TransformMath.Compose(ReadTransform(point.Get<PropertyBag>("Transform")), world), NotNegative(point.Get("Weight", DefaultWeight)));

    private static DynamicLootPoint Point(Transform place, double weight) =>
        new(DecimalRounding.Round(place.Translation, LocationDigits), DecimalRounding.Round(TransformMath.ToRotator(place.Rotation), RotationDigits), weight);

    private static Transform ReadTransform(PropertyBag transform) =>
        new(transform.Get("Rotation", Quaternion.Identity), transform.Get("Translation", default(Vector3D)), transform.Get("Scale3D", Vector3D.One));

    private static int? Count(PropertyBag values) => values.Contains("RandomActorCount") ? values.Get<int>("RandomActorCount") : null;

    private static double NotNegative(double weight) => weight >= 0 ? weight : throw new InvalidDataException($"a weight of {weight}");

    // Every spawner of containers draws a number of random actors; what the other modes place is not known.
    private static void ExpectRandomActor(PropertyBag values)
    {
        byte mode = values.Get<byte>("SpawnerMode", 0);
        if (mode != 0)
        {
            throw new InvalidDataException($"spawner mode {mode}");
        }
    }

    // A random rotation is a random yaw over the full turn, the default range.
    private static void ExpectFullTurn(PropertyBag values)
    {
        if (values.Contains("RandomRotationRange") && values.Get<PropertyBag>("RandomRotationRange") is { } range
            && (range.Get("Minimum", default(Rotator)) != default || range.Get("Maximum", s_fullTurn) != s_fullTurn))
        {
            throw new InvalidDataException("a random rotation other than a full turn");
        }
    }

    private static IEnumerable<PropertyBag> Weighted(PropertyBag values) => values.Get<object[]>("WeightedActorTypes", []).Cast<PropertyBag>();

    private static bool IsContainer(string? path) =>
        path is not null && LootContainerBlueprintMembers.BlueprintPrefixes.Any(prefix => path.AsSpan(path.LastIndexOf('/') + 1).StartsWith(prefix, StringComparison.Ordinal));

    /// <summary>The Blueprint class path (<c>Package.Name_C</c>) of an imported class reference, or <see langword="null"/> when it is not a package import.</summary>
    private static string? ClassPath(CookedPackage package, ObjectReference reference)
    {
        if (!package.IsImportReference(reference.Value) || package.Header.Imports[-reference.Value - 1] is not { Kind: PackageObjectKind.PackageImport } import)
        {
            return null;
        }

        string path = package.Header.ImportedPackageNames[import.ImportedPackageIndex];
        return $"{path}.{path[(path.LastIndexOf('/') + 1)..]}_C";
    }
}
