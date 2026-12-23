using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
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
        raid.Run(5);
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

    [Fact]
    public void A_downed_player_lets_go_of_the_console()
    {
        ScriptedRaiders raid = new(Player(codes: true));
        ScriptedPlayer player = raid.First;
        ulong console = AtConsole(raid, player, 1);
        raid.Press(player, console);
        raid.Run(0.3);
        Assert.NotNull(player.Raid.Circuits!.Get(1).Hold);
        Assert.True(player.Member.Vitals.Down());
        raid.Run(0.3);
        Assert.Equal(default, player.Raid.Circuits.Get(1));
    }

    // A player who has not possessed their character yet, with every code when asked.
    private static ScriptedPlayer Player(bool condition = true, bool codes = false)
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data has no map with a power circuit");
        PlayerLoadout loadout = InventoryTests.StandardLoadout();
        if (codes)
        {
            string[] classes = [.. s_raid.Value.Map.PowerCircuits[0].Switches.Select(console => Assert.Single(console.RequiredItems).ItemClass)];
            loadout = classes.Index().Aggregate(loadout, (filled, item) => DoorUnlockTests.WithBackpackItem(filled,
                RealGameData.Data.Items.All.First(candidate => candidate.ItemClass == item.Item).AssetId, FreeSlot + item.Index));
        }

        // The rules of real raids: those of the tests leave out the containers the map places.
        return new ScriptedPlayer(loadout: loadout, lootRules: LootSpawnRules.Of(s_raid.Value.Map, s_raid.Value.LootSpawn), gameData: s_raid.Value, condition: condition ? RealGameData.Data.MapConditions[Condition] : null);
    }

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
