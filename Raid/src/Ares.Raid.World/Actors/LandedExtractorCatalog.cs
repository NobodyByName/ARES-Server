using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>An extractor as one player sees it.</summary>
/// <param name="Extractor">The extractor.</param>
/// <param name="OpenHatch">The hatch whose loot screen the player has open, or null.</param>
/// <param name="ItemContainer">Id of what is behind that hatch among the player's containers.</param>
public readonly record struct ExtractorView(LandedExtractor Extractor, int? OpenHatch = null, int ItemContainer = 0)
{
    /// <summary>What the player sees of a hatch.</summary>
    /// <param name="hatch">Index of the hatch.</param>
    /// <returns>The view.</returns>
    public LootView Hatch(int hatch)
    {
        ExtractorHatchView shared = Extractor.Hatches[hatch];
        return OpenHatch == hatch
            ? new LootView(CurrentInteractionState.Ongoing, null, shared.OpenedAt, ItemContainer, shared.Sound, shared.Volume)
            : new LootView(shared.State, shared.HoldStartsAt, shared.OpenedAt, null, shared.Sound, shared.Volume);
    }
}

/// <summary>
/// The landed extractors as clients get them. The class defaults of the extractor and of the actor that brings it down are
/// exported by path, with the animation sets of the hatches. The extractor is spawned with its state, its hatches' searches
/// and item containers are named, and they get their state. While it comes down, the other actor is spawned at the place it
/// lands at: each client works out from the start of the landing where on its way the extractor is.
/// </summary>
public sealed class LandedExtractorCatalog
{
    // Static ids of the exports, after the Hidden Bunker's, and dynamic ids of the extractors, before the antennas'. The
    // components and the actor that brings an extractor down take the ids after its own.
    private const ulong FirstExportGuid = 0x3BE001;
    private const ulong FirstGuid = 0x376000;
    private const ulong GuidStride = 32;
    private const ulong DescentOffset = 16;

    // How far above its place an extractor on its way down is spawned, in centimetres: out of sight until a client moves it.
    private const double ApproachHeight = 200000;

    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly ulong _extractor;
    private readonly ulong _descent;
    private readonly Dictionary<string, ulong> _animations = new(StringComparer.Ordinal);

