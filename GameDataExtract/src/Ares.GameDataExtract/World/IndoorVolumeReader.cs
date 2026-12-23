using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the boxes a map places to tell indoors from outdoors (<see cref="IndoorVolumePlacement"/>): every component of
/// <see cref="IndoorVolumeClasses.Indoor"/> or <see cref="IndoorVolumeClasses.Override"/> of an actor, in world space. Read
/// every level with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
internal sealed class IndoorVolumeReader
{
    private const int LocationDigits = 2;
    private const int RotationDigits = 3;

    private static readonly PackageObjectIndex s_indoor = PackageObjectIndex.FromScriptPath(IndoorVolumeClasses.Indoor);
    private static readonly PackageObjectIndex s_override = PackageObjectIndex.FromScriptPath(IndoorVolumeClasses.Override);

    private readonly PackageCache _packages;
    private readonly ComponentReader _components;
    private readonly List<IndoorVolumePlacement> _volumes = [];

    /// <summary>A reader that follows classes with <paramref name="packages"/> and resolves components with <paramref name="components"/>.</summary>
    public IndoorVolumeReader(PackageCache packages, ComponentReader components)
    {
        _packages = packages;
        _components = components;
    }

    /// <summary>Reads the boxes placed in <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A box does not decode, or is of a Blueprint class.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            foreach (ZenExport component in package.ChildrenOf(actor.Index).Where(child => IsBox(package, child)))
            {
                try
                {
                    _volumes.Add(Volume(cell, package, actor, component));
                }
                catch (InvalidDataException error)
                {
                    throw new InvalidDataException($"{package.Header.ExportPath(component.Index)}: {error.Message}", error);
                }
            }
        }
    }

    /// <summary>The boxes, ordered by level and actor name (ordinal), then by location.</summary>
    public ImmutableArray<IndoorVolumePlacement> Build() =>
    [
        .. _volumes.OrderBy(volume => volume.Cell, StringComparer.Ordinal).ThenBy(volume => volume.Actor, StringComparer.Ordinal)
            .ThenBy(volume => volume.Center.X).ThenBy(volume => volume.Center.Y).ThenBy(volume => volume.Center.Z),
    ];

    // Whether a component is one of the boxes. The game has no Blueprint class of them; one would put its own members before
    // those read here, so it is refused instead of being left out unseen.
    private bool IsBox(CookedPackage package, ZenExport component)
    {
        if (IsBoxClass(component.Class))
        {
            return true;
        }

        ExportRef? type = _packages.Resolve(package, component.Class);
        while (type is { } blueprint)
        {
            if (IsBoxClass(blueprint.Export.Super))
            {
                throw new InvalidDataException($"{package.Header.ExportPath(component.Index)}: an indoor box of the Blueprint class {blueprint.Path} is not read");
            }

            type = _packages.Resolve(blueprint.Package, blueprint.Export.Super);
        }

        return false;
    }

    private static bool IsBoxClass(PackageObjectIndex type) => type == s_indoor || type == s_override;

    private IndoorVolumePlacement Volume(MapCell cell, CookedPackage package, ZenExport actor, ZenExport component)
    {
        bool isOverride = component.Class == s_override;
        IndoorVolumeKind kind = !isOverride ? IndoorVolumeKind.Indoor : IsCold(package, component) ? IndoorVolumeKind.ColdOverride : IndoorVolumeKind.WarmOverride;
        Vector3D extent = _components.ScriptBoxExtent(package, component, isOverride ? IndoorVolumeClasses.OverrideMembers : 0, IndoorVolumeClasses.DefaultBoxExtent);
        Transform world = _components.Scenes.WorldTransform(package, component);
        Vector3D half = new(
            extent.X * Math.Abs(world.Scale3D.X),
            extent.Y * Math.Abs(world.Scale3D.Y),
            extent.Z * Math.Abs(world.Scale3D.Z));
        return new IndoorVolumePlacement(
            cell.PackageName,
            actor.Name,
            kind,
            DecimalRounding.Round(world.Translation, LocationDigits),
            DecimalRounding.Round(TransformMath.ToRotator(world.Rotation), RotationDigits),
            DecimalRounding.Round(half, LocationDigits))
        {
            DataLayer = MapCells.DataLayer(cell),
        };
    }

    // Whether an override box is of a cold area, from the component or the nearest template that stores it; it is by default.
    private bool IsCold(CookedPackage package, ZenExport component)
    {
        ExportRef? level = new ExportRef(package, component);
        while (level is { } current)
        {
            UnversionedHeader header = UnversionedHeader.Read(current.Package.Data, CookedPackage.StartOf(current.Export));
            if (header.Contains(IndoorVolumeClasses.ColdArea))
            {
                return header.IsNonZero(IndoorVolumeClasses.ColdArea);
            }

            level = _components.Scenes.Template(current.Package, current.Export);
        }

        return true;
    }
}
