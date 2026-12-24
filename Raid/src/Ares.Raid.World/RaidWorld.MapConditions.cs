using Ares.Common.Game.Enemies;
using Ares.Common.Game.Raids;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>What a raid's map condition brings to it.</content>
public sealed partial class RaidWorld
{
    // Keeps what the consoles draw apart from the antennas.
    private const int ConsoleSalt = 0x100;

    // Keeps what the extractors draw apart from the bunker's.
    private const int ExtractorSalt = 0x200;

    // How far above an extractor's foot the ground beside it is looked for, in centimetres: the ground may rise there.
    private const double ArrivalClearance = 500;

    /// <summary>The Frigate of the round's map condition, null without any. Advanced on the game loop only.</summary>
    public RoundFrigate? Frigate { get; }

    /// <summary>The Hidden Bunker's antennas and entrance, or null in a raid without it.</summary>
    public HiddenBunkerStates? Bunker { get; }

    /// <summary>How clients get the devices of the Hidden Bunker, or null on a map without them.</summary>
    public HiddenBunkerCatalog? BunkerCatalog { get; }

    /// <summary>The consoles in the Hidden Bunker, or null in a raid without it.</summary>
    public BunkerDownloadStates? Downloads { get; }

    /// <summary>How clients get the consoles of the Hidden Bunker, or null on a map without them.</summary>
    public BunkerDownloadCatalog? DownloadCatalog { get; }

    /// <summary>The switches, relays and powered doors of the raid, such as the Locked Gate's, or null in a raid without any.</summary>
    public PowerCircuitStates? Circuits { get; }

    /// <summary>How clients get the switches and relays, or null on a map without any.</summary>
    public PowerCircuitCatalog? CircuitCatalog { get; }

    /// <summary>The generators of the raid, such as the launch towers', or null in a raid without any.</summary>
    public PowerGeneratorStates? Generators { get; }

    /// <summary>How clients get the generators, or null on a map without any.</summary>
    public PowerGeneratorCatalog? GeneratorCatalog { get; }

    /// <summary>The extractors ARCs bring down, or null in a raid without any.</summary>
    public LandedExtractorStates? Extractors { get; }

    /// <summary>How clients get the extractors, or null on a map none lands on.</summary>
    public LandedExtractorCatalog? ExtractorCatalog { get; }

    /// <summary>
    /// The items the raid's switches ask for that nothing in it gives, so that a circuit stays without power unless a player
    /// brings them: the operator's loot settings can leave out the containers that hold them, or fill them with something else.
    /// </summary>
    /// <returns>Their technical names, in switch order; none in a raid without switches.</returns>
    public IReadOnlyList<string> MissingSwitchItems()
    {
        if (Circuits is null)
        {
            return [];
        }

        HashSet<int> given = [.. Loot.Containers.SelectMany(container => container.Contents.Stacks).Concat(LooseLoot.Placements.Select(placed => placed.Stack))
            .Select(stack => stack.Item.UsableIndex)];
        return
        [
            .. Enumerable.Range(0, CircuitCatalog!.Switches).SelectMany(CircuitCatalog.Keys)
                .Where(key => !key.AssetIndexes.Any(index => given.Contains(index)))
                .Select(key => GameData.Data.Items.All[key.AssetIndexes.Min()].TechnicalName)
                .Distinct(StringComparer.Ordinal),
        ];
    }

    /// <summary>Whether a player has an object in their hands that the drop box of a generator takes.</summary>
    /// <param name="player">User id of the player.</param>
    /// <param name="generator">Generator index.</param>
    /// <returns>True when they have.</returns>
    internal bool CarriesFor(long player, int generator) => Accepted(player, generator) is not null;

    // Takes the object out of the hands of the player who puts it into a generator, unless they hold none by now.
    private bool TakeForGenerator(long player, int generator) => Accepted(player, generator) is { } tag && Carryables.Take(player, tag) is not null;

    // The tag for which a generator takes the object a player holds, or null when it does not.
    private string? Accepted(long player, int generator) => Generators!.Design(generator).Box.Accepts.FirstOrDefault(tag => Carryables.HeldBy(player, tag) is not null);

    // Takes the items a switch asks for from the player who used it, unless one is missing by now.
    private bool PayForSwitch(long player, int device)
    {
        if (Player(player)?.Inventory is not { } inventory || !UnlockKeys.Carried(inventory, CircuitCatalog!.Keys(device)))
        {
            return false;
        }

        UnlockKeys.Consume(inventory, CircuitCatalog.Keys(device));
        return true;
    }

    // Whether the capsule of a player who is alive and still in the raid touches a sphere.
    private static bool Touches(RaidPlayer player, Double3 centre, double radius)
    {
        if (player is not { Left: false, Departed: false, Vitals.IsDead: false, Motion.Motion.Position: var feet })
        {
            return false;
        }

        PlayerStartCapsule body = PlayerStartCapsule.Group;
        Vector3D nearest = feet with { Z = Math.Clamp(centre.Z, feet.Z + body.Radius, feet.Z + (2 * body.HalfHeight) - body.Radius) };
        return (Double3.From(nearest) - centre).Length() <= radius + body.Radius;
    }