    private LandedExtractorCatalog(ReplicationContext replication, IEnumerable<string> animations)
    {
        _replication = replication;
        List<StaticObjectExport> records = [];
        _extractor = Export(ExtractorClasses.Extractor.Archetype);
        _descent = Export(ExtractorClasses.Descent.Archetype);
        foreach (string animation in animations.Distinct(StringComparer.Ordinal))
        {
            _animations[animation] = Export(animation);
        }

        _exports = new ObjectExports(records);
        return;

        // An object path exported by name: its package, then the object in it. The client loads it.
        ulong Export(string path)
        {
            int dot = path.LastIndexOf('.');
            ulong package = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(package, 0, path[..dot], 0, false));
            ulong exported = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(exported, package, path[(dot + 1)..], 0, false));
            return exported;
        }
    }

    /// <summary>The extractors of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and extractor-state enums).</param>
    /// <param name="map">The map's data.</param>
    /// <returns>How clients get them, or null on a map none lands on.</returns>
    public static LandedExtractorCatalog? Of(ReplicationContext replication, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(map);
        return map.LandedExtractors.IsDefaultOrEmpty
            ? null
            : new LandedExtractorCatalog(replication, map.LandedExtractors.SelectMany(landings => landings.Extractor.Hatches).Select(hatch => hatch.AnimationContainer).OfType<string>());
    }

    /// <summary>Id of the search interaction of a hatch.</summary>
    /// <param name="target">The hatch.</param>
    /// <returns>The id.</returns>
    public static ulong Interaction(ExtractorTarget target) => Guid(target.Extractor) + (2 * (ulong)(target.Hatch + 1));

    /// <summary>What an interaction id names.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <param name="states">The raid's extractors, or null when it has none.</param>
    /// <returns>The hatch, or null when it is none of an extractor that is there.</returns>
    public static ExtractorTarget? Find(ulong interaction, LandedExtractorStates? states)
    {
        if (states is null || interaction <= FirstGuid || interaction % 2 != 0)
        {
            return null;
        }

        ulong offset = interaction - FirstGuid;
        ulong hatch = (offset % GuidStride / 2) - 1;
        return offset / GuidStride < (ulong)states.Count && hatch < (ulong)states.Design.Hatches.Length
            ? new ExtractorTarget((int)(offset / GuidStride), (int)hatch)
            : null;
    }

    /// <summary>Id of the animation set a character plays when it breaches a hatch, or 0 when it has none.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <returns>The id.</returns>
    public ulong Animation(ExtractorHatch hatch)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        return hatch.AnimationContainer is { } container ? _animations.GetValueOrDefault(container) : 0;
    }

    /// <summary>Exports the class defaults the actors are spawned from and the animation sets of the hatches.</summary>
    /// <returns>The bunches.</returns>
    public IReadOnlyList<ChannelBunch> ExportBunches() => [.. new[] { _extractor, _descent }.Concat(_animations.Values).Select(guid => Bunches.Exports(_exports, [guid]))];

    /// <summary>Spawns an extractor with its state: at its place, or far above it while it comes down.</summary>
    /// <param name="extractor">The extractor.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(LandedExtractor extractor, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(extractor);
        Dictionary<string, object?> values = Values(extractor, null);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        Vector3D location = extractor.Descending ? extractor.Location with { Z = extractor.Location.Z + ApproachHeight } : extractor.Location;
        return new SpawnedWorldActor(channel, Guid(extractor.Index), _extractor, [], [_replication.Encode(ExtractorClasses.ExtractorClass, values)])
        {
            Location = location,
            Rotation = extractor.Rotation,
        }.Open(sequence);
    }

    /// <summary>Spawns the actor that brings an extractor down. The client must have the extractor.</summary>
    /// <param name="extractor">The extractor.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch DescentBunch(LandedExtractor extractor, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(extractor);
        ulong guid = Guid(extractor.Index);
        ActorContentBlock content = _replication.Encode(ExtractorClasses.DescentClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.ActorOrchestratedAround}"] = guid,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.LandingStartTimestamp}"] = (float)extractor.DescendsAt,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.SpawnRotation}"] = extractor.Rotation,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.LiftoffStartTimestamp}"] = -1f,
        }, new Dictionary<ulong, string> { [guid] = ExtractorClasses.ExtractorClass });
        return new SpawnedWorldActor(channel, guid + DescentOffset, _descent, [], [content])
        {
            Location = extractor.Location,
            Rotation = extractor.Rotation,
        }.Open(sequence);
    }

    /// <summary>Names the searches and item containers of a spawned extractor.</summary>
    /// <param name="extractor">The extractor.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(LandedExtractor extractor)
    {
        ArgumentNullException.ThrowIfNull(extractor);
        ulong actor = Guid(extractor.Index);
        StableSubobjectExport[] components =
        [
            .. ExtractorClasses.Hatches.Select((parts, hatch) => new StableSubobjectExport(Interaction(new ExtractorTarget(extractor.Index, hatch)), actor, parts.Interaction, 0)),
            .. ExtractorClasses.Hatches.Select((parts, hatch) => new StableSubobjectExport(Container(new ExtractorTarget(extractor.Index, hatch)), actor, parts.Container, 0)),
        ];
        return Bunches.Exports(new ObjectExports([new DynamicActorExport(actor), .. components]), [.. components.Select(component => component.Guid)]);
    }

    /// <summary>Sends every hatch of a spawned extractor.</summary>
    /// <param name="view">The extractor as the player sees it.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch HatchBunch(ExtractorView view, int channel)
    {
        List<StableSubobjectContent> hatches = Hatches(view, null);
        return Bunches.Actor(channel, writer => hatches.ForEach(hatch => hatch.Write(writer)));
    }

    /// <summary>Updates an open extractor channel with what changed.</summary>
    /// <param name="channel">Channel index.</param>
    /// <param name="shown">The extractor as the client has it.</param>
    /// <param name="view">The same extractor as the player sees it now.</param>
    /// <returns>The bunch, or null when nothing the client sees changed.</returns>
    public ChannelBunch? UpdateBunch(int channel, ExtractorView shown, ExtractorView view)
    {
        Dictionary<string, object?> changes = Values(view.Extractor, shown.Extractor);
        ActorContentBlock? actor = changes.Count == 0 ? null : _replication.Encode(ExtractorClasses.ExtractorClass, changes);
        List<StableSubobjectContent> hatches = Hatches(view, shown);
        return actor is null && hatches.Count == 0 ? null : Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            hatches.ForEach(hatch => hatch.Write(writer));
        });
    }

    private static ulong Guid(int extractor) => FirstGuid + (GuidStride * (ulong)extractor);

    private static ulong Container(ExtractorTarget target) => Interaction(target) + (2 * (ulong)ExtractorClasses.Hatches.Count);

    // The replicated members of an extractor that differ from what a client shows, or all of them for a client that has none yet.
    private static Dictionary<string, object?> Values(LandedExtractor extractor, LandedExtractor? shown)
    {
        Dictionary<string, object?> values = [];
        if (shown?.State != extractor.State)
        {
            values[PropertyNames.OperatingState] = (ulong)extractor.State;
        }

        if (shown is null || !shown.Launches.SequenceEqual(extractor.Launches))
        {
            values[PropertyNames.RocketLaunchTimes] = (object?[])[.. extractor.Launches];
        }

        if (shown is null || !shown.Disabled.SequenceEqual(extractor.Disabled))
        {
            values[PropertyNames.RocketIsDisabledReplication] = (object?[])[.. extractor.Disabled];
        }

        if (shown is null || !shown.Exposed.SequenceEqual(extractor.Exposed))
        {
            values[PropertyNames.RocketHatchIsExposed] = (object?[])[.. extractor.Exposed];
        }

        if (extractor.WorkingSince is not { } since || Nullable.Equals(shown?.WorkingSince, since))
        {
            return values;
        }

        values[PropertyNames.ServerLandedTimestamp] = (float)since;
        values[PropertyNames.ServerApproximateEndTimestamp] = (float)(since + extractor.WorkingSeconds);
        return values;
    }

    // The searches and item containers of the hatches that differ from what a client shows, or all of them for a client that has none yet.
    private List<StableSubobjectContent> Hatches(ExtractorView view, ExtractorView? shown)
    {
        List<StableSubobjectContent> contents = [];
        for (int hatch = 0; hatch < view.Extractor.Hatches.Count; hatch++)
        {
            LootView now = view.Hatch(hatch);
            LootView? before = shown?.Hatch(hatch);
            double kept = view.Extractor.Hatches[hatch].KeptSeconds;
            if (now == before && kept.Equals(shown?.Extractor.Hatches[hatch].KeptSeconds))
            {
                continue;
            }

            ExtractorTarget target = new(view.Extractor.Index, hatch);
            Dictionary<string, object?> search = LootSearchValues.Interaction(now, before, holdsEverySearch: false);
            search[PropertyNames.PersistedTime] = kept;
            contents.Add(new StableSubobjectContent(Interaction(target), _replication.Encode(ExtractorClasses.InteractionClass, search)));
            if (LootSearchValues.ItemContainer(now, before) is { Count: > 0 } items)
            {
                contents.Add(new StableSubobjectContent(Container(target), _replication.Encode(ExtractorClasses.ContainerClass, items)));
            }
        }

        return contents;
    }
}
