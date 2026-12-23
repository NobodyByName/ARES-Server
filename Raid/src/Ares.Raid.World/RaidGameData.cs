using Ares.Common.Game;
using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Loot;
using Ares.Common.Game.Players;
using Ares.Common.Game.Raids;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Navigation;
using Ares.Raid.World.Players;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World;

/// <summary>
/// The game data a raid server runs on: the loaded game data with the map it runs, the item and loot rules built
/// from them and the ARES content, and the plain raid values of the Host's configuration. Built once at startup and
/// passed to the world host; every raid reads it, none changes it.
/// </summary>
public sealed class RaidGameData
{
    /// <summary>Builds the rules from loaded game data and ARES content.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="map">The map the raids run, one of <paramref name="data"/>.</param>
    /// <param name="content">The ARES content.</param>
    /// <param name="settings">The plain raid values; <see cref="RaidSettings.Default"/> by default.</param>
    /// <param name="appliedSkills">A tag of each character skill the raids act on; <see cref="AppliedSkills.Tags"/> by default.</param>
    /// <exception cref="AresContentException">The content does not fit the game data.</exception>
    /// <exception cref="GameDataException">The game data has no damage model for an ARC the servers spawn, lacks an experience category, or lacks a skill the raids act on.</exception>
    public RaidGameData(GameDataSet data, MapData map, AresContent content, RaidSettings? settings = null, IReadOnlyList<string>? appliedSkills = null)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        Map = map ?? throw new ArgumentNullException(nameof(map));
        ArgumentNullException.ThrowIfNull(content);
        Items = new RaidItems(data, content);
        FieldWork = new FieldWorkRules(Items, data, content);
        LootSpawn = content.LootSpawn(data);
        LootContentSettings contents = content.LootContents(data);
        LootRolls = new LootContentRolls(Items.Definitions, data.Loot, contents);
        LooseRolls = new LooseItemRolls(Items.Definitions.LootItems.Where(item => Items.Carried.ContainsKey(checked((ushort)item.UsableIndex))), data.Loot, contents);
        LootRules = content.LootRules(data, Items.Definitions);
        ArcLoot = content.ArcLoot(data, Items.Definitions);
        BreachItems = content.BreachItems;
        ArcSpawners = content.ArcSpawners(data)[Map.WorldName];
        Dictionary<ArcClass, ArcProfile> arcs = content.ArcProfiles.ToDictionary(pair => pair.Key,
            pair => pair.Value.Movement is ArcWalkingProfile walking && !CanWalk(data, map, pair.Key, walking) ? pair.Value with { Movement = null } : pair.Value);
        ArcMovement = Having(arcs, static arc => arc.Flight);
        ArcGround = Having(arcs, static arc => arc.Flight is null ? arc.Movement : null);
        ArcSelfDestruct = Having(arcs, static arc => arc.SelfDestruct);
        ArcPounce = Having(arcs, static arc => arc.Pounce);
        ArcRam = Having(arcs, static arc => arc.Ram);
        ArcShrapnel = Having(arcs, static arc => arc.Shrapnel);
        (ArcShockwaves, ArcJumps) = (Having(arcs, static arc => arc.Shockwaves), Having(arcs, static arc => arc.Jump));
        ArcReinforcement = Having(arcs, static arc => arc.Reinforcement);
        ArcPopulation = new ArcPopulationData(content.ArcPopulation.For(Map.WorldName), ArcSpawners, Map.ArcSpawnNodes, data.EnemyTables, data.ArcSpawnCosts, Map.SplinePaths, arcs);
        ArcAwareness = Having(arcs, static arc => arc.Awareness);
        ArcShooting = ArcShootingData.From(data, Having(arcs, static arc => arc.Shooting));
        ArcFlames = new ArcFlameData(data, Having(arcs, static arc => arc.Flame));
        BulletImpacts = content.BulletImpacts;
        ArcDamage = ArcDamageData.From(data, content.ArcDamage);
        AirNavigation = new AirNavigation(Map.AirNavigation);
        GroundMeshes = Map.GroundNavigation.Meshes.ToDictionary(mesh => mesh.Agent.Name, mesh => new GroundMesh(mesh), StringComparer.Ordinal);
        VisibilityBlockerRadii = content.VisibilityBlockers(data);
        Settings = settings ?? RaidSettings.Default;
        PlayerVitals = new PlayerBaseVitals(data.PlayerHealth.MaxHealth, data.PlayerHealth.MaxDbnoHealth);
        PlayerDamage = content.PlayerDamage;
        PlayerDowned = content.PlayerDowned;
        DownedFlare = content.DownedFlare;
        DistantLandings = content.DistantLandings;
        ExtractionCapsules = content.ExtractionCapsules;
        HiddenBunker = content.HiddenBunker;
        PlayerHitZones = new PlayerHitZones(PlayerDamage, data.PlayerHealth);
        Emotes = new RaidEmotes(data.Emotes);
        Experience = new ExperienceData(data.Experience, content.Experience);
        Skills = new AppliedSkills(data.Skills, appliedSkills ?? AppliedSkills.Tags);
    }

    /// <summary>The loaded game data.</summary>
    public GameDataSet Data { get; }

    /// <summary>The map the raids run.</summary>
    public MapData Map { get; }

    /// <summary>The item rules and facts.</summary>
    public RaidItems Items { get; }

    /// <summary>What raiders craft, salvage and repair during a raid.</summary>
    public FieldWorkRules FieldWork { get; }

    /// <summary>How loot containers spawn.</summary>
    public LootSpawnSettings LootSpawn { get; }

    /// <summary>How a loot container's contents are drawn.</summary>
    public LootContentRolls LootRolls { get; }

    /// <summary>What a loose item socket can hold, and how its stack is drawn.</summary>
    public LooseItemRolls LooseRolls { get; }

    /// <summary>The operator's loot rules: spawn chances and contents of chosen containers.</summary>
    public LootRules LootRules { get; }

    /// <summary>What destroyed ARCs hold and how they are searched.</summary>
    public ArcLootSettings ArcLoot { get; }

    /// <summary>How a breach gives a raider with the skill for it items.</summary>
    public BreachItemSettings BreachItems { get; }

    /// <summary>The ARC spawners of the map.</summary>
    public IReadOnlyList<ArcSpawner> ArcSpawners { get; }

    /// <summary>How each ARC moves while idle, and its body and hover controller while it reacts to hits.</summary>
    public IReadOnlyDictionary<ArcClass, ArcMovementProfile> ArcMovement { get; }

    /// <summary>What fills a raid with ARCs, and brings killed ones back.</summary>
    public ArcPopulationData ArcPopulation { get; }

    /// <summary>How each ARC perceives players.</summary>
    public IReadOnlyDictionary<ArcClass, ArcAwarenessProfile> ArcAwareness { get; }

    /// <summary>How each ARC fires at players: its weapon and its shooting profile.</summary>
    public ArcShootingData ArcShooting { get; }

    /// <summary>How ARCs with a flamethrower use it.</summary>
    public ArcFlameData ArcFlames { get; }

    /// <summary>The force class of each firearm's bullets.</summary>
    public BulletImpacts BulletImpacts { get; }

    /// <summary>How ARCs take damage: the damage rules, each ARC's damage model and the firearms' damage values.</summary>
    public ArcDamageData ArcDamage { get; }

    /// <summary>The map's air navigation octrees, which flying ARCs path through.</summary>
    public AirNavigation AirNavigation { get; }

    /// <summary>How each ARC that does not fly moves; without those that walk on legs whose bodies the game data does not have, or that the map has no ways for.</summary>
    public IReadOnlyDictionary<ArcClass, IArcMovement> ArcGround { get; }

    /// <summary>When each ARC that blows itself up does so.</summary>
    public IReadOnlyDictionary<ArcClass, ArcSelfDestructProfile> ArcSelfDestruct { get; }

    /// <summary>When and how each crawling ARC jumps at its target and holds on to it.</summary>
    public IReadOnlyDictionary<ArcClass, ArcPounceProfile> ArcPounce { get; }

    /// <summary>When and how fast each ARC that charges at its target does so.</summary>
    public IReadOnlyDictionary<ArcClass, ArcRamProfile> ArcRam { get; }

    /// <summary>When each ARC that lets out shockwaves around itself does so.</summary>
    public IReadOnlyDictionary<ArcClass, IReadOnlyList<ArcShockwaveProfile>> ArcShockwaves { get; }

    /// <summary>When each walking ARC that jumps does so.</summary>
    public IReadOnlyDictionary<ArcClass, ArcJumpProfile> ArcJumps { get; }

    /// <summary>When each ARC that throws shrapnel around itself does so.</summary>
    public IReadOnlyDictionary<ArcClass, ArcShrapnelProfile> ArcShrapnel { get; }

    /// <summary>How each unarmed ARC that calls others in scans, alerts and calls.</summary>
    public IReadOnlyDictionary<ArcClass, ArcReinforcementProfile> ArcReinforcement { get; }

    /// <summary>The map's ground for each body size (<see cref="ArcClass.GroundAgent"/>) it has one for.</summary>
    public IReadOnlyDictionary<string, GroundMesh> GroundMeshes { get; }

    /// <summary>What finds ways over the map's ground for each body size, for one raid.</summary>
    /// <returns>The searches, by body size.</returns>
    public IReadOnlyDictionary<string, IGroundPaths> GroundPaths() =>
        GroundMeshes.ToDictionary(mesh => mesh.Key, IGroundPaths (mesh) => new GroundNavigation(mesh.Value), StringComparer.Ordinal);

    // One part of the ARCs' profiles, for those that have it.
    private static Dictionary<ArcClass, T> Having<T>(Dictionary<ArcClass, ArcProfile> arcs, Func<ArcProfile, T?> part)
        where T : class => arcs.Where(pair => part(pair.Value) is not null).ToDictionary(pair => pair.Key, pair => part(pair.Value)!);

    // An ARC that walks on its legs is too wide for the ways of a smaller one.
    private static bool CanWalk(GameDataSet data, MapData map, ArcClass arc, ArcWalkingProfile profile)
    {
        if (data.ArcWalkers.ByClass.GetValueOrDefault(arc.Class.Class) is not { } walker || !map.GroundNavigation.Meshes.Any(mesh => mesh.Agent.Name == arc.GroundAgent))
        {
            return false;
        }

        // A walk that does not fit its legs is refused here, not when the first one spawns.
        _ = new ArcStride(profile, walker, null);
        return true;
    }

    /// <summary>Where the map's bushes and tree canopies block AI sight (positions from the game data).</summary>
    public MapVisibilityBlockers VisibilityBlockers => Map.VisibilityBlockers;

    /// <summary>The size of the visibility blockers (operator content).</summary>
    public VisibilityBlockerRadii VisibilityBlockerRadii { get; }

    /// <summary>A Raider's base vitals, from the game data's player health table.</summary>
    public PlayerBaseVitals PlayerVitals { get; }

    /// <summary>How players take damage where the game data does not say (operator content).</summary>
    public PlayerDamageRules PlayerDamage { get; }

    /// <summary>The downed and death rules the game files do not hold (operator content).</summary>
    public PlayerDownedSettings PlayerDowned { get; }

    /// <summary>How a downed raider's flare flies.</summary>
    public DownedFlareFlight DownedFlare { get; }

    /// <summary>What the raids show of the distant ARC activity (operator content).</summary>
    public DistantLandingRules DistantLandings { get; }

    /// <summary>The rules of the capsules of MultiProbe extraction points (operator content).</summary>
    public ExtractionCapsuleRules ExtractionCapsules { get; }

    /// <summary>The rules of the Hidden Bunker (operator content).</summary>
    public HiddenBunkerRules HiddenBunker { get; }

    /// <summary>How a hit on a player's capsule lands: its zone and the zone's damage multiplier.</summary>
    public PlayerHitZones PlayerHitZones { get; }

    /// <summary>The plain raid values of the Host's configuration.</summary>
    public RaidSettings Settings { get; }

    /// <summary>The emotes the characters play.</summary>
    public RaidEmotes Emotes { get; }

    /// <summary>What earns experience, and the assets clients know it by.</summary>
    public ExperienceData Experience { get; }

    /// <summary>The character skills the raids act on.</summary>
    public AppliedSkills Skills { get; }
}
