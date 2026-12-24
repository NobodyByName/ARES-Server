using Ares.Raid.World.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The class defaults from which clients spawn the Emperor Beacons, their drops, the actors that land them and the debris, and
/// the animation sets of the drops. Clients load them once somebody sets a beacon down.
/// </summary>
internal sealed class EmperorBeaconExports
{
    // Static ids, after those of the beacons' panels.
    private const ulong FirstExportGuid = 0x3BF801;

    private readonly Dictionary<string, ulong> _ids = new(StringComparer.Ordinal);
    private readonly ObjectExports _exports;

    /// <summary>Names the objects.</summary>
    /// <param name="beacons">The game's beacons.</param>
    public EmperorBeaconExports(IReadOnlyCollection<EmperorBeaconDefinition> beacons)
    {
        Beacons = [.. beacons.Select(beacon => beacon.ActorClass).Distinct(StringComparer.Ordinal)];
        Drops = [.. beacons.Select(beacon => beacon.Drop.ActorClass).Distinct(StringComparer.Ordinal)];
        Descents = [.. beacons.Select(beacon => beacon.Drop.DescentClass).Distinct(StringComparer.Ordinal)];
        Animations = [.. beacons.Select(beacon => beacon.Drop.Container.AnimationContainer).OfType<string>().Distinct(StringComparer.Ordinal)];
        NamedExports exports = new(FirstExportGuid);
        foreach (string type in Beacons.Concat(Drops).Concat(Descents))
        {
            _ids[type] = exports.AddClassDefault(type);
        }

        foreach (string animation in Animations)
        {
            _ids[animation] = exports.Add(animation);
        }

        Debris = [.. beacons.SelectMany(beacon => beacon.Drop.Debris.Medium.Concat(beacon.Drop.Debris.Large)).Select(debris => debris.ActorClass).Distinct(StringComparer.Ordinal)];
        foreach (string type in Debris)
        {
            _ids[type] = exports.AddClassDefault(type);
        }

        _exports = exports.Build();
    }

    /// <summary>Paths of the classes of the beacons.</summary>
    public IReadOnlyList<string> Beacons { get; }

    /// <summary>Paths of the classes of the drops.</summary>
    public IReadOnlyList<string> Drops { get; }

    /// <summary>Paths of the classes of the actors that land the drops.</summary>
    public IReadOnlyList<string> Descents { get; }

    /// <summary>Paths of the animation sets of the drops.</summary>
    public IReadOnlyList<string> Animations { get; }

    /// <summary>Paths of the classes of the debris that comes down before the drops.</summary>
    public IReadOnlyList<string> Debris { get; }

    /// <summary>The class default of a class, or an animation set.</summary>
    /// <param name="path">Path of the class or the set.</param>
    /// <returns>Its static id.</returns>
    public ulong Id(string path) => _ids[path];

    /// <summary>Names some of them to a client.</summary>
    /// <param name="paths">Their paths.</param>
    /// <returns>The bunches.</returns>
    public IReadOnlyList<ChannelBunch> Bunches(IEnumerable<string> paths) => [.. paths.Select(path => Replication.Bunches.Exports(_exports, [Id(path)]))];
}
