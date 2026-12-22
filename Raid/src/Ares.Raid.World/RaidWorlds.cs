using System.Security.Cryptography;
using Ares.Common.Game.Identity;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Control;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World;

/// <summary>
/// The raid of this server, on the map it runs: prepared by the first party's reservation, joined by later parties,
/// released when its reservations end. Players of the raid are welcomed to the map and get their actors after they
/// join it.
/// </summary>
public sealed class RaidWorlds : IWorldLifecycle, IRaidWorld
{
    private readonly Lock _lock = new();
    private readonly string? _lighting;
    private readonly Func<int> _random;
    private RaidWorld? _current;

    /// <summary>Creates the world host.</summary>
    /// <param name="gameData">The game data the server loaded at startup; every raid runs on it.</param>
    /// <param name="clock">Monotonic clock in seconds.</param>
    /// <param name="lighting">Lighting tag for every raid; null picks one by the authored weights.</param>
    /// <param name="random">Random numbers from 0 to 2^31 - 2 (seeds, lighting); a secure generator by default.</param>
    /// <param name="lootRules">How each raid picks the sockets that get a container; the map's rules with the content's spawn settings (<see cref="LootSpawnRules.Of"/>) by default.</param>
    /// <param name="collision">The map's static collision, or null when the operator has none; each raid indexes it.</param>
    /// <param name="profile">Where the game loop's section times go; a private one by default.</param>
    public RaidWorlds(RaidGameData gameData, Func<double> clock, string? lighting = null, Func<int>? random = null, LootSpawnRules? lootRules = null,
        MapCollision? collision = null, LoopProfile? profile = null)
    {
        Profile = profile ?? new LoopProfile();
        GameData = gameData ?? throw new ArgumentNullException(nameof(gameData));
        Clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _random = random ?? (() => RandomNumberGenerator.GetInt32(int.MaxValue));
        Lightings = LightingsOf(gameData.Map);
        if (lighting is not null && !Lightings.Contains(lighting))
        {
            throw new ArgumentException("Not a lighting of this map.", nameof(lighting));
        }

        _lighting = lighting;
        MapCollision = collision;
        LootRules = lootRules ?? LootSpawnRules.Of(gameData.Map, gameData.LootSpawn);
        ReplicationCatalog catalog = WorldImports.WithLevelScript(
            WorldImports.WithExtractionClasses(WorldImports.WithEmoteClasses(WorldImports.WithItemClasses(GameReplication.Catalog, gameData))), gameData.Map);
        Imports = new WorldImports(catalog, gameData);
        Replication = new ReplicationContext(
            catalog,
            [KnownEnums.NetRole, KnownEnums.GamePhase, KnownEnums.ViewTargetBlendFunction, DoorClasses.InteractionState,
                DoorClasses.ExploitPreventionAreaState, ExtractionClasses.StateEnum, KnownEnums.ItemContainerSoundState, KnownEnums.ItemEndUseReason,
                KnownEnums.ItemUseEffectPositionSource, KnownEnums.EmoteLocoMode, KnownEnums.EmoteQuickReplyState, KnownEnums.PingBroadcastType,
                KnownEnums.ExperienceRewardSource, KnownEnums.AnnouncementPriority, DownedProtocol.PlayerStateStatusEnum, HatchClasses.InteractionTypeEnum,
                HatchClasses.CollisionEnum],
            Imports.Classes.ToDictionary(entry => entry.Value, entry => entry.Key));
        MapPaths paths = new(gameData.Map);
        UnlockKeys keys = new(gameData.Data.Items);
        Doors = new DoorCatalog(Replication, paths, gameData.Map, keys);
        Ladders = new LadderCatalog(Replication, paths, gameData.Map);
        Extraction = new ExtractionCatalog(Replication, paths, gameData.Map, gameData.Settings);
        Hatches = new HatchCatalog(Replication, paths, gameData.Map, keys);
        Ziplines = new ZiplineCatalog(Replication, paths, gameData.Map);
        Landings = DistantLandingCatalog.Of(Replication, paths, gameData.Map);
    }

