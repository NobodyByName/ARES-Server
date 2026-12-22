using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// What clients are sent about the map's distant ARC activity actor. The client counts the landings itself: the call that
/// starts the next one takes no parameter and moves the client's count on, so the count has to be right before each call.
/// </summary>
public sealed class DistantLandingCatalog
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly ulong _actor;

    private DistantLandingCatalog(ReplicationContext replication, MapPaths paths, DistantLandingsPlacement placement)
    {
        _replication = replication;
        Placement = placement;
        _actor = paths.MapObject(paths.Level(placement.Cell), placement.Actor);
        _exports = paths.Exports();
    }

    /// <summary>The actor.</summary>
    public DistantLandingsPlacement Placement { get; }

    /// <summary>The catalog of a map's actor.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="paths">The map objects' ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The catalog, or null when the game data has no such actor.</returns>
    public static DistantLandingCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.DistantLandings is [{ } placement, ..] ? new DistantLandingCatalog(replication, paths, placement) : null;
    }

    /// <summary>Names the actor with its cell.</summary>
    /// <returns>The bunch.</returns>
    public ChannelBunch ExportBunch() => Bunches.Exports(_exports, [_actor]);

    /// <summary>Opens the actor's channel with what the raid rolled and the landings that already started.</summary>
    /// <param name="landings">The raid's landings; the raid has started.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(DistantLandings landings, int sequence)
    {
        ArgumentNullException.ThrowIfNull(landings);
        double began = landings.BeganAt ?? throw new InvalidOperationException("The raid has not started");
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.BeginServerTime] = (float)began,
        };
        AddLights(values, landings, began);

        if (landings.Rolled.Count != 0)
        {
            values[PropertyNames.ImpactEffectData] = landings.Rolled.Select(object? (rolled) => Element(rolled)).ToArray();
        }

        if (landings.Smoke is { } smoke)
        {
            values[$"{PropertyNames.RandomSmokePlumeTransform}.{PropertyNames.Rotation}"] = smoke.Rotation;
            values[$"{PropertyNames.RandomSmokePlumeTransform}.{PropertyNames.Translation}"] = smoke.Location;
            values[$"{PropertyNames.RandomSmokePlumeTransform}.{PropertyNames.Scale3D}"] = smoke.Scale;
        }

        if (landings.Starts.Count != 0)
        {
            values[PropertyNames.ImpactIndex] = landings.Starts[^1];
        }

        return new StaticActorInitialization(new StaticActorReference(_actor), [_replication.Encode(ClassPaths.DistantArcActivityManager, values)])
            .ToBunch(ChannelLayout.DistantLandings, sequence);
    }

    /// <summary>Starts the raid's latest flight of the lights: the client shows a flight as soon as it gets a new one.</summary>
    /// <param name="landings">The raid's landings; a flight has started.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch LightsBunch(DistantLandings landings)
    {
        ArgumentNullException.ThrowIfNull(landings);
        Dictionary<string, object?> values = [];
        AddLights(values, landings, landings.BeganAt ?? throw new InvalidOperationException("The raid has not started"));
        return Bunches.Actor(ChannelLayout.DistantLandings, _replication.Encode(ClassPaths.DistantArcActivityManager, values));
    }

    /// <summary>Sets the client's count, so that the next call starts a given landing.</summary>
    /// <param name="landing">The landing's place in the raid's list.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch BeforeBunch(int landing) => Bunches.Actor(ChannelLayout.DistantLandings,
        _replication.Encode(ClassPaths.DistantArcActivityManager, new Dictionary<string, object?> { [PropertyNames.ImpactIndex] = landing - 1 }));

    /// <summary>Starts the landing after the client's count, and moves the count on.</summary>
    /// <returns>The bunch.</returns>
    public ChannelBunch StartBunch() => Bunches.Actor(ChannelLayout.DistantLandings, _replication.Calls().Call(ClassPaths.DistantArcActivityManager,
        FunctionNames.MulticastNextLandingImpact, new Dictionary<string, object?>(), RpcDirection.Multicast));

    private static void AddLights(Dictionary<string, object?> values, DistantLandings landings, double began)
    {
        if (landings.Lights is not { } lights)
        {
            return;
        }

        values[$"{PropertyNames.DistantLightsData}.{PropertyNames.BDirection}"] = lights.Forward;
        values[$"{PropertyNames.DistantLightsData}.{PropertyNames.NormalizedStartingAngle}"] = lights.Angle;
        values[$"{PropertyNames.DistantLightsData}.{PropertyNames.ZOffset}"] = lights.Height;
        values[$"{PropertyNames.DistantLightsData}.{PropertyNames.StartTime}"] = began + lights.After;
    }

    // The client keeps what it loaded with the map for the members left out.
    private static SparseElement Element(RolledLanding rolled) => new(rolled.Landing.InFrontOfPlayer
        ? new Dictionary<string, object?> { [PropertyNames.ImpactLocation] = rolled.Landing.Offset }
        : new Dictionary<string, object?>
        {
            [PropertyNames.ImpactLocation] = rolled.Landing.Offset,
            [PropertyNames.SpawnRotation] = new Rotator(0, rolled.Yaw, 0),
            [PropertyNames.SpawnLocation] = rolled.Place,
        });
}
