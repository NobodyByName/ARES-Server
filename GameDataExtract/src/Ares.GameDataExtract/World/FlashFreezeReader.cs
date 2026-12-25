using System.Globalization;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the flash freezes of a map (<see cref="FlashFreezes"/>): the actor that brings them, the areas they come over and
/// the shelters there. Read the persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="components">Resolves the areas' capsules.</param>
internal sealed class FlashFreezeReader(MapRuleSources sources, ComponentReader components)
{
    private const int LocationDigits = 2;

    private readonly PoweredActors _power = new(sources);
    private readonly List<(MapCell Cell, ExportRef Actor)> _freezes = [];
    private readonly List<(MapCell Cell, FlashFreezeArea Area)> _areas = [];

    /// <summary>Reads what <paramref name="package"/>, the level of <paramref name="cell"/>, places of the flash freezes.</summary>
    /// <exception cref="InvalidDataException">An area does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            if (PoweredActors.Is(package, actor.Class, FlashFreezeClasses.Freezes))
            {
                _freezes.Add((cell, new ExportRef(package, actor)));
            }
            else if (PoweredActors.Is(package, actor.Class, FlashFreezeClasses.Areas))
            {
                _areas.Add((cell, Area(cell, new ExportRef(package, actor))));
            }
        }
    }

    /// <summary>The flash freezes, or null on a map without any.</summary>
    /// <exception cref="InvalidDataException">
    /// The map has several actors that bring them, areas without one or one without areas, they are not in one data layer, or a
    /// time or the number of them is not a range above zero.
    /// </exception>
    public FlashFreezes? Build()
    {
        if (_freezes.Count == 0 && _areas.Count == 0)
        {
            return null;
        }

        if (_freezes is not [var (cell, actor)] || _areas.Count == 0)
        {
            throw new InvalidDataException($"The map has {_freezes.Count} actors that bring flash freezes and {_areas.Count} areas for them");
        }

        string? layer = MapCells.DataLayer(cell);
        if (_areas.Exists(area => MapCells.DataLayer(area.Cell) != layer))
        {
            throw new InvalidDataException($"{actor.Path} is not in the data layer of its areas");
        }

        PropertyBag times = sources.Members(actor, FlashFreezeClasses.Times);
        NumberRange number = Range(FlashFreezeClasses.Number);
        return new FlashFreezes(layer, cell.PackageName, actor.Export.Name, Range(FlashFreezeClasses.StartAfter), Range(FlashFreezeClasses.Duration),
            Range(FlashFreezeClasses.WaitBetween), (int)number.Least, (int)number.Most, ColdExposureReader.Read(sources, actor),
            [.. _areas.Select(area => area.Area).OrderBy(area => area.Cell, StringComparer.Ordinal).ThenBy(area => area.Actor, StringComparer.Ordinal)]);

        // An interval of seconds or of whole numbers. The map sets each of them.
        NumberRange Range(string member)
        {
            PropertyBag bounds = times.Get<PropertyBag?>(member, null) ?? throw new InvalidDataException($"{actor.Path} has no {member}");
            NumberRange range = new(Bound(bounds, FlashFreezeClasses.Least), Bound(bounds, FlashFreezeClasses.Most));
            return range is { Least: >= 0, Most: > 0 and < 1e5 } && range.Least <= range.Most
                ? range
                : throw new InvalidDataException($"{actor.Path}: {member} is {range}");
        }
    }

    private static double Bound(PropertyBag bounds, string name) =>
        bounds.Contains(name) ? Convert.ToDouble(bounds.Get<object>(name), CultureInfo.InvariantCulture) : 0;

    private FlashFreezeArea Area(MapCell cell, ExportRef actor)
    {
        ExportRef capsule = PoweredActors.Component(actor.Package, actor.Export, FlashFreezeClasses.AreaCapsule);
        ComponentShape shape = components.Shape(capsule.Package, capsule.Export, CollisionComponentKind.Capsule,
            new ComponentShape(default, FlashFreezeClasses.DefaultRadius, FlashFreezeClasses.DefaultHalfHeight));
        Transform world = components.Scenes.WorldTransform(capsule.Package, capsule.Export);
        Rotator turned = TransformMath.ToRotator(world.Rotation);
        if (world.Scale3D != new Vector3D(1, 1, 1) || Math.Abs(turned.Pitch) + Math.Abs(turned.Roll) > 0.001)
        {
            throw new InvalidDataException($"{capsule.Path} is scaled or tilted");
        }

        ExportRef[] listeners =
        [
            .. sources.Members(actor, FlashFreezeClasses.Listeners).Get<object[]>(FlashFreezeClasses.Listeners, []).Cast<SoftObjectPath>().Select(_power.Placed),
        ];
        ExportRef[] doors = [.. listeners.Where(listener => Is(listener, FlashFreezeClasses.ShelterDoors))];
        ExportRef[] lamps = [.. listeners.Where(listener => Is(listener, FlashFreezeClasses.Lamps))];
        return doors.Length + lamps.Length == listeners.Length
            ? new FlashFreezeArea(cell.PackageName, actor.Export.Name, DecimalRounding.Round(world.Translation, LocationDigits), shape.Radius, Math.Max(shape.Radius, shape.HalfHeight),
                [.. doors.Select(Shelter)], [.. lamps.Select(lamp => new FlashFreezeLamp(lamp.Package.Name, lamp.Export.Name))])
            : throw new InvalidDataException($"{actor.Path} tells something other than doors and lamps of its flash freezes");
    }

    private static bool Is(ExportRef actor, IReadOnlyList<string> blueprints) => PoweredActors.Is(actor.Package, actor.Export.Class, blueprints);

    // A door of a shelter, with what a flash freeze does to it.
    private PoweredDoor Shelter(ExportRef door)
    {
        IReadOnlyDictionary<string, bool> flags = sources.Flags(PoweredActors.Component(door.Package, door.Export, FlashFreezeClasses.DoorOpener),
            [FlashFreezeClasses.OpensDoor, FlashFreezeClasses.PowersDoor]);
        return flags.GetValueOrDefault(FlashFreezeClasses.PowersDoor)
            ? new PoweredDoor(door.Package.Name, door.Export.Name, flags.GetValueOrDefault(FlashFreezeClasses.OpensDoor, FlashFreezeClasses.DefaultOpensDoor))
            : throw new InvalidDataException($"{door.Path} gets no power from a flash freeze");
    }
}
