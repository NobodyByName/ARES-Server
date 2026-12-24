using Ares.Raid.World.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>The class defaults from which clients spawn the Emperor Beacons. They load them once somebody sets one down.</summary>
internal sealed class EmperorBeaconExports
{
    // Static ids, after those of the beacons' panels.
    private const ulong FirstExportGuid = 0x3BF801;

    private readonly Dictionary<string, ulong> _archetypes = new(StringComparer.Ordinal);
    private readonly ObjectExports _exports;

    /// <summary>Names the classes.</summary>
    /// <param name="beacons">The game's beacons.</param>
    public EmperorBeaconExports(IEnumerable<EmperorBeaconDefinition> beacons)
    {
        NamedExports exports = new(FirstExportGuid);
        foreach (string type in beacons.Select(beacon => beacon.ActorClass))
        {
            _archetypes[type] = exports.AddClassDefault(type);
        }

        _exports = exports.Build();
    }

    /// <summary>The class default of a class.</summary>
    /// <param name="type">Path of the class.</param>
    /// <returns>Its static id.</returns>
    public ulong Archetype(string type) => _archetypes[type];

    /// <summary>Names every one of them to a client.</summary>
    /// <returns>The bunch.</returns>
    public ChannelBunch Bunch() => Bunches.Exports(_exports, [.. _archetypes.Values]);
}
