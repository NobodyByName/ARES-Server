using Ares.Common.Game.Inventory;
using Ares.Common.Game.Loot;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players at the code printers and consoles of the Locked Gate, on the map that has it and through their connections.</summary>
public sealed class LockedGateTests
{
    private const string Condition = "LockedGate";
    private const string PrinterTag = "Loot.Container.CodePrinter";
    private const string ExpiredCode = "DA_Item_Salvage_ExpiredSecurityCode";
    private const int Consoles = 4;

    // The first free slot of the standard backpack.
    private const int FreeSlot = 5;

    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => !candidate.PowerCircuits.IsEmpty) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void A_raid_without_the_condition_has_neither_consoles_nor_printers()
    {
        ScriptedPlayer player = Player(condition: false);
        Assert.Null(player.Raid.Circuits);
        Assert.Equal((0, ""), (player.Raid.Channels.PowerDevices.Count, player.Channels.Circuits));
        Assert.Empty(Printers(player));
    }

    [Fact]
    public void Every_place_prints_its_own_code_and_a_console_asks_for_it()
    {
        ScriptedPlayer player = Player();
        LootContainer[] printers = Printers(player);
        Assert.Equal(2 * Consoles, printers.Length);
        HashSet<ushort>[] codes = [.. printers.GroupBy(printer => printer.Tag, StringComparer.Ordinal).Select(place =>
        {
            Assert.Equal(2, place.Count());
            return place.Select(printer => Assert.Single(player.Raid.LootStates.Items(printer.Index).OfType<ContainerItem>()).AssetIndex).ToHashSet();
        })];
        Assert.All(codes, code => Assert.Single(code));

        DoorKey[] keys = [.. Enumerable.Range(0, Consoles).Select(console => Assert.Single(player.Raid.CircuitCatalog!.Keys(console)))];
        Assert.All(keys, key => Assert.True(key.Consume));
        Assert.Equal(codes.SelectMany(code => code).Order(), keys.Select(key => Assert.Single(key.AssetIndexes)).Order());
    }

    [Fact]
    public void A_printer_gives_the_code_named_after_the_area_it_stands_in()
    {
        ScriptedPlayer player = Player();
        MapData map = player.Raid.GameData.Map;
        (string Area, string Code)[] places =
        [
            ("ID_LOCATION_BLUEGATE_MANTIKOR_SITE_ENTRANCE", "DA_Item_Salvage_SecurityCode"),
            ("ID_LOCATION_BLUEGATE_FORTRESS", "DA_Item_Salvage_AncientFortSecurityCode"),
            ("ID_LOCATION_BLUEGATE_ANTENNA", "DA_Item_Salvage_PilgrimsPeakSecurityCode"),
            ("ID_LOCATION_BLUEGATE_OLD_MONASTERY", "DA_Item_Salvage_RaidersRefugeSecurityCode"),
        ];
        Assert.All(Printers(player), printer =>
        {
            (_, string code) = Assert.Single(places, place => map.PointsOfInterest.Any(area => area.Name == place.Area && Covers(area, printer.Location)));
            Assert.Equal(code, Assert.Single(printer.Contents.Stacks).Item.TechnicalName);
        });
    }

    [Fact]
    public void A_printer_an_emptied_one_included_takes_the_hold_every_time_and_prints_again_after_a_while()
    {
        ScriptedPlayer player = Player();
        LootStates states = player.Raid.LootStates;
        LootContainer printer = Printers(player)[0];
        Assert.True(printer.Class.HoldsEverySearch);

        // Nobody can put something in, so an emptied printer stays empty until it prints.
        Assert.True(printer.Class.TakeOnly);
        double reset = printer.Class.ResetSeconds!.Value;
        ContainerItem code = Assert.Single(states.Items(printer.Index).OfType<ContainerItem>());

        states.Open(printer.Index, 100);
        states.Store(printer.Index, [.. states.Items(printer.Index).Select(ContainerItem? (_) => null)]);
        states.Advance(110);
        states.Advance(110 + reset - 0.1);
        Assert.Equal(100, states.OpenedAt(printer.Index));
        Assert.All(states.Items(printer.Index), Assert.Null);

        // Whoever searches it at that moment finds it empty; it prints once they are done.
        Assert.True(states.TryHold(printer.Index, 43, 200));
        states.Advance(110 + reset);
        Assert.NotNull(states.OpenedAt(printer.Index));
        states.Release(printer.Index, 43);
        int changes = states.Changes.Count;
        states.Advance(111 + reset);
        Assert.Null(states.OpenedAt(printer.Index));
        Assert.Equal([printer.Index], states.Changes.Skip(changes));
        ContainerItem next = Assert.Single(states.Items(printer.Index).OfType<ContainerItem>());
        Assert.Equal(code.AssetIndex, next.AssetIndex);
        Assert.NotEqual(code.Id, next.Id);
    }

    [Fact]
    public void Without_its_code_a_console_does_nothing()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        ulong console = AtConsole(raid, player, 0);
        raid.Press(player, console);
        raid.Run(5);
        Assert.Equal($"ready={Consoles + 1} on=0 own=0 missingItems=1", player.Channels.Circuits);
    }

    [Fact]
    public void Walking_away_keeps_the_code()
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        DoorKey key = player.Raid.CircuitCatalog!.Keys(0)[0];
        ulong console = AtConsole(raid, player, 0);
        raid.Press(player, console);
        raid.Run(0.3);
        Assert.Equal(CurrentInteractionState.Ongoing, player.Raid.Circuits!.Get(0).Interaction);
        raid.Move(player);
        raid.Run(0.3);
        Assert.Equal(CurrentInteractionState.Idle, player.Raid.Circuits.Get(0).Interaction);
        raid.Run(5);
        Assert.Equal((0, 1), (player.Raid.Circuits.Engaged, player.Member.Inventory.Carrying(key.AssetIndexes)));
    }

    [Theory]
    [InlineData(ScriptedRaiders.ClientReach)]
    [InlineData(ScriptedRaiders.ServerReach)]
    public void A_button_held_while_walking_up_to_a_console_holds_it(double upTo)
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        PowerCircuitStates circuits = player.Raid.Circuits!;
        ulong console = AtConsole(raid, player, 0);
        raid.HoldWhileWalkingUp(player, console, circuits.Switch(0).InteractionLocation, upTo);
        Assert.Equal(player.Member.Id, circuits.Get(0).Hold?.Player);
    }

    [Fact]
    public void Four_codes_open_the_gate_for_everyone()
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        PowerCircuitStates circuits = world.Circuits!;
        PowerCircuit gate = world.GameData.Map.PowerCircuits[0];
        int[] doors = [.. gate.Doors.Select(door => world.GameData.Map.Doors.ToList().FindIndex(placed => placed.Cell == door.Cell && placed.Actor == door.Actor))];
        Assert.DoesNotContain(doors, world.DoorStates.Usable);
        for (int console = 0; console < Consoles; console++)
        {
            Assert.DoesNotContain(doors, world.DoorStates.Usable);
            DoorKey key = world.CircuitCatalog!.Keys(console)[0];
            Assert.Equal(1, player.Member.Inventory.Carrying(key.AssetIndexes));
            ulong interaction = AtConsole(raid, player, console);
            PowerDevice idle = circuits.Get(console);
            raid.Press(player, interaction);
            raid.Run(circuits.Switch(console).Interaction.EndsAt(0) + PlayerChannels.BreachEndingSeconds + 0.5);
            Assert.Equal((true, console + 1, 0), (circuits.Get(console).Engaged, circuits.Get(Consoles).Activations, player.Member.Inventory.Carrying(key.AssetIndexes)));
            Assert.False(idle.Engaged);
        }

        Assert.Equal($"ready={Consoles + 1} on={Consoles} own={Consoles} missingItems=0", player.Channels.Circuits);

        // The gate takes more than a minute to open.
        raid.Run(5 + doors.Max(door => world.GameData.Map.Doors[door].OpeningSeconds ?? 0));
        Assert.All(gate.Doors.Zip(doors), door => Assert.Equal(
            (DoorPowerState.Powered, DoorLockState.Unlocked, door.First.OpensWithPower ? DoorOpenState.Open : DoorOpenState.Closed),
            (world.DoorStates.Get(door.Second).State.Power, world.DoorStates.Get(door.Second).State.Lock, world.DoorStates.Get(door.Second).State.Open)));

        // A player who comes later gets the consoles and the relay as they are.
        ScriptedPlayer late = raid.Join(43);
        late.ReportVisible((gate.Relay.Cell, true, false));
        raid.Run(1);
        for (int device = 0; device <= Consoles; device++)
        {
            int channel = world.Channels.PowerDevices.Channel(device);
            ChannelBunch open = Assert.Single(late.Sent, bunch => bunch.Channel == channel && bunch.Opened);
            Assert.Equal(world.CircuitCatalog!.OpenBunch(device, channel, open.Sequence!.Value, circuits.Get(device)).Payload, open.Payload);
        }
    }

    [Theory]
    [InlineData("downed")]
    [InlineData("stunned")]
    [InlineData("pushed")]
    public void A_downed_stunned_or_pushed_player_lets_go_of_the_console(string what)
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        ulong console = AtConsole(raid, player, 1);
        raid.Press(player, console);
        raid.Run(0.3);
        Assert.NotNull(player.Raid.Circuits!.Get(1).Hold);
        player.Suffer(what);
        raid.Run(0.3);
        Assert.Equal(default, player.Raid.Circuits.Get(1));
    }

    [Fact]
    public void Two_players_use_two_consoles_at_once_but_never_the_same_one()
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(43, WithCodes(43));
        PowerCircuitStates circuits = player.Raid.Circuits!;
        ulong shared = AtConsole(raid, player, 0);
        AtConsole(raid, other, 0);
        raid.Press(player, shared);
        raid.Press(other, shared);
        raid.Run(0.3);
        Assert.Equal(player.Member.Id, circuits.Get(0).Hold?.Player);
        raid.Run(circuits.Switch(0).Interaction.EndsAt(0) + PlayerChannels.BreachEndingSeconds + 0.5);
        Assert.True(circuits.Get(0).Engaged);
        Assert.Equal((0, 1), (Codes(player, 0), Codes(other, 0)));

        ulong first = AtConsole(raid, player, 1);
        ulong second = AtConsole(raid, other, 2);
        raid.Press(player, first);
        raid.Press(other, second);
        raid.Run(0.3);
        Assert.Equal(player.Member.Id, circuits.Get(1).Hold?.Player);
        Assert.Equal(43, circuits.Get(2).Hold?.Player);
        raid.Run(Math.Max(circuits.Switch(1).Interaction.EndsAt(0), circuits.Switch(2).Interaction.EndsAt(0)) + 0.5);
        Assert.Equal((true, true, 3), (circuits.Get(1).Engaged, circuits.Get(2).Engaged, circuits.Get(Consoles).Activations));
        Assert.Equal((0, 1, 1, 0), (Codes(player, 1), Codes(player, 2), Codes(other, 1), Codes(other, 2)));
        Assert.Equal($"ready={Consoles + 1} on=3 own=2 missingItems=0", player.Channels.Circuits);
    }

    [Fact]
    public void A_player_who_disconnects_leaves_the_console_to_the_others_and_keeps_the_code()
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(43, WithCodes(43));
        PowerCircuitStates circuits = player.Raid.Circuits!;
        ulong console = AtConsole(raid, other, 0);
        AtConsole(raid, player, 0);
        raid.Press(other, console);
        raid.Run(0.3);
        Assert.Equal(43, circuits.Get(0).Hold?.Player);
        raid.Disconnect(other);
        raid.Run(circuits.Switch(0).Interaction.EndsAt(0) + 0.5);
        Assert.Equal((default, 1), (circuits.Get(0), Codes(other, 0)));

        raid.Press(player, console);
        raid.Run(circuits.Switch(0).Interaction.EndsAt(0) + 0.5);
        Assert.Equal((true, 0), (circuits.Get(0).Engaged, Codes(player, 0)));
    }

    [Fact]
    public void A_code_expires_when_its_owner_extracts()
    {
        ScriptedPlayer player = Player(codes: true);
        RaidInventory inventory = player.Member.Inventory;
        Assert.All(Enumerable.Range(0, Consoles), console => Assert.Equal(1, Codes(player, console)));

        IReadOnlyList<CarriedItem> home = inventory.CarriedHome(RaidOutcomes.Extracted);
        long expired = RealGameData.Data.Items.ByTechnicalName[ExpiredCode].AssetId;
        Assert.Equal(Enumerable.Range(FreeSlot, Consoles), home.Where(item => item.Item.GameAssetId == expired).Select(item => item.Slot).Order());
        long[] codes = [.. s_raid.Value!.Map.PowerCircuits[0].Switches.Select(console => Item(console).AssetId)];
        Assert.DoesNotContain(home, item => codes.Contains(item.Item.GameAssetId));

        // The rest comes home as it is.
        Assert.Equal(inventory.CarriedHome(RaidOutcomes.Returned).Where(item => !codes.Contains(item.Item.GameAssetId)).Select(item => item.Item.InstanceId).Order(StringComparer.Ordinal),
            home.Where(item => item.Item.GameAssetId != expired).Select(item => item.Item.InstanceId).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Every_printer_stands_whatever_the_loot_value_of_its_area()
    {
        LootSpawnSettings poor = Settings with { AreaMultipliers = Enum.GetValues<PointOfInterestLootValue>().ToDictionary(value => value, _ => 0.0) };
        ScriptedPlayer player = Player(spawn: poor);
        Assert.Equal(2 * Consoles, Printers(player).Length);
        Assert.Empty(player.Raid.MissingSwitchItems());
    }

    [Fact]
    public void A_raid_names_the_codes_its_loot_settings_leave_out()
    {
        ScriptedPlayer player = Player(spawn: Settings with { Chances = new Dictionary<string, double>() });
        Assert.Empty(Printers(player));
        Assert.Equal([.. s_raid.Value!.Map.PowerCircuits[0].Switches.Select(console => Item(console).TechnicalName)], player.Raid.MissingSwitchItems());
        Assert.Empty(Player(condition: false).Raid.MissingSwitchItems());
    }

    private static LootSpawnSettings Settings
    {
        get
        {
            Require();
            return s_raid.Value!.LootSpawn;
        }
    }

    private static void Require()
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data has no map with a power circuit");
    }

    // A player who has not possessed their character yet, with every code when asked.
    private static ScriptedPlayer Player(bool condition = true, bool codes = false, LootSpawnSettings? spawn = null)
    {
        Require();
        RaidGameData raid = s_raid.Value!;

        // The rules of real raids: those of the tests leave out the containers the map places.
        return new ScriptedPlayer(loadout: codes ? WithCodes(42) : InventoryTests.StandardLoadout(), lootRules: LootSpawnRules.Of(raid.Map, spawn ?? raid.LootSpawn),
            gameData: raid, condition: condition ? RealGameData.Data.MapConditions[Condition] : null);
    }

    // The standard loadout of a player with the code of every console in the backpack.
    private static PlayerLoadout WithCodes(long player) => s_raid.Value!.Map.PowerCircuits[0].Switches.Index()
        .Aggregate(InventoryTests.StandardLoadout() with { UserId = player }, (filled, console) => DoorUnlockTests.WithBackpackItem(filled, Item(console.Item).AssetId, FreeSlot + console.Index));

    // The item a console asks for.
    private static ItemDefinition Item(PowerSwitchPlacement console) =>
        RealGameData.Data.Items.All.First(candidate => candidate.ItemClass == Assert.Single(console.RequiredItems).ItemClass);

    // How many codes of a console a player carries.
    private static int Codes(ScriptedPlayer player, int console) => player.Member.Inventory.Carrying(player.Raid.CircuitCatalog!.Keys(console)[0].AssetIndexes);

    private static LootContainer[] Printers(ScriptedPlayer player) =>
        [.. player.Raid.Loot.Containers.Where(container => container.Tag?.StartsWith(PrinterTag, StringComparison.Ordinal) == true)];

    private static bool Covers(PointOfInterest area, Vector3D point) => area.Hulls.Any(hull => hull.Planes.All(plane =>
        (plane.Normal.X * point.X) + (plane.Normal.Y * point.Y) + (plane.Normal.Z * point.Z) <= plane.Distance));

    // Puts a player at a console, with its level; its interaction.
    private static ulong AtConsole(ScriptedRaiders raid, ScriptedPlayer player, int console)
    {
        PowerSwitchPlacement placed = player.Raid.Circuits!.Switch(console);
        raid.StandAt(player, placed.InteractionLocation);
        player.ReportVisible((placed.Cell, true, false));
        raid.Run(1);
        return player.Raid.CircuitCatalog!.Interaction(console);
    }
}