    /// <summary>Where the game loop's section times go.</summary>
    public LoopProfile Profile { get; }

    /// <summary>Lightings a raid can use: those of the map's location with a weight.</summary>
    private IReadOnlyList<string> Lightings { get; }

    /// <summary>The prepared raid, if any.</summary>
    public RaidWorld? Current
    {
        get
        {
            lock (_lock)
            {
                return _current;
            }
        }
    }

    internal Func<double> Clock { get; }

    internal WorldImports Imports { get; }

    internal ReplicationContext Replication { get; }

    internal DoorCatalog Doors { get; }

    internal LadderCatalog Ladders { get; }

    internal HatchCatalog Hatches { get; }

    internal ZiplineCatalog Ziplines { get; }

    internal DistantLandingCatalog? Landings { get; }

    internal ExtractionCatalog Extraction { get; }

    internal MapCollision? MapCollision { get; }

    /// <summary>The game data the server loaded at startup.</summary>
    public RaidGameData GameData { get; }

    internal LootSpawnRules LootRules { get; }

    /// <inheritdoc />
    public void Prepare(string matchId, IReadOnlyList<long> players, IReadOnlyList<PlayerLoadout>? loadouts = null, IReadOnlyList<CompactPlayerProfile>? profiles = null,
        IReadOnlyList<PlayerAppearance>? appearances = null)
    {
        ArgumentNullException.ThrowIfNull(matchId);
        (IReadOnlyList<PlayerLoadout> snapshots, IReadOnlyList<CompactPlayerProfile> profileSnapshots, IReadOnlyList<PlayerAppearance>? looks) =
            Party(players, loadouts, profiles, appearances);
        lock (_lock)
        {
            if (_current is { } current)
            {
                if (current.MatchId != matchId || !current.HasParty(players, snapshots, profileSnapshots))
                {
                    throw new WorldPreparationException("Another reservation owns this server");
                }

                // A repeated reservation carries the party's current looks.
                foreach (PlayerAppearance look in looks ?? [])
                {
                    current.UpdateAppearance(look);
                }

                return;
            }

            int seed = _random();
            RaidWorld raid = new(this, matchId, seed, _lighting ?? PickLighting(_random()));
            raid.AddParty(players, snapshots, profileSnapshots, looks);
            _current = raid;
        }
    }

    /// <inheritdoc />
    public void Join(string matchId, IReadOnlyList<long> players, IReadOnlyList<PlayerLoadout>? loadouts = null, IReadOnlyList<CompactPlayerProfile>? profiles = null,
        IReadOnlyList<PlayerAppearance>? appearances = null)
    {
        ArgumentNullException.ThrowIfNull(matchId);
        (IReadOnlyList<PlayerLoadout> snapshots, IReadOnlyList<CompactPlayerProfile> profileSnapshots, IReadOnlyList<PlayerAppearance>? looks) =
            Party(players, loadouts, profiles, appearances);
        lock (_lock)
        {
            if (_current is not { Ended: false } current || current.MatchId != matchId)
            {
                throw new WorldPreparationException("The raid is not running");
            }

            current.AddParty(players, snapshots, profileSnapshots, looks);
        }
    }

    /// <inheritdoc />
    public bool UpdateAppearance(string matchId, PlayerAppearance appearance)
    {
        ArgumentNullException.ThrowIfNull(appearance);
        lock (_lock)
        {
            return _current?.MatchId == matchId && _current.UpdateAppearance(appearance);
        }
    }

    /// <inheritdoc />
    public void Leave(string matchId, IReadOnlyList<long> players)
    {
        ArgumentNullException.ThrowIfNull(players);
        lock (_lock)
        {
            if (_current?.MatchId != matchId)
            {
                return;
            }

            foreach (long id in players)
            {
                _current.Player(id)?.Leave();
            }
        }
    }

    /// <inheritdoc />
    public void Release(string matchId)
    {
        lock (_lock)
        {
            if (_current?.MatchId == matchId)
            {
                _current = null;
            }
        }
    }

