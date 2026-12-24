using System.Collections.Immutable;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The Frigate a map condition brings to a raid (<see cref="RoundConfiguration.Frigate"/>): which of the map's places it
/// stays over, and when it comes down there. Clients load the ship as a level of its own and see it from its arrival on.
/// Once it has come down it is solid (<see cref="Arrival"/>), with its doors and hatches as its level has them. The server
/// knows no more of it: nothing aboard does anything.
/// </summary>
public sealed class RoundFrigate
{
    // Keeps the pick apart from the raid's others.
    private const int PoseSalt = 0x46726967;

    private readonly FrigateArrival _arrival;
    private bool _stands;

    private RoundFrigate(FrigateArrival arrival, string level, FrigatePose pose)
    {
        _arrival = arrival;
        Level = level;
        LevelPackage = LevelPackageOf(arrival, level);
        Pose = pose;
    }

    /// <summary>The place the ship stays over.</summary>
    public FrigatePose Pose { get; }

    /// <summary>Name the clients give the ship's level when they load it.</summary>
    public string Level { get; }

    /// <summary>Package of the ship's level as the clients loaded it, which they name when they report it.</summary>
    public string LevelPackage { get; }

    /// <summary>Package the clients load the ship's level from.</summary>
    public string LevelFile => _arrival.Level;

    /// <summary>Seconds the ship takes to come down.</summary>
    public double DescentSeconds => _arrival.DescentSeconds;

    /// <summary>World time the ship starts to come down, in seconds; null until the raid has started.</summary>
    public double? EntersAt { get; private set; }

    /// <summary>World time the ship has come down, in seconds; null until the raid has started.</summary>
    public double? LandsAt => EntersAt + DescentSeconds;

    /// <summary>The ship at its place, in the way once it has come down, not while it does.</summary>
    public Arrival Arrival => new(LevelFile, Pose.Location, new Rotator(0, Pose.Yaw, 0), () => _stands);

    /// <summary>The Frigate of a raid.</summary>
    /// <param name="round">The raid's round configuration.</param>
    /// <param name="poses">The places of the map it can stay over.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <returns>The ship, or null when the round brings none or the map has no place for it.</returns>
    public static RoundFrigate? Of(RoundConfiguration round, ImmutableArray<FrigatePose> poses, int seed)
    {
        ArgumentNullException.ThrowIfNull(round);
        return LevelOf(round) is { } level && !poses.IsDefaultOrEmpty
            ? new RoundFrigate(round.Frigate!, level, poses[new Random(seed ^ PoseSalt).Next(poses.Length)])
            : null;
    }

    /// <summary>The name clients give the ship's level: that of the actor that brings it, then that of the level itself.</summary>
    /// <param name="round">A round configuration, or null for none.</param>
    /// <returns>The name, or null for a round without a ship.</returns>
    public static string? LevelOf(RoundConfiguration? round) =>
        round is { Frigate: { } arrival } && (round.Actors ?? []).FirstOrDefault(actor => actor.ScriptClass == ClassPaths.FrigateRoundManager) is { } manager
            ? $"{Last(manager.Class, '.')}_0_{Last(arrival.Level, '/')}"
            : null;

    /// <summary>The package of the ship's level once a client has loaded it: named after the level, in the folder it was loaded from.</summary>
    /// <param name="arrival">The ship.</param>
    /// <param name="level">The level's name (<see cref="LevelOf"/>).</param>
    /// <returns>The package.</returns>
    public static string LevelPackageOf(FrigateArrival arrival, string level)
    {
        ArgumentNullException.ThrowIfNull(arrival);
        return arrival.Level[..(arrival.Level.LastIndexOf('/') + 1)] + level;
    }

    /// <summary>Sets the time of the arrival. Call it every tick once the raid has started.</summary>
    /// <param name="world">World time, in seconds.</param>
    /// <param name="elapsed">Seconds since the raid started.</param>
    public void Advance(double world, double elapsed)
    {
        EntersAt ??= world - elapsed + _arrival.ArrivesAfterSeconds;
        _stands = Landed(world);
    }

    /// <summary>Whether the ship has come down.</summary>
    /// <param name="world">World time, in seconds.</param>
    /// <returns>Whether it has.</returns>
    public bool Landed(double world) => world >= LandsAt;

    private static string Last(string path, char separator) => path[(path.LastIndexOf(separator) + 1)..];
}
