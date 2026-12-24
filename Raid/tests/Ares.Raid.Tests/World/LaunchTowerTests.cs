using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players at the generators of the launch towers, on the map that has them and through their connections.</summary>
public sealed class LaunchTowerTests
{
    private const string Condition = "TowerDefence";

    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => !candidate.PowerGenerators.IsEmpty) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void A_raid_without_the_condition_has_no_generators()
    {
        ScriptedPlayer player = Player(condition: false);
        Assert.Null(player.Raid.Generators);
        Assert.Equal((0, ""), (player.Raid.Channels.Generators.Count, player.Channels.Generators));
    }

    [Fact]
    public void Game_data_older_than_the_boxes_on_the_roofs_only_lacks_them()
    {
        ScriptedPlayer player = Player();
        RaidGameData data = player.Raid.GameData;
        bool lacking = data.Map.LaunchTowerBoxes is null;
        Assert.Equal((lacking, lacking), (player.Raid.TowerBoxes is null, data.LacksTowerBoxes(RealGameData.Data.MapConditions[Condition])));

        // Nor does anything ask for them in the other raids of the map.
        Assert.False(data.LacksTowerBoxes(null));
        Assert.All(RealGameData.Data.MapConditions.Where(entry => entry.Key != Condition), other => Assert.False(data.LacksTowerBoxes(other.Value)));
    }

    [Fact]
    public void The_raid_has_fuel_cells_for_every_generator()
    {
        ScriptedPlayer player = Player();
        PowerGeneratorStates generators = player.Raid.Generators!;
        Assert.Equal(2, generators.Count);
        int cells = player.Raid.Carryables.All.Count(carryable => generators.Design(0).Box.Accepts.Any(carryable.Definition.Has));
        Assert.True(cells >= generators.Count, $"{cells} fuel cells");
    }

    [Fact]
    public void Without_a_fuel_cell_the_box_takes_nothing()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        raid.Press(player, At(raid, player, 0, GeneratorUse.Box));
        raid.Run(3);
        Assert.Equal("ready=2 on=0 filled=0 started=0 emptyHands=1", player.Channels.Generators);

        // Nor does its switch work before it is full.
        raid.Press(player, At(raid, player, 0, GeneratorUse.Switch));
        raid.Run(3);
        Assert.Equal(0, player.Raid.Generators!.Running);
    }

    [Theory]
    [InlineData(ScriptedRaiders.ClientReach)]
    [InlineData(ScriptedRaiders.ServerReach)]
    public void A_button_held_while_walking_up_to_the_box_fills_it(double upTo)
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        GiveCell(player);
        ulong box = At(raid, player, 0, GeneratorUse.Box);
        raid.HoldWhileWalkingUp(player, box, player.Raid.Generators!.Design(0).Location(GeneratorUse.Box), upTo);
        Assert.Equal(player.Member.Id, player.Raid.Generators.Get(0).Hold?.Player);
        raid.Run(3);
        Assert.True(player.Raid.Generators.Get(0).Full);
    }

    [Fact]
    public void A_fuel_cell_and_the_switch_open_the_doors_of_the_tower()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        PowerGenerator generator = world.Generators!.Design(0);
        int[] own = Doors(world, 0);
        int[] others = Doors(world, 1);
        Assert.Equal((2, 2), (own.Length, others.Length));
        Assert.All(own.Concat(others), door => AssertShut(world, door));

        int cell = GiveCell(player);
        ulong box = At(raid, player, 0, GeneratorUse.Box);
        raid.Press(player, box);
        raid.Run(generator.Box.Interaction.EndsAt(0) + PlayerChannels.BreachEndingSeconds + 0.5);
        Assert.True(world.Generators.Get(0).Full);
        Assert.Equal((null, true), (world.Carryables.Hands(player.Member.Id).Object, world.Carryables.All[cell].Destroyed));
        Assert.All(own, door => AssertShut(world, door));

        // The doors open by themselves: nobody breaches them, and nobody presses their buttons.
        raid.Press(player, At(raid, player, 0, GeneratorUse.Switch));
        raid.Run(generator.Switch.EndsAt(0) + PowerGeneratorClasses.SwitchingSeconds + 10);
        Assert.Equal("ready=2 on=1 filled=1 started=1 emptyHands=0", player.Channels.Generators);
        Assert.All(own, door =>
        {
            Assert.Equal((DoorPowerState.Powered, DoorSealState.Unsealed, DoorOpenState.Open), Shown(world, door));
            Assert.Equal((true, false), (world.DoorStates.IsOpen(door), world.DoorStates.Breachable(door)));
        });
        Assert.All(others, door => AssertShut(world, door));

        // A player who comes later gets the generators as they are.
        ScriptedPlayer late = raid.Join(43);
        late.ReportVisible((generator.Cell, true, false));
        raid.Run(1);
        for (int index = 0; index < world.Generators.Count; index++)
        {
            int channel = world.Channels.Generators.Channel(index);
            ChannelBunch open = Assert.Single(late.Sent, bunch => bunch.Channel == channel && bunch.Opened);
            Assert.Equal(world.GeneratorCatalog!.OpenBunch(index, channel, open.Sequence!.Value, world.Generators.Get(index)).Payload, open.Payload);
        }
    }

    [Theory]
    [InlineData("downed")]
    [InlineData("stunned")]
    [InlineData("pushed")]
    public void A_downed_stunned_or_pushed_player_does_not_fill_the_box(string what)
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        int cell = GiveCell(player);
        ulong box = At(raid, player, 0, GeneratorUse.Box);
        raid.Press(player, box);
        Assert.NotNull(player.Raid.Generators!.Get(0).Hold);
        player.Suffer(what);
        raid.Run(3);
        Assert.Equal((false, null), (player.Raid.Generators.Get(0).Full, player.Raid.Generators.Get(0).Hold));
        Assert.False(player.Raid.Carryables.All[cell].Destroyed);
    }

    [Fact]
    public void Two_players_with_a_fuel_cell_each_cannot_fill_one_box_twice()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(43);
        GiveCell(player);
        int kept = GiveCell(other);
        ulong box = At(raid, player, 0, GeneratorUse.Box);
        At(raid, other, 0, GeneratorUse.Box);
        raid.Press(player, box);
        raid.Press(other, box);
        raid.Run(3);
        raid.Press(other, box);
        raid.Run(3);
        Assert.Null(player.Raid.Carryables.Hands(player.Member.Id).Object);
        Assert.Equal(kept, player.Raid.Carryables.Hands(43).Object);
    }

    [Fact]
    public void A_player_who_disconnects_leaves_the_generator_to_the_others()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(43);
        int used = GiveCell(player);
        int left = GiveCell(other);
        ulong box = At(raid, other, 0, GeneratorUse.Box);
        At(raid, player, 0, GeneratorUse.Box);
        raid.Press(other, box);
        Assert.Equal(43, player.Raid.Generators!.Get(0).Hold?.Player);
        raid.Disconnect(other);
        raid.Run(0.3);
        Assert.False(player.Raid.Generators.Get(0).Full);
        raid.Press(player, box);
        raid.Run(3);
        Assert.True(player.Raid.Generators.Get(0).Full);
        Assert.Equal((true, false), (player.Raid.Carryables.All[used].Destroyed, player.Raid.Carryables.All[left].Destroyed));
    }

    // A door that waits for its tower's generator: nobody gets through it, breaches it or opens it.
    private static void AssertShut(RaidWorld world, int door)
    {
        Assert.Equal((DoorPowerState.Unpowered, DoorSealState.Sealed, DoorOpenState.Closed), Shown(world, door));
        Assert.Equal((false, false, false), (world.DoorStates.IsOpen(door), world.DoorStates.Breachable(door), world.DoorStates.Usable(door)));
    }

    private static (DoorPowerState Power, DoorSealState Seal, DoorOpenState Open) Shown(RaidWorld world, int door)
    {
        DoorState state = world.DoorStates.Get(door).State;
        return (state.Power, state.Seal, state.Open);
    }

    // A player who has not possessed their character yet.
    private static ScriptedPlayer Player(bool condition = true)
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data has no map with a generator");
        return new ScriptedPlayer(loadout: InventoryTests.StandardLoadout(), gameData: s_raid.Value, condition: condition ? RealGameData.Data.MapConditions[Condition] : null);
    }

    // Puts a new fuel cell into a player's hands; its index.
    private static int GiveCell(ScriptedPlayer player)
    {
        CarryableDefinition cell = RealGameData.Data.Carryables.First(carryable => player.Raid.Generators!.Design(0).Box.Accepts.Any(carryable.Has));
        WorldCarryable placed = player.Raid.Carryables.Place(cell.Class, player.Member.Spawn.Location, default, default, 0)!;
        Assert.True(player.Raid.Carryables.PickUp(placed.Index, player.Member.Id));
        return placed.Index;
    }

    private static int[] Doors(RaidWorld world, int generator) =>
        [.. world.Generators!.Design(generator).Doors.Select(door => world.GameData.Map.Doors.ToList().FindIndex(placed => placed.Cell == door.Cell && placed.Actor == door.Actor))];

    // Puts a player at a generator, with its level; the interaction there.
    private static ulong At(ScriptedRaiders raid, ScriptedPlayer player, int generator, GeneratorUse use)
    {
        PowerGenerator placed = player.Raid.Generators!.Design(generator);
        raid.StandAt(player, placed.Location(use));
        player.ReportVisible((placed.Cell, true, false));
        raid.Run(1);
        return player.Raid.GeneratorCatalog!.Interaction(generator, use);
    }
}
