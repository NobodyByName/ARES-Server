using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Identity;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Navigation;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Raid.World.Sight;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Control;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World;

/// <summary>A prepared raid on the server's map: its seed, round, lighting, players, actors, doors, ladders, loot, loose items and ways out.</summary>
public sealed class RaidWorld
{
    // The player services' group in the loop profile.
    private const string PlayerProfileGroup = "player";

    // Height of a character's eyes above its location, in centimetres.
    private const double EyeHeight = 60;

    // How near a hatch or an elevator a character may stand on it, in centimetres, and the vertical speed from which it is
    // in the air instead, in cm/s.
    private const double RaidActorReach = 800;
    private const double AirborneSpeed = 50;

    // How far around a hatch's place, in centimetres, no item starts to fall: it would end up inside the hatch.
    private const double HatchRadius = 220;

    private readonly Lock _lock = new();
    private readonly IReadOnlyList<PlayerStart> _starts;
    private readonly List<RaidPlayer> _players = [];

    // Every packet looks its player up several times.
    private readonly Dictionary<long, RaidPlayer> _playersById = [];
    private readonly List<ArcSpawnObserver> _observers = [];

    // The doors that are a metro station's shutdown barrier, each with its station.
    private readonly (int Door, int Station)[] _barriers;
    private bool _ticked;