    /// <inheritdoc />
    public bool AcceptingPlayers(string matchId)
    {
        lock (_lock)
        {
            return _current is { Ended: false } current && current.MatchId == matchId;
        }
    }

    /// <inheritdoc />
    public bool HasLeft(string matchId, long player)
    {
        lock (_lock)
        {
            return _current?.MatchId == matchId && _current.Player(player) is { Left: true };
        }
    }

    /// <inheritdoc />
    public PlayerRaidEnd? Result(string matchId, long player)
    {
        lock (_lock)
        {
            return _current?.MatchId == matchId && _current.Player(player) is { Left: true } member ? member.End : null;
        }
    }

    /// <inheritdoc />
    public ControlWelcome? WelcomeFor(SessionPrincipal principal) => Raid(principal)?.Raid.Welcome;

    /// <inheritdoc />
    public void Tick(double now) => Current?.Tick(now);

    /// <inheritdoc />
    public IPlayerChannels StartPlayer(SessionPrincipal principal, PlayerLogin login, ChannelIo io)
    {
        ArgumentNullException.ThrowIfNull(login);
        (RaidWorld raid, RaidPlayer member) = Raid(principal) ?? throw new InvalidPacketException("The player has left the raid");
        SpawnPlacement spawn = member.Spawn;
        PlayerChannels channels = new(raid, member, raid.State.PlayerFor(principal, login.UniqueId, spawn.Location, new Rotator(0, spawn.Yaw, 0), member.Inventory, member.Party), login);
        channels.Start(io);
        member.Connect();
        return channels;
    }

    // A party's players, leader first, with their frozen loadouts, profiles and looks.
    private static (IReadOnlyList<PlayerLoadout> Loadouts, IReadOnlyList<CompactPlayerProfile> Profiles, IReadOnlyList<PlayerAppearance>? Appearances) Party(
        IReadOnlyList<long> players, IReadOnlyList<PlayerLoadout>? loadouts, IReadOnlyList<CompactPlayerProfile>? profiles,
        IReadOnlyList<PlayerAppearance>? appearances)
    {
        ArgumentNullException.ThrowIfNull(players);
        if (players.Count == 0 || players.Any(player => player <= 0) || players.Distinct().Count() != players.Count)
        {
            throw new WorldPreparationException("A party needs distinct players");
        }

        try
        {
            return (InventorySnapshots.ForPlayers(players, loadouts), SquadProfiles.ForPlayers(players, profiles), PlayerAppearances.ForPlayers(players, appearances));
        }
        catch (InvalidDataException error)
        {
            throw new WorldPreparationException(error.Message);
        }
    }

    // The raid and the principal's player in it, or null when the raid is gone or the player has left.
    private (RaidWorld Raid, RaidPlayer Player)? Raid(SessionPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);
        RaidWorld? raid = Current;
        if (raid is null)
        {
            return null;
        }

        RaidPlayer member = raid.MatchId == principal.MatchId && raid.Player(principal.UserId) is { } player
            ? player
            : throw new InvalidPacketException("Player does not own this raid");
        return member.Left ? null : (raid, member);
    }

    /// <summary>Lightings a raid of a map can use: those of the map's location with a weight.</summary>
    /// <param name="map">The map's data.</param>
    /// <returns>Their tags, in lookup order.</returns>
    public static IReadOnlyList<string> LightingsOf(MapData map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return [.. map.LightingScenarios.Where(row => row.Weight > 0 && row.FilterTags.Contains(map.GameMode.LocationTag)).Select(row => row.Tag)];
    }

    // A weighted pick among the location's lightings.
    private string PickLighting(int random)
    {
        LightingScenario[] rows = [.. GameData.Map.LightingScenarios.Where(row => Lightings.Contains(row.Tag))];
        double point = random / (double)int.MaxValue * rows.Sum(row => row.Weight);
        foreach (LightingScenario row in rows)
        {
            if (point < row.Weight)
            {
                return row.Tag;
            }

            point -= row.Weight;
        }

        return rows[^1].Tag;
    }
}