    // Whether someone is near enough to a console for its download to go on. Characters count, not connections: that of a
    // player who lost theirs still stands there and can be killed, and a short loss does not cost a squad its download.
    private bool Attended(BunkerDownloadPoint point) => Players.Any(player => Touches(player, Double3.From(point.Centre), point.Radius));

    // Moves the Hidden Bunker on, and sends ARCs to each antenna whose connection a player requested.
    private void AdvanceBunker(double now, double world)
    {
        if (Bunker is null)
        {
            return;
        }

        Bunker.Advance(world);
        while (Bunker.TryTakeCall(out BunkerCall call))
        {
            BunkerWaves waves = GameData.Map.HiddenBunker!.Waves;
            BunkerAntennaSpot spot = Bunker.Antennas[call.Device].Spot;
            SendArcs($"{spot.Direction} antenna", GameData.HiddenBunker.Waves, waves.EnemyTable, waves.Count, waves.DelaySeconds, spot.Place(waves.Location), call.Player, now,
                unchecked((Seed * 397) ^ call.Device));
        }
    }

    // Moves the consoles in the Hidden Bunker on: ARCs hear a download, and it brings some.
    private void AdvanceDownloads(double now, double world)
    {
        if (Downloads is null)
        {
            return;
        }

        Downloads.Advance(world);
        BunkerDownloads shared = GameData.Map.HiddenBunker!.Downloads;
        while (Downloads.TryTakeCall(out BunkerCall call))
        {
            SendArcs($"console {call.Device}", GameData.HiddenBunker.Waves, shared.EnemyTable, 1, 0, shared.Points[call.Device].EnemyLocation, call.Player, now,
                unchecked((Seed * 397) ^ (ConsoleSalt + call.Device)));
        }

        for (int console = 0; GameData.HiddenBunker.DownloadNoise && console < Downloads.Consoles.Count; console++)
        {
            if (Downloads.Loud(console, world))
            {
                Arcs.HearWorldNoise(ArcWorldNoise.DoorBreach, shared.Points[console].Location, now);
            }
        }
    }

    // Moves the extractors on. One a raider starts to breach tells the ARCs around it of them, and brings some.
    private void AdvanceExtractors(double now, double world)
    {
        if (Extractors is null)
        {
            return;
        }

        Extractors.Advance(world, Timer.Elapsed(now));
        while (Extractors.TryTakeCall(out ExtractorCall call))
        {
            LandedExtractor extractor = Extractors.Get(call.Extractor);
            string sender = $"extractor {call.Extractor}";
            if (Player(call.Player) is { Vanished: false, Motion.Motion.Position: var from } && State.FindPlayer(call.Player) is { } caller)
            {
                Arcs.AlertAround(sender, extractor.Location, ExtractorClasses.AlertRadius,
                    new ArcGroupAlert(caller.AiTarget, from, ExtractorClasses.Alertness * ArcAiState.FullAwareness, now));
            }

            if (call.EnemyTable is not { } table)
            {
                continue;
            }

            // They arrive beside the extractor, not on it.
            int seed = unchecked((((Seed * 397) ^ (ExtractorSalt + call.Extractor)) * 397) ^ call.Group);
            (double sin, double cos) = Math.SinCos(new Random(seed).NextDouble() * 2 * Math.PI);
            double away = GameData.LandedExtractors.WaveDistance;
            Vector3D place = new(extractor.Location.X + (cos * away), extractor.Location.Y + (sin * away), extractor.Location.Z + ArrivalClearance);
            SendArcs(sender, GameData.LandedExtractors.Waves, table, 1, 0, place, call.Player, now, seed);
        }
    }

    // What is behind a hatch of an extractor: what the operator set for its tag, else what its pool gives.
    private IReadOnlyList<ContainerItem?> FillHatch(ExtractorHatch hatch, PointOfInterestLootValue value, Random random)
    {
        LootContents contents = GameData.LootRules.LootOf(null, hatch.LootType) is { Loot: { } list } rule
            ? GameData.LootRolls.Roll(rule.Name, list, hatch.SlotCount, random)
            : GameData.LootRolls.Roll(hatch.LootType, ExtractorClasses.Extractor.Class, hatch.SlotCount, value, random);
        return LootSlots.Of(contents.Stacks, hatch.SlotCount, GameData.Items);
    }

    // Sends the ARCs something of a map condition brings, alert to the player who used it.
    private void SendArcs(string sender, ArcWaveRules rules, string enemyTable, int count, double delaySeconds, Vector3D place, long player, double now, int seed)
    {
        if (rules.Enabled && GameData.Data.EnemyTables.GetValueOrDefault(enemyTable) is { } table)
        {
            Arcs.Send(new ArcWaves(sender, table, count, delaySeconds,
                new ArcArrivalProfile(rules.MinDelaySeconds, rules.MaxDelaySeconds, rules.Spacing, rules.Height, rules.Awareness, []), rules.RoamRadius, place,
                State.FindPlayer(player)?.AiTarget ?? 0, Player(player)?.Motion?.Motion.Position ?? place), now, seed);
        }
    }
}