    internal RaidWorld(RaidWorlds worlds, string matchId, int seed, string lighting)
    {
        MatchId = matchId;
        Seed = seed;
        GameData = worlds.GameData;
        MapData map = GameData.Map;
        RoundConfiguration round = map.Rounds[seed % map.Rounds.Length];
        Lighting = lighting;
        Welcome = new ControlWelcome(map.MapPackage, map.GameMode.GameModeClass, "");
        LevelPackages = new HashSet<string>([map.MapPackage, .. map.StreamingCells], StringComparer.Ordinal);
        (ActiveDataLayers, IReadOnlyList<string> loadedLayers) = DataLayerNames(map, lighting, round);
        DoorStates = new DoorStates(map.Doors, ActiveDataLayers);
        _starts = Spawns.Eligible(map, round, ActiveDataLayers);
        if (_starts.Count == 0)
        {
            throw new WorldPreparationException("The round has no eligible player start");
        }

        Imports = worlds.Imports;
        Doors = worlds.Doors;
        ExploitAreas = new ExploitAreaStates(Doors.Areas, DoorStates, GameData.Settings.ExploitTrapResetSeconds, ActiveDataLayers);
        ExploitAreaFire = new ExploitAreaFire(Doors.Areas, ExploitAreas, GameData.Data.Names.ThermalDamageTag);
        Ladders = worlds.Ladders;
        Ziplines = worlds.Ziplines;
        Extraction = worlds.Extraction;
        ExtractionStates = new ExtractionStates(Extraction.Points, GameData.Settings);
        _barriers = [.. from door in Doors.Doors
                        let tag = map.Doors[door.Index].MetroTag
                        where tag is not null
                        from point in Extraction.Points
                        where point.Placement.MetroTag == tag
                        select (door.Index, point.Index)];
        Hatches = worlds.Hatches;
        HatchStates = new HatchStates(map.ExtractionHatch, GameData.Settings.HatchOpenSeconds, Hatches.Hatches.Count);
        MultiProbes = worlds.MultiProbes;
        MultiProbeStates = new MultiProbeStates(GameData.ExtractionCapsules.Timed(map.MultiProbeModel), map.MultiProbes, seed, PlayersOutside)
        {
            Downed = player => Player(player)?.Vitals.IsDbno == true,
        };
        Clock = worlds.Clock;
        FramesSection = worlds.Profile.Section(PlayerProfileGroup, "frames");
        FamilySections = worlds.Profile.Sections(PlayerProfileGroup);
        Timer = new RaidTimer(round);
        StartedAt = Clock() - ElapsedAtStart;
        Shutdowns = new ExtractionPointShutdowns(Extraction.Points, ExtractionStates, Timer, round.FirstExtractionShutdown, seed, MultiProbeStates);
        LandingCatalog = worlds.Landings;
        Landings = new DistantLandings(LandingCatalog?.Placement, GameData.DistantLandings, seed, ElapsedAtStart);
        ShutdownSound = round.ExtractionShutdownSound is { } sound ? Imports.Sounds[sound] : 0;
        State = new WorldState(worlds.Replication, Imports, GameData, matchId, seed, Timer);
        ReplicationContext replication = worlds.Replication;
        SightBlockers = new VisibilityBlockerIndex(GameData.VisibilityBlockers, GameData.VisibilityBlockerRadii, ActiveDataLayers);
        Collision = worlds.Collision is { } trees ? new CollisionWorld(trees, ActiveDataLayers) { Air = GameData.AirNavigation, Blockers = SightBlockers } : null;
        LootSpawnRules lootRules = worlds.LootRules.ForRaid(round.ContentQuery, seed);
        Loot = new LootCatalog(GameData, replication, round.ContentQuery, ActiveDataLayers, seed, lootRules, Collision is null ? null : new LootVolumePlacer(Collision, GameData.GroundMesh));
        LootStates = new LootStates(Loot, GameData.Items);
        ulong lootEnd = Loot.Containers.Count == 0 ? 0 : Loot.Containers.Max(container => container.Components.Append(container.Guid).Max());
        Pickups = new WorldPickups(replication, State, GameData.Items, lootEnd + 2, Collision);

        // ARCs fly against the world without foliage: built now, while the raid is prepared, instead of at the first ARC's
        // spawn on the game loop.
        _ = Collision?.WithoutFoliage;
        Experience = new RaidExperience(GameData.Experience.Rules, Player, Clock);
        PlayerDamage = new PlayerDamageLog(Experience);
        Arcs = new WorldArcs(replication, Imports, GameData.ArcMovement, Collision, GameData.ArcDamage, StartedAt, GameData.ArcAwareness, worlds.Profile)
        {
            Players = SensedPlayers,
            Dormancy = true,
            SightBlockers = SightBlockers,
            Shooting = GameData.ArcShooting,
            BulletLanded = hit => ApplyArcBullet(hit),
            Flames = GameData.ArcFlames,
            FlameLanded = ApplyArcFlame,
            GroundData = new ArcGroundData(GameData.ArcGround, GameData.GroundMesh is { } ground ? new GroundNavigation(ground) : null),
            SelfDestructs = new ArcSelfDestructData(GameData.ArcSelfDestruct, GameData.Data.ArcExplosions.ByClass),
            Blast = new ArcBlast(Collision, PlayerStartCapsule.Group),
            BlastLanded = hit => ApplyArcBlast(hit),
            Reinforcement = GameData.ArcReinforcement,
            Pounces = GameData.ArcPounce,
            Grabs = new ArcGrabs(this),
            WreckLoot = new ArcWreckLoot(GameData.ArcLoot, seed),
            Damaged = damage => Experience.ArcDamaged(damage, OwnerOf(damage.Instigator)),
        };
        SightLines sight = new(Collision, SightBlockers);
        Population = new ArcPopulation(GameData.ArcPopulation, round.ContentQuery, seed, Arcs, Collision,
            (place, player) => sight.Clearness(player with { Z = player.Z + EyeHeight }, place, 0) > 0);
        Flares = new WorldFlares(replication, State, GameData.DownedFlare, Collision, seed) { CharacterRoot = CharacterRoot };
        ArcProjectiles = new ProjectileClasses(GameData.Data.ArcWeapons, Imports);
        FirearmProjectiles = new ProjectileClasses(GameData.Data.Items.Firearms.Select(firearm => firearm.Projectile).OfType<FirearmProjectile>(), Imports);
        Rounds = new LaunchedRounds(Arcs, Collision, PlayerStartCapsule.Group, GameData.PlayerHitZones, SensedPlayers, ApplyRound);
        BulletHits.Sink = new ArcHitReactions(Arcs, GameData.BulletImpacts, Shooter, hit => ApplyPlayerBullet(hit));
        LooseLoot = LooseLoot.Roll(GameData.LooseRolls, map.LooseItemSockets, lootRules, GameData.LootRules, ActiveDataLayers, seed, Collision,
            GameData.Items.PickupBodies);
        LooseLoot.Place(Pickups);
        Channels = new ChannelLayout(Imports.GlobalActors.Count, Doors.Doors.Count, Ladders.Ladders.Count, Extraction.Points.Count, MaxPlayers, Doors.Areas.Count, Ziplines.Lines.Count,
            Hatches.Hatches.Count, MultiProbes.Consoles.Count, MultiProbes.Consoles.Count * MultiProbeStates.CapsulesPerPoint);

        // The map places its playable area inactive. Each client puts up the area's invisible walls once it is active.
        PlayableArea = new StaticWorldActor(ChannelLayout.PlayableArea, Imports.PlayableAreaGuid, ClassPaths.PlayableAreaLimiter,
            [replication.Encode(ClassPaths.PlayableAreaLimiter, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.PlayableAreaActive] = true,
            })]);
        StaticActors =
        [
            new StaticWorldActor(ChannelLayout.LevelScript, Imports.LevelScriptGuid, map.World.LevelScriptClass, [replication.Encode(ClassPaths.PioneerLevelScript, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.SelectedLighting] = new GameplayTag(lighting),
            })]),
            DataLayers(replication, Imports.DataLayersGuid, ActiveDataLayers, loadedLayers),

            // One in a cell opens for each player once their client has loaded the cell.
            .. (StaticWorldActor[])(Imports.PlayableArea.Level == map.MapPackage ? [PlayableArea] : []),

            // The game spawns these on both sides with stable names; replicating them gives the client its
            // usual simulated-proxy roles over them.
            .. Imports.GlobalActors.Select((actor, index) => new StaticWorldActor(
                Channels.Globals.Channel(index),
                actor.Guid,
                actor.Actor.Class,
                [replication.Encode(actor.Actor.Class, new Dictionary<string, object?> { [PropertyNames.Role] = (ulong)NetRole.Authority, [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy })])),
        ];
        SpawnedActors = [State.GameStateActor(ChannelLayout.GameState, Loot.WorldItemClassBits)];
    }

    /// <summary>Match id of the reservation.</summary>
    public string MatchId { get; }

    /// <summary>The game data the raid runs on.</summary>
    public RaidGameData GameData { get; }

    /// <summary>Every player of the raid has left it.</summary>
    public bool Ended
    {
        get
        {
            lock (_lock)
            {
                return _players.Count > 0 && _players.TrueForAll(player => player.Left);
            }
        }
    }

    /// <summary>Frees every container, wreck, body and pod a player still holds and stops their knockouts, whatever their own state says.</summary>
    /// <param name="player">The player's user id.</param>
    internal void ReleaseHolds(long player)
    {
        LootStates.ReleaseAll(player);
        Arcs.WreckLoot?.ReleaseAll(player);

        // A capsule that is leaving takes its players along, whose pods stay theirs.
        if (!Leaving(player))
        {
            MultiProbeStates.Vacate(player, WorldSeconds(Clock()));
        }

        foreach (RaidPlayer other in Players)
        {
            other.Body?.Release(player);
            other.Vitals.InterruptKnockout(player);
        }
    }

    /// <summary>The raid's players, in the order their parties joined.</summary>
    public IReadOnlyList<RaidPlayer> Players
    {
        get
        {
            lock (_lock)
            {
                return [.. _players];
            }
        }
    }

    // What the bullet hits' reactions know of the shooter: the character's id, where the character is and the component
    // ARCs target.
    private ArcShooter? Shooter(BulletHit hit)
    {
        if (Player(hit.Shooter) is not { } player)
        {
            return null;
        }

        WorldPlayer? world = State.FindPlayer(player.Id);
        return new ArcShooter(world?.Pawn ?? 0, player.Motion?.Motion.Position, world?.AiTarget ?? 0, player.Vanished)
        {
            Weapons = player.Weapons,
        };
    }

    // The user id of the player whose character has a network id; null when none has.
    private long? OwnerOf(uint pawn) => pawn == 0 ? null : Players.FirstOrDefault(player => State.FindPlayer(player.Id)?.Pawn == pawn)?.Id;

    // The player whose character is a target component; null when none is, or it left the raid or vanished.
    internal RaidPlayer? PlayerOf(ulong target) =>
        Players.FirstOrDefault(player => State.FindPlayer(player.Id) is { } world && world.AiTarget == target) is { Left: false, Departed: false, Vanished: false } found ? found : null;

    // What ARCs perceive of the characters in the raid: those whose movement is known, that have not left and have not
    // vanished, with their life state (ARCs drop downed and dead ones).
    private List<ArcSensedPlayer> SensedPlayers()
    {
        List<ArcSensedPlayer> sensed = [];
        foreach (RaidPlayer player in Players)
        {
            if (player is not { Left: false, Departed: false, Vanished: false, Motion: { } motion } || State.FindPlayer(player.Id) is not { AiTarget: not 0 } world)
            {
                continue;
            }

            (Vector3D position, Vector3D velocity, _, CharacterState? character, _) = motion.Motion;
            bool crouched = character is { } state && (state.Stance == CharacterStance.Crouch || state.MovementStance == CharacterStance.Crouch);
            ArcSensedPlayer sensedPlayer = new(world.AiTarget, position, velocity, character?.Stance ?? CharacterStance.Stand, crouched,
                character?.MovementLocomotion ?? LocoMode.Still, player.SpawnedAt);
            sensed.Add(sensedPlayer with { Status = player.Vitals.Status });
        }

        return sensed;
    }

    /// <summary>
    /// Lands an ARC's bullet on the player it reached (<see cref="WorldArcs.BulletLanded"/>): the weapon's damage on the zone
    /// at the bullet's height on the capsule, through <see cref="PlayerDamage"/>, and the stun of a weapon whose bullets carry
    /// it (<see cref="PlayerElectrification"/>), which only a player still up takes. A player who left the raid, left it with
    /// an elevator or vanished meanwhile takes nothing.
    /// </summary>
    /// <param name="hit">The bullet.</param>
    /// <returns>What the hit did; null when it landed on no one or its weapon deals no damage.</returns>
    public PlayerDamageOutcome? ApplyArcBullet(ArcBulletHit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        RaidPlayer? player = Players.FirstOrDefault(candidate => State.FindPlayer(candidate.Id) is { } world && world.AiTarget == hit.Target);
        if (player is not { Left: false, Departed: false, Vanished: false } || GameData.PlayerHitZones.ArcWeaponHit(hit.Weapon, hit.HeightFraction) is not { } damage)
        {
            return null;
        }

        PlayerHitSource shown = new(hit.ArcGuid, hit.Arc, hit.Weapon.Ability.ProjectileClass, hit.Muzzle, hit.Impact, hit.Normal, GameData.Data.Names.BulletDamageTag);
        PlayerDamageOutcome outcome = PlayerDamage.Apply(player, damage, string.Create(CultureInfo.InvariantCulture, $"{hit.Class.Name} {hit.Arc}"), shown);
        if (hit.Weapon.Ability.DamageEffects.Contains(ElectrifiedEffects.Stun.EffectClass, StringComparer.Ordinal))
        {
            player.Electrification.Electrify(WorldSeconds(Clock()));
        }

        return outcome;
    }

    /// <summary>
    /// Sets a player in an ARC's flame on fire (<see cref="WorldArcs.FlameLanded"/>), or keeps them burning: the damage comes
    /// from the burn (<see cref="PlayerBurning"/>). A player who left the raid, left it with an elevator or vanished
    /// meanwhile does not burn.
    /// </summary>
    /// <param name="hit">The flame and who is in it.</param>
    public void ApplyArcFlame(ArcFlameHit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        RaidPlayer? player = Players.FirstOrDefault(candidate => State.FindPlayer(candidate.Id) is { } world && world.AiTarget == hit.Target);
        if (player is not { Left: false, Departed: false, Vanished: false }
            || BurningEffects.All.FirstOrDefault(burn => burn.Definition.EffectClass == hit.Flame.DamageEffect) is not { } effect)
        {
            return;
        }

        PlayerHitSource shown = new(hit.Arc.Guid, hit.Arc.Index, null, hit.Muzzle, hit.Impact, hit.Normal, GameData.Data.Names.ThermalDamageTag);
        player.Burning.Apply(effect, new BurnSource(string.Create(CultureInfo.InvariantCulture, $"{hit.Arc.Class.Name} {hit.Arc.Index} flame"), shown)
        {
            ExtraDamage = hit.Profile.ShieldBypass > 0 ? [new PlayerDamagePart(ArcDamageType.ArmorBypass, hit.Profile.ShieldBypass)] : [],
        }, WorldSeconds(Clock()));
    }

    /// <summary>
    /// Lands an ARC's explosion on a player it reached (<see cref="WorldArcs.BlastLanded"/>), through
    /// <see cref="PlayerDamage"/>. A player who left the raid, left it with an elevator or vanished meanwhile takes nothing.
    /// </summary>
    /// <param name="hit">The explosion and what the player takes of it.</param>
    /// <returns>What the hit did; null when it landed on no one.</returns>
    public PlayerDamageOutcome? ApplyArcBlast(ArcBlastLanding hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        RaidPlayer? player = Players.FirstOrDefault(candidate => State.FindPlayer(candidate.Id) is { } world && world.AiTarget == hit.Player.Target);
        if (player is not { Left: false, Departed: false, Vanished: false })
        {
            return null;
        }

        Vector3D toward = hit.Player.Direction;
        PlayerHitSource shown = new(hit.Arc.Guid, hit.Arc.Index, null, hit.Origin, hit.Origin, new Vector3D(-toward.X, -toward.Y, -toward.Z), GameData.Data.Names.ExplosiveDamageTag);
        return PlayerDamage.Apply(player, hit.Player.Hit, string.Create(CultureInfo.InvariantCulture, $"{hit.Arc.Class.Name} {hit.Arc.Index} explosion"), shown);
    }

    /// <summary>
    /// Lands a player's bullet on another player's character (<see cref="BulletHitTarget.Player"/>): the damage of the
    /// shot over the distance from the shooter's character, on the zone and multiplier of the hit bone
    /// (<see cref="PlayerHitZones.ShotHit"/>), through the victim's shield and the player damage rules
    /// (<see cref="PlayerDamage"/>). Squadmates hurt each other like anyone else. A victim who left the raid, left it with an
    /// elevator or vanished takes nothing, and neither does anyone from a shooter without a firearm or a gun that deals no
    /// damage.
    /// </summary>
    /// <param name="hit">The accepted bullet hit on a player.</param>
    /// <returns>What the hit did; null when it landed on no one or its gun deals no damage.</returns>
    public PlayerDamageOutcome? ApplyPlayerBullet(BulletHit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        if (Player(hit.Victim) is not { Left: false, Departed: false, Vanished: false } victim || Shooter(hit) is not { } who
            || hit.Shot is not { Damage: { Damage.Physical: > 0 } damage } shot)
        {
            return null;
        }

        Vector3D origin = who.Location ?? hit.TraceStart;
        double distance = (Double3.From(hit.ImpactPoint) - Double3.From(origin)).Length();
        double falloff = ArcDamageCalculator.Falloff(GameData.ArcDamage.Rules, damage, distance);
        PlayerHit playerHit = GameData.PlayerHitZones.ShotHit(damage, hit.Hit.BoneName.Text, falloff);
        PlayerHitSource shown = new(who.Pawn, null, null, origin, hit.ImpactPoint, hit.Hit.ImpactNormal, GameData.Data.Names.BulletDamageTag);
        Ignite(victim, hit.Shooter, shot, shown);
        return PlayerDamage.Apply(victim, playerHit, string.Create(CultureInfo.InvariantCulture, $"player {hit.Shooter} ({shot.Firearm})"), shown,
            attacker: hit.Shooter, bone: hit.Hit.BoneName.Text);
    }

    // Sets a player on fire when the shot that hit them does.
    private void Ignite(RaidPlayer victim, long shooter, FiredShot shot, PlayerHitSource shown)
    {
        if (shot.Burn is not { } burn)
        {
            return;
        }

        string fire = string.Create(CultureInfo.InvariantCulture, $"player {shooter} ({shot.Firearm} fire)");
        BurnSource source = new(fire, shown with { DamageTag = GameData.Data.Names.ThermalDamageTag })
        {
            Attacker = shooter,
        };
        _ = victim.Burning.Apply(burn, source, WorldSeconds(Clock()));
    }

    /// <summary>What a client's hit on an object landed on.</summary>
    /// <param name="shooter">The shooting player's id, who cannot hit themself.</param>
    /// <param name="actor">The object's network id; 0 for none.</param>
    /// <returns>The ARC, or the user id of the other player whose character it is; neither when it is anything else.</returns>
    internal (WorldArc? Arc, long Victim) HitBody(long shooter, ulong actor)
    {
        WorldArc? arc = actor == 0 ? null : Arcs.All.FirstOrDefault(candidate => candidate.Guid == actor);
        return (arc, arc is not null || actor == 0 ? 0 : Players.FirstOrDefault(other => other.Id != shooter && State.FindPlayer(other.Id)?.Pawn == actor)?.Id ?? 0);
    }

    // The pellets of a player's energy shotgun hit ARCs and players: a bullet hit for each of them. The client says how
    // far the pellets went, not their directions, so a hit lies on the shot's middle line. The parts of one body it names
    // share the full damage of the shot.
    private void Strike(RaidPlayer player, PelletStrike strike)
    {
        Dictionary<ulong, int> landed = [];
        foreach (PelletTarget target in strike.Hits.Targets)
        {
            (WorldArc? arc, long victim) = HitBody(player.Id, target.Actor);
            int before = landed.GetValueOrDefault(target.Actor);
            if ((arc is null && victim == 0) || strike.Shot.Together(target.Pellets, before) is not { } shot)
            {
                continue;
            }

            landed[target.Actor] = before + target.Pellets;
            string? bone = target.Part is not { } part ? null
                : arc is not null ? Arcs.Health(arc)?.Model.Parts.ElementAtOrDefault(part)?.Bone
                : GameData.PlayerHitZones.BoneName(part);
            Double3 from = Double3.From(strike.Aim.From);
            Double3 direction = Double3.From(strike.Aim.Direction);
            Vector3D at = (from + (direction * (target.Distance * strike.Range))).ToVector3D();
            HitResult hit = new()
            {
                BlockingHit = true,
                Location = at,
                ImpactPoint = at,
                ImpactNormal = (direction * -1).ToVector3D(),
                TraceStart = strike.Aim.From,
                TraceEnd = (from + (direction * strike.Range)).ToVector3D(),
                HitObject = ActorInstanceHandle.Of(target.Actor),
                BoneName = new NetworkName(bone ?? "", 0),
            };
            BulletHits.Add(new BulletHit(player.Id, nameof(PelletHits), strike.Shot.FirstProjectile, arc is not null ? BulletHitTarget.Arc : BulletHitTarget.Player,
                target.Actor, arc, hit, (float)((1 - target.Distance) * strike.Range), null, Clock(), victim)
            {
                Shot = shot,
            });
        }
    }

    // The ARCs around hear a player's shot, from as far as the gun carries. Nobody hears a vanished player.
    private void HearShot(RaidPlayer player, FiredShot shot)
    {
        if (player is { Vanished: false, Motion.Motion.Position: var from } && State.FindPlayer(player.Id) is { } world)
        {
            Arcs.HearShot(world.AiTarget, from, shot.Reach, Clock());
        }
    }

    // A player's launcher fires a round, which flies from where their client aims it.
    private void Launch(RaidPlayer player, FiredShot shot, WeaponAim aim)
    {
        WorldPlayer? world = State.FindPlayer(player.Id);
        Vector3D from = player.Motion?.Motion.Position ?? aim.From;
        Rounds.Launch(new RoundShooter(player.Id, checked((uint)(world?.Pawn ?? 0)), world?.AiTarget ?? 0, from, player.Vanished), shot, aim, Clock());
    }

    // Lands a launcher's round on the player it hit, straight or with its explosion, through the player damage rules. The
    // shooter's own explosion hurts them like anyone else, without counting as an attack.
    private void ApplyRound(RoundPlayerHit hit)
    {
        RaidPlayer? player = Players.FirstOrDefault(candidate => State.FindPlayer(candidate.Id) is { } world && world.AiTarget == hit.Target);
        if (player is not { Left: false, Departed: false, Vanished: false })
        {
            return;
        }

        PlayerHitSource shown = new(hit.Shooter.Pawn, null, null, hit.Origin, hit.Impact, hit.Normal,
            hit.Exploded ? GameData.Data.Names.ExplosiveDamageTag : GameData.Data.Names.BulletDamageTag);
        PlayerDamage.Apply(player, hit.Hit, string.Create(CultureInfo.InvariantCulture, $"player {hit.Shooter.Id} ({hit.Shot.Firearm}{(hit.Exploded ? " explosion" : "")})"), shown,
            attacker: hit.Shooter.Id == player.Id ? null : hit.Shooter.Id);
    }

    /// <summary>A player of the raid.</summary>
    /// <param name="id">User id.</param>
    /// <returns>The player, or null when not in this raid.</returns>
    public RaidPlayer? Player(long id)
    {
        lock (_lock)
        {
            return _playersById.GetValueOrDefault(id);
        }
    }

    /// <summary>Session seed.</summary>
    public int Seed { get; }

    /// <summary>Lighting tag.</summary>
    public string Lighting { get; }

    /// <summary>Names of the active data layers: lighting, game mode, round content and those active from the start.</summary>
    public IReadOnlyList<string> ActiveDataLayers { get; }

    /// <summary>The world's static exports.</summary>
    public WorldImports Imports { get; }

    /// <summary>The map doors.</summary>
    public DoorCatalog Doors { get; }

    /// <summary>The map ladders.</summary>
    public LadderCatalog Ladders { get; }

    /// <summary>The map's rideable ziplines.</summary>
    public ZiplineCatalog Ziplines { get; }

    /// <summary>The loot containers of this raid.</summary>
    public LootCatalog Loot { get; }

    /// <summary>The raid's static collision (base map and active data layers), or null when the map has none.</summary>
    public CollisionWorld? Collision { get; }

    /// <summary>The bushes and tree canopies that block AI sight in the raid (base map and active data layers).</summary>
    private VisibilityBlockerIndex SightBlockers { get; }

    /// <summary>The extraction points: elevators, metro stations and airshafts.</summary>
    public ExtractionCatalog Extraction { get; }

    /// <summary>State of this raid's extraction points.</summary>
    public ExtractionStates ExtractionStates { get; }

    /// <summary>When the raid's extraction points shut down.</summary>
    public ExtractionPointShutdowns Shutdowns { get; }

    /// <summary>The sound of the warnings of an extraction point's shutdown (<see cref="WorldImports.Sounds"/>), or 0 for none.</summary>
    public ulong ShutdownSound { get; }

    /// <summary>The raider hatches.</summary>
    public HatchCatalog Hatches { get; }

    /// <summary>Raider hatch state of this raid.</summary>
    public HatchStates HatchStates { get; }

    /// <summary>The MultiProbe extraction points.</summary>
    public MultiProbeCatalog MultiProbes { get; }

    /// <summary>State of this raid's MultiProbe extraction points and their capsules.</summary>
    public MultiProbeStates MultiProbeStates { get; }

    /// <summary>
    /// The players still in the raid (not left, not departed with an extraction point, not dead; a downed one counts) whose
    /// last reported location is inside an extraction zone.
    /// </summary>
    /// <param name="index">The extraction point's index.</param>
    /// <returns>Their user ids.</returns>
    public IReadOnlyList<long> PlayersInside(int index)
    {
        ExtractionPoint point = Extraction.Points[index];
        return [.. Players.Where(player => player is { Left: false, Departed: false, Vitals.IsDead: false, Motion: { } motion } && point.Contains(motion.Motion.Position))
            .Select(player => player.Id)];
    }

    /// <summary>The current world locations of the players still in the raid.</summary>
    /// <returns>Their last reported locations.</returns>
    private IEnumerable<Vector3D> PlayerLocations() =>
        Players.Where(player => player is { Left: false, Departed: false, Motion: not null }).Select(player => player.Motion!.Motion.Position);

    /// <summary>Door state of this raid.</summary>
    public DoorStates DoorStates { get; }

    /// <summary>The map's distant ARC activity actor, or null when the game data has none.</summary>
    public DistantLandingCatalog? LandingCatalog { get; }

    /// <summary>The big landings of this raid's last minutes.</summary>
    public DistantLandings Landings { get; }

    /// <summary>The locked rooms' exploit prevention areas of this raid.</summary>
    public ExploitAreaStates ExploitAreas { get; }

    /// <summary>What burns the players in a firing exploit prevention area. Called on the game loop only.</summary>
    private ExploitAreaFire ExploitAreaFire { get; }

    /// <summary>Loot container contents of this raid.</summary>
    public LootStates LootStates { get; }

    /// <summary>The loose items the raid placed on the map's sockets at its start (the first pickups).</summary>
    public LooseLoot LooseLoot { get; }

    /// <summary>The item stacks lying in this raid.</summary>
    public WorldPickups Pickups { get; }

    /// <summary>The ARCs in the raid.</summary>
    public WorldArcs Arcs { get; }

    /// <summary>What spawns the raid's ARCs on its own and brings killed ones back; only server ticks advance it.</summary>
    public ArcPopulation Population { get; }

    /// <summary>The flares the raid's downed raiders fired.</summary>
    public WorldFlares Flares { get; }

    /// <summary>The projectile classes the ARCs' bullets name.</summary>
    public ProjectileClasses ArcProjectiles { get; }

    /// <summary>The projectile classes the players' shots name.</summary>
    public ProjectileClasses FirearmProjectiles { get; }

    /// <summary>The rounds the players' launchers fired. Called on the game loop only.</summary>
    public LaunchedRounds Rounds { get; }

    /// <summary>The bullet hits the raid's players reported.</summary>
    public BulletHits BulletHits { get; } = new();

    /// <summary>
    /// Where damage to the raid's players goes through: it applies each hit to the player's vitals and logs it. Called on the
    /// game loop only.
    /// </summary>
    public PlayerDamageLog PlayerDamage { get; }

    /// <summary>Who earns experience for what happens in the raid. Called on the game loop only.</summary>
    public RaidExperience Experience { get; }

    /// <summary>Where the raid's players' healing is logged. Written on the game loop only.</summary>
    public PlayerHealingLog HealingLog { get; } = new();

    /// <summary>Where the raid's players' life steps (downed, death, the death exit) are logged. Written on the game loop only.</summary>
    public PlayerLifeLog LifeLog { get; } = new();

    /// <summary>Most players the raid can hold: one per spawn point of its eligible player starts.</summary>
    private int MaxPlayers => _starts.Sum(start => start.SpawnPoints.Count);

    /// <summary>Which actor channel carries what for the raid's connections.</summary>
    public ChannelLayout Channels { get; }

    /// <summary>Server actors of this raid.</summary>
    public WorldState State { get; }

    /// <summary>Map actors replicated before the player actors.</summary>
    public IReadOnlyList<StaticWorldActor> StaticActors { get; }

    /// <summary>The playable area; one of <see cref="StaticActors"/> when the map's persistent level places it.</summary>
    public StaticWorldActor PlayableArea { get; }

    /// <summary>Spawned world actors replicated before the player actors.</summary>
    public IReadOnlyList<SpawnedWorldActor> SpawnedActors { get; }

    /// <summary>
    /// Adds a party: it spawns at a group start of its own, one spawn point each in party order. The first party gets
    /// the start the seed selects, each later one the next start.
    /// </summary>
    internal void AddParty(IReadOnlyList<long> players, IReadOnlyList<PlayerLoadout> loadouts, IReadOnlyList<CompactPlayerProfile> profiles,
        IReadOnlyList<PlayerAppearance>? appearances)
    {
        lock (_lock)
        {
            if (_players.Exists(player => players.Contains(player.Id)))
            {
                throw new WorldPreparationException("A player of the party is already in this raid");
            }

            int party = _players.Select(player => player.Party[0]).Distinct().Count();
            if (party >= _starts.Count)
            {
                throw new WorldPreparationException("The raid has no free player start");
            }

            PlayerStart start = _starts[(Seed + party) % _starts.Count];
            if (players.Count > start.SpawnPoints.Count)
            {
                throw new WorldPreparationException("The party is larger than its player start");
            }

            long[] members = [.. players];
            RaidPlayer[] added = [.. players.Select((id, slot) => new RaidPlayer(GameData, id, LoadoutOf(loadouts, id)
                ?? throw new WorldPreparationException("A player of the party has no loadout"), profiles, Spawns.Place(start, slot), HealingLog,
                () => WorldSeconds(Clock()), Clock)
            {
                Appearance = appearances?.FirstOrDefault(appearance => appearance.UserId == id),
                Party = members,
            })];
            foreach (RaidPlayer player in added)
            {
                player.Weapons.Fired = shot => HearShot(player, shot);
                player.Weapons.Launched = (shot, aim) => Launch(player, shot, aim);
                player.Weapons.Struck = strike => Strike(player, strike);
                player.Vitals.StatusChanged += status => FireFlare(player, status);
                LifeLog.Watch(player, () => WorldSeconds(Clock()));
                _playersById.TryAdd(player.Id, player);
            }

            _players.AddRange(added);
        }
    }

    // A raider going down fires a flare from their character (behind the flare cooldown); one whose character has not
    // spawned yet fires none.
    private void FireFlare(RaidPlayer player, PlayerStateStatus status)
    {
        if (status == PlayerStateStatus.Dbno && State.FindPlayer(player.Id) is { Pawn: not 0 } world && CharacterRoot(player.Id) is { } root)
        {
            _ = Flares.Fire(player.Id, world.Pawn, root, Clock());
        }
    }

    // Where a raider's character is: its capsule centre, half a capsule above the feet its movement reports, else its
    // spawn point (a capsule centre); null for a player not in the raid.
    private Vector3D? CharacterRoot(long id)
    {
        if (Player(id) is not { } player)
        {
            return null;
        }

        return player.Motion?.Motion.Position is { } feet ? feet with { Z = feet.Z + PlayerStartCapsule.Group.HalfHeight } : player.Spawn.Location;
    }

    /// <summary>Whether a party is already in this raid with the same loadouts and profiles; looks may change during a raid.</summary>
    internal bool HasParty(IReadOnlyList<long> players, IReadOnlyList<PlayerLoadout> loadouts, IReadOnlyList<CompactPlayerProfile> profiles) =>
        players.All(id => Player(id) is { } player && LoadoutOf(loadouts, id) is { } loadout && InventorySnapshots.Same(player.Loadout, loadout)
            && player.Profiles.SequenceEqual(profiles));

    // The loadout reserved for a player: loadouts are keyed by user id, not by party order.
    private static PlayerLoadout? LoadoutOf(IReadOnlyList<PlayerLoadout> loadouts, long userId) =>
        loadouts.FirstOrDefault(loadout => loadout.UserId == userId);

    /// <summary>Replaces a player's look (<see cref="RaidPlayer.Appearance"/>).</summary>
    /// <param name="appearance">The new look, keyed by its user id.</param>
    /// <returns>Whether the player is in this raid.</returns>
    internal bool UpdateAppearance(PlayerAppearance appearance)
    {
        if (Player(appearance.UserId) is not { } player)
        {
            return false;
        }

        player.Appearance = appearance;
        return true;
    }

    /// <summary>Level packages the client may report: the map and its streaming cells.</summary>
    public IReadOnlySet<string> LevelPackages { get; }

    /// <summary>Monotonic clock in seconds.</summary>
    public Func<double> Clock { get; }

    /// <summary>The raid's session timer: the time left before it ends. Used on the game loop only.</summary>
    public RaidTimer Timer { get; }

    /// <summary>
    /// Advances what the whole raid shares once per server tick, before the tick's player services: the ARCs, then the
    /// extraction capsules, the downed players' bleed and the raid's end, then flares, pickups, doors, trap areas, hatches
    /// and extraction points. From the first tick on, player services no longer advance them. Then the ARCs that are due
    /// spawn.
    /// </summary>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Tick(double now)
    {
        _ticked = true;
        AdvanceShared(now);
        Populate(now);
    }

    private void AdvanceShared(double now)
    {
        double world = WorldSeconds(now);
        Arcs.Advance(now);
        Rounds.Advance(now);
        AdvancePlayers(now);
        Flares.Advance(now);
        Pickups.Advance(world);
        DoorStates.Advance(now);
        ExploitAreas.Advance(now, PlayerLocations());
        HatchStates.Advance(world);
        ExtractionStates.Advance(world, PlayersInside);
    }

    /// <summary>Where a player's character lets go of an item (see <see cref="WorldPickups.Drop"/>).</summary>
    /// <param name="player">The player.</param>
    /// <param name="feet">The character's feet.</param>
    /// <param name="yaw">Its facing, in degrees.</param>
    /// <returns>The place the item falls from.</returns>
    public PickupRelease Release(RaidPlayer player, Vector3D feet, double yaw)
    {
        // The hatches and the extraction points (an elevator's floor, a train) are not in the map collision; a character in
        // the air stands on neither.
        bool standing = Math.Abs(player.Motion?.Motion.Velocity.Z ?? 0) < AirborneSpeed;
        PickupRelease release = new(feet, PlayerStartCapsule.Group.HalfHeight, yaw);
        return release with
        {
            OnRaidActor = standing
                && (Hatches.Hatches.Any(hatch => Within(hatch, feet, RaidActorReach))
                    || Extraction.Points.Any(point => Apart(point.Placement.Location, feet) <= RaidActorReach || point.Contains(feet))
                    || MultiProbeStates.Near(feet, RaidActorReach)),
            Blocked = Hatches.Hatches.Any(hatch => Within(hatch, release.Ahead, HatchRadius)),
        };

        static bool Within(Hatch hatch, Vector3D place, double distance) => Apart(hatch.Placement.Location, place) <= distance;

        static double Apart(Vector3D left, Vector3D right) => (Double3.From(left) - Double3.From(right)).Length();
    }

    // Spawns ARCs around the living players in the raid. Its waves follow the time left as players see it, so nothing spawns
    // in the grace period.
    private void Populate(double now)
    {
        _observers.Clear();
        foreach (RaidPlayer player in Players)
        {
            if (player is { Left: false, Departed: false, Vitals.IsDead: false, Motion: { } motion })
            {
                _observers.Add(new ArcSpawnObserver(motion.Motion.Position, motion.Motion.Velocity));
            }
        }

        Population.Advance(now, Timer.Started ? Timer.Elapsed(now) : null, Timer.Started ? Timer.DisplayedTimeLeft(now) : null, _observers);
    }

    /// <summary>
    /// Advances what the raid shares to a player service's time in a raid that no server tick drives (served without
    /// ticks).
    /// </summary>
    /// <param name="now">Raid clock, in seconds.</param>
    internal void AdvanceWithoutTicks(double now)
    {
        if (!_ticked)
        {
            AdvanceShared(now);
        }
    }

    // Runs the bleed of the players still in the raid up to the time. The character of a player who left the raid without
    // extracting is killed where it stands: it stays as their body. So is every character still in the raid once it is
    // over: when its extraction points are all shut down, or at the end of its grace period.
    private void AdvancePlayers(double now)
    {
        double world = WorldSeconds(now);
        MultiProbeStates.Advance(world);
        Shutdowns.Advance(Timer.DisplayedTimeLeft(now), world);
        foreach ((int door, int station) in _barriers)
        {
            DoorStates.SetRaised(door, ExtractionStates.Get(station).State != ExtractionState.Disabled);
        }

        bool over = Shutdowns.OverFor(world) >= GameData.DistantLandings.DeathDelaySeconds || Timer.Expired(now);
        if (Timer.Started && !over)
        {
            Landings.Advance(Timer.DisplayedTimeLeft(now), world, LandingWitnesses());
        }

        foreach (RaidPlayer player in Players)
        {
            switch (player)
            {
                case { Left: false, Departed: false, SpawnedAt: not null, Vitals.IsDead: false } when over && !Leaving(player.Id):
                    player.Vitals.Kill(PlayerDeathCause.TimeExpired);
                    break;
                case { Left: false, Departed: false }:
                    player.Vitals.Advance(world);
                    ExploitAreaFire.Advance(player, world);
                    player.Burning.Advance(world, (hit, source) => Burn(player, hit, source));
                    player.Regeneration?.Advance(world);
                    break;
                case { Left: true, LeavesBody: true, Vitals.IsDead: false }:
                    player.Vitals.Kill(PlayerDeathCause.Abandoned);
                    break;
            }
        }
    }

    // One execution of a burn: it lands where the character is.
    private void Burn(RaidPlayer player, PlayerHit hit, BurnSource source) => PlayerDamage.Apply(player, hit, source.Name,
        source.Shown with { ImpactLocation = player.Motion?.Motion.Position ?? source.Shown.ImpactLocation }, attacker: source.Attacker);

    // Who can see a landing: the players whose movement is known and who are still in the raid, dead ones included.
    private IEnumerable<LandingWitness> LandingWitnesses()
    {
        foreach (RaidPlayer player in Players)
        {
            if (player is { Left: false, Departed: false, Motion.Motion: var motion })
            {
                yield return new LandingWitness(player.Id, motion.Position);
            }
        }
    }

    /// <summary>
    /// Whether a way out takes a player along whatever their client still does: they are alive inside an extraction point
    /// whose doors are closing or closed, in a pod of a MultiProbe capsule that has lifted off (guess 14,
    /// docs/content-files/extraction-capsules.md), or through a hatch.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="now">Clock reading.</param>
    /// <returns>True for a player on their way out of the raid.</returns>
    public bool TakenAlong(RaidPlayer player, double now)
    {
        ArgumentNullException.ThrowIfNull(player);
        double world = WorldSeconds(now);
        ExtractionStates.Advance(world, PlayersInside);
        HatchStates.Advance(world);
        MultiProbeStates.Advance(world);
        return !player.Vitals.IsDead && Leaving(player.Id);
    }

    // Whether a player is on their way out of the raid: inside an extraction point that is closing or has left, in a
    // MultiProbe capsule that left, or through a hatch.
    private bool Leaving(long player) => HatchStates.Departure(player) is not null || MultiProbeStates.Leaving(player)
        || Extraction.Points.Any(point => ExtractionStates.Departure(point.Index)?.Players.Contains(player) == true
            || (ExtractionStates.Get(point.Index).State == ExtractionState.Closing && PlayersInside(point.Index).Contains(player)));

    // The players still in the raid whose capsule touches the sphere around a leaving MultiProbe capsule: whoever rides on
    // its outside. The sphere is where the capsule's flight has taken it by the time it extracts them.
    private IReadOnlyList<long> PlayersOutside(MultiProbeCapsule capsule)
    {
        MultiProbeModel model = GameData.Map.MultiProbeModel!;
        Double3 centre = Double3.From(capsule.Spot.Location) + Double3.From(capsule.Spot.Rotation.Rotate(model.OutsideCenter));
        PlayerStartCapsule body = PlayerStartCapsule.Group;
        return [.. from player in Players
                   where player is { Left: false, Departed: false, Vitals.IsDead: false, Motion: not null } && Touches(player.Motion.Motion.Position)
                   select player.Id];

        bool Touches(Vector3D feet)
        {
            Vector3D nearest = feet with { Z = Math.Clamp(centre.Z, feet.Z + body.Radius, feet.Z + (2 * body.HalfHeight) - body.Radius) };
            return (Double3.From(nearest) - centre).Length() <= model.OutsideRadius + body.Radius;
        }
    }

    /// <summary>The players' input frame service in the loop profile.</summary>
    internal LoopProfile.Timed FramesSection { get; }

    /// <summary>The players' family services in the loop profile, one section per family type.</summary>
    internal LoopProfile.TypeSections FamilySections { get; }

    /// <summary>The raid's world time (seconds since it was prepared) at a clock reading.</summary>
    /// <param name="now">Clock reading.</param>
    /// <returns>World time in seconds.</returns>
    public double WorldSeconds(double now) => Math.Max(0, now - StartedAt);

    // When the raid was prepared, on Clock: the start of its world time. Earlier by ElapsedAtStart.
    private double StartedAt { get; }

    // Seconds the raid has already run when it starts (RaidSettings.StartElapsedSeconds), its displayed time at most.
    private double ElapsedAtStart => Math.Min(GameData.Settings.StartElapsedSeconds, Timer.Length - Timer.GracePeriod);

    /// <summary>Starts the raid's timer, with the time the raid has already run gone from it; does nothing once it runs.</summary>
    /// <param name="now">Clock reading.</param>
    public void StartTimer(double now) => Timer.Start(now - ElapsedAtStart);

    /// <summary>The Welcome that sends a client to this world.</summary>
    public ControlWelcome Welcome { get; }

    // The selected lighting layer, the game mode's and the round's layers present on this map (gameplay, locked doors, toxic
    // swamp…) and the layers active from the start are active; the other layers that start loaded stay loaded.
    private static (string[] Active, string[] Loaded) DataLayerNames(MapData map, string lighting, RoundConfiguration round)
    {
        LightingScenario scenario = map.LightingScenarios.Single(row => row.Tag == lighting);
        string[] lightingLayers = [.. map.DataLayers.Where(layer => Package(layer) == scenario.DataLayerPackage).Select(layer => layer.Name)];
        if (lightingLayers.Length != 1)
        {
            throw new WorldPreparationException("The lighting has no unique data layer");
        }

        HashSet<string> packages = [.. map.GameMode.DataLayers, .. round.DataLayers.Select(layer => layer.Package)];
        string[] selected = [.. lightingLayers, .. map.DataLayers.Where(layer => packages.Contains(Package(layer))).Select(layer => layer.Name)];
        string[] active = [.. selected.Concat(map.DataLayers.Where(layer => layer.InitialRuntimeState == DataLayerRuntimeState.Activated).Select(layer => layer.Name))
            .Distinct().Order(StringComparer.Ordinal)];
        string[] loaded = [.. map.DataLayers.Where(layer => layer.InitialRuntimeState == DataLayerRuntimeState.Loaded && !selected.Contains(layer.Name))
            .Select(layer => layer.Name).Order(StringComparer.Ordinal)];
        return (active, loaded);

        static string Package(DataLayer layer) => layer.Asset[..layer.Asset.LastIndexOf('.')];
    }

    // Every data layer is a root layer, so the effective state is the target state.
    private static StaticWorldActor DataLayers(ReplicationContext replication, ulong guid, IReadOnlyList<string> activeNames, IReadOnlyList<string> loadedNames)
    {
        object?[] active = [.. activeNames.Select(object? (name) => new NetworkName(name, 0))];
        object?[] loaded = [.. loadedNames.Select(object? (name) => new NetworkName(name, 0))];
        return new StaticWorldActor(ChannelLayout.DataLayers, guid, MapWorldClasses.WorldDataLayers, [replication.Encode(MapWorldClasses.WorldDataLayers, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.RepActiveDataLayerNames] = active,
            [PropertyNames.RepLoadedDataLayerNames] = loaded,
            [PropertyNames.RepEffectiveActiveDataLayerNames] = active,
            [PropertyNames.RepEffectiveLoadedDataLayerNames] = loaded,
        })]);
    }
}
