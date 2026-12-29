using Ares.Common.Game.Content;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The blizzards that come and go on Pendola Pass, as its raiders get them.</summary>
public sealed class FlashFreezeTests
{
    // Longer than the first one takes to come.
    private const double LongestWait = 140;

    // How long a raider lasts in one: 27 seconds until they freeze.
    private const double Freezes = 28;

    [Fact]
    public void Every_client_sees_one_start_and_end()
    {
        ScriptedRaiders raid = Pendola();
        ScriptedPlayer first = raid.First;
        ScriptedPlayer second = Join(raid);
        RaidWorld world = first.Raid;
        int channel = world.Channels.FlashFreezes.Channel(0);
        FlashFreezeView none = new(null, 0, FlashFreezeClasses.NotEndedTimestamp);
        Assert.Equal(none, world.FlashFreezes!.View);
        Assert.All([first, second], player => Assert.Equal(Open(world, none, player), Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.Opened).Payload));

        Start(raid);
        FlashFreezeView started = world.FlashFreezes.View;
        raid.Run(0.5);
        Assert.All([first, second], player => Assert.Single(player.Sent, bunch => Same(bunch, world.FlashFreezeCatalog!.UpdateBunch(0, channel, none, started))));

        raid.RunTo(started.StartedAt + world.FlashFreezes.Design.StormSeconds.Most + 1);
        FlashFreezeView ended = world.FlashFreezes.View;
        Assert.Equal((null, started.StartedAt), (ended.Area, ended.StartedAt));
        Assert.InRange(ended.EndedAt - ended.StartedAt, world.FlashFreezes.Design.StormSeconds.Least, world.FlashFreezes.Design.StormSeconds.Most);
        Assert.All([first, second], player => Assert.Single(player.Sent, bunch => Same(bunch, world.FlashFreezeCatalog!.UpdateBunch(0, channel, started, ended))));
    }

    [Fact]
    public void Who_joins_in_the_middle_of_one_gets_it_with_its_lamp_and_component()
    {
        ScriptedRaiders raid = Pendola();
        RaidWorld world = raid.First.Raid;
        Start(raid);
        raid.Run(20);
        FlashFreezeView view = world.FlashFreezes!.View;
        ScriptedPlayer late = Join(raid);
        Assert.Equal(view, world.FlashFreezes.View);
        Assert.NotNull(view.Area);
        int channel = world.Channels.FlashFreezes.Channel(0);
        Assert.Equal(Open(world, view, late), Assert.Single(late.Sent, bunch => bunch.Channel == channel && bunch.Opened).Payload);

        // Each area has one lamp, and only the one of this area is on.
        for (int lamp = 0; lamp < world.FlashFreezes.Lamps; lamp++)
        {
            Assert.Equal(lamp == view.Area, world.FlashFreezes.Lit(lamp));
            int lampChannel = world.Channels.FlashFreezeLamps.Channel(lamp);
            ChannelBunch open = Assert.Single(late.Sent, bunch => bunch.Channel == lampChannel && bunch.Opened);
            Assert.Equal(world.FlashFreezeCatalog!.Lamps.OpenBunch(lamp, lampChannel, open.Sequence!.Value, lamp == view.Area).Payload, open.Payload);
        }

        ulong component = Assert.Single(late.Player.RoundComponents);
        Assert.Equal((component, world.Imports.Classes[ClassPaths.ColdSnapCharacterComponent]),
            (Assert.Single(world.State.RoundComponentCreation(late.Player)).Guid, Assert.Single(world.State.RoundComponentCreation(late.Player)).ClassGuid));
        Assert.StartsWith($"ready=True lamps={world.FlashFreezes.Lamps} over=", late.Channels.FlashFreezes, StringComparison.Ordinal);
    }

    [Fact]
    public void A_client_gets_it_when_it_loads_its_level_and_again_after_losing_that()
    {
        ScriptedRaiders raid = Pendola();
        RaidWorld world = raid.First.Raid;
        ScriptedPlayer player = raid.Join(43);
        player.Member.Vanished = true;
        int channel = world.Channels.FlashFreezes.Channel(0);
        Start(raid);
        raid.Run(1);
        Assert.DoesNotContain(player.Sent, bunch => bunch.Channel == channel);
        FlashFreezeView view = world.FlashFreezes!.View;
        ShowLevels(raid, player);
        Assert.Equal(Open(world, view, player), Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.Opened).Payload);

        player.ReportVisible((world.FlashFreezes.Design.Cell, false, false));
        raid.Run(2);
        Assert.Equal(1, player.Sent.Count(bunch => bunch.Channel == channel && bunch.CloseReason is not null));
        ShowLevels(raid, player);
        Assert.Equal(2, player.Sent.Count(bunch => bunch.Channel == channel && bunch.Opened));
        Assert.StartsWith("ready=True", player.Channels.FlashFreezes, StringComparison.Ordinal);
    }

    [Fact]
    public void Game_data_older_than_them_only_lacks_them()
    {
        RaidGameData data = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.Equal(data.Map.FlashFreezes is null, data.LacksFlashFreezes);
        Assert.Equal(data.LacksFlashFreezes, new ScriptedPlayer(gameData: data).Raid.FlashFreezes is null);

        // No other map asks for them.
        Assert.False(TestGameData.Raid.LacksFlashFreezes);
    }

    [Fact]
    public void Who_is_outdoors_in_it_freezes_until_they_find_shelter()
    {
        ScriptedRaiders raid = Pendola();
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = Join(raid);
        ScriptedPlayer witness = Join(raid, 44);
        RaidWorld world = player.Raid;
        PlayerCold cold = player.Member.Cold!;
        Assert.Equal(ColdLevels.Warm with { Indoors = true }, cold.Levels);

        // Before it, and outside its area, a raider outdoors stays warm; clients take that for indoors.
        FlashFreezeArea area = Start(raid);
        Vector3D outdoors = area.Center with { Z = area.Center.Z + (area.HalfHeight / 2) };
        raid.StandAt(player, outdoors);
        player.Member.Vanished = false;
        raid.StandAt(witness, outdoors with { X = outdoors.X + 500 });
        raid.StandAt(other, outdoors with { X = outdoors.X + (2 * area.Radius) });
        Assert.False(cold.Levels.Indoors);
        double health = player.Member.Vitals.Health;
        raid.Run(Freezes + 3);
        Assert.NotNull(cold.FreezingSince);
        Assert.Equal(FreezingEffect.FlashFreeze, cold.Effect);
        Assert.InRange(player.Member.Vitals.Health, 0, health - FreezingEffect.FlashFreeze.Damage);
        Assert.Equal((ColdLevels.Warm with { Indoors = true }, null), (other.Member.Cold!.Levels, other.Member.Cold.FreezingSince));

        // Who stands close sees why.
        NetGameplayTag tag = RealGameData.Data.GameplayTags.Find(GameNames.FreezingTags.FlashFreeze)!.Value;
        Assert.Single(witness.Sent, bunch => Same(bunch, Bunches.Actor(bunch.Channel, world.State.TagCountChange(player.Player, [], [tag]).Write)));
        player.Member.Vanished = true;

        // Not a room that is still locked, such as the inside of the fallen Emperor: those burn who gets in.
        IndoorSpaces indoors = new(world.GameData.Map.IndoorVolumes, world.ActiveDataLayers);
        TriggerBox[] locked = [.. world.GameData.Map.ExploitPreventionAreas.SelectMany(room => room.Triggers)];
        Vector3D shelter = world.GameData.Map.IndoorVolumes.Where(volume => volume.Kind == IndoorVolumeKind.Indoor).Select(volume => volume.Center)
            .First(center => area.Contains(center) && indoors.IsIndoors(IndoorSpaces.BodyOf(center, false))
                && !Array.Exists(locked, box => box.Touches(center, PlayerStartCapsule.Group)));
        raid.StandAt(player, shelter);
        Assert.Null(cold.FreezingSince);
        double temperature = cold.Levels.Temperature;
        health = player.Member.Vitals.Health;
        raid.Run(5);
        Assert.True(cold.Levels.Indoors);
        Assert.True(cold.Levels.Temperature > temperature);
        Assert.Equal(health, player.Member.Vitals.Health);
    }

    [Fact]
    public void Its_end_warms_up_who_is_still_outdoors()
    {
        ScriptedRaiders raid = Pendola();
        PlayerCold cold = raid.First.Member.Cold!;
        FlashFreezeArea area = Start(raid);
        FlashFreezes design = raid.First.Raid.FlashFreezes!.Design;
        raid.RunTo(raid.First.Raid.FlashFreezes.View.StartedAt + design.StormSeconds.Least - 10);
        raid.StandAt(raid.First, area.Center with { Z = area.Center.Z + (area.HalfHeight / 2) });
        raid.Run(5);
        Assert.InRange(cold.Levels.Temperature, design.Cold.FreezingTemperature, 0.9);
        raid.RunTo(raid.First.Raid.FlashFreezes.View.StartedAt + design.StormSeconds.Most + 0.5);
        double temperature = cold.Levels.Temperature;
        raid.Run(5);
        Assert.True(cold.Levels is { Indoors: true } levels && levels.Temperature > temperature);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("NightRaid", true)]
    [InlineData("Ceasefire", true)]
    [InlineData("Blizzard", false)]
    [InlineData("Frigate", false)]
    [InlineData("Redirection", false)]
    public void Map_conditions_that_leave_them_out_have_none(string? condition, bool expected)
    {
        RaidGameData data = Data();
        ScriptedPlayer player = new(gameData: data, condition: condition is null ? null : data.Data.MapConditions[condition]);
        RaidWorld world = player.Raid;
        Assert.Equal(expected, world.FlashFreezes is not null);
        Assert.Equal((expected ? 1 : 0, expected ? data.Map.FlashFreezes!.Areas.Length : 0), (world.Channels.FlashFreezes.Count, world.Channels.FlashFreezeLamps.Count));

        // Snowblind brings a cold of its own, everywhere.
        Assert.Equal(expected || condition == "Blizzard", player.Member.Cold is not null);
        Assert.Equal(condition == "Blizzard" ? FreezingEffect.MapCondition : expected ? FreezingEffect.FlashFreeze : null, player.Member.Cold?.Effect);
        Assert.Equal(expected || condition == "Blizzard", world.Imports.RoundComponents.Contains(ClassPaths.ColdSnapCharacterComponent));
    }

    [Fact]
    public void An_operator_turns_them_off()
    {
        RaidGameData data = Data();
        string directory = Path.Combine(Path.GetTempPath(), "ares-flash-freezes-off-" + Guid.NewGuid().ToString("N"));
        try
        {
            ShippedContent.CopyTo(directory);
            File.WriteAllText(Path.Combine(directory, AresContent.FlashFreezesFile), """{ "enabled": false, "warningSeconds": 10 }""");
            ScriptedPlayer player = new(gameData: new RaidGameData(data.Data, data.Map, AresContent.Load(directory)));
            Assert.Null(player.Raid.FlashFreezes);
            Assert.Null(player.Member.Cold);
            Assert.Empty(player.Raid.Imports.RoundComponents);
            Assert.Equal("", player.Channels.FlashFreezes);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Another_map_has_none()
    {
        ScriptedPlayer player = new();
        Assert.Null(player.Raid.FlashFreezes);
        Assert.Equal((0, 0), (player.Raid.Channels.FlashFreezes.Count, player.Raid.Channels.FlashFreezeLamps.Count));
    }

    private static RaidGameData Data()
    {
        RaidGameData data = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.SkipWhen(data.Map.FlashFreezes is null, "The game data was extracted before it held the flash freezes.");
        return data;
    }

    // A regular raid on the map with one player, whom ARCs leave alone and whose client has every level of the flash freezes.
    private static ScriptedRaiders Pendola()
    {
        ScriptedPlayer player = new(gameData: Data()) { Member = { Vanished = true } };
        ScriptedRaiders raid = new(player);
        ShowLevels(raid, player);
        return raid;
    }

    private static ScriptedPlayer Join(ScriptedRaiders raid, long id = 43)
    {
        ScriptedPlayer player = raid.Join(id);
        player.Member.Vanished = true;
        ShowLevels(raid, player);
        return player;
    }

    private static void ShowLevels(ScriptedRaiders raid, ScriptedPlayer player)
    {
        FlashFreezes design = player.Raid.FlashFreezes!.Design;
        player.ReportVisible([.. design.Areas.SelectMany(area => area.Lamps).Select(lamp => lamp.Cell).Append(design.Cell).Distinct(StringComparer.Ordinal).Select(cell => (cell, true, false))]);
        raid.Run(2);
    }

    // Goes on until the first one starts; the area it is over.
    private static FlashFreezeArea Start(ScriptedRaiders raid)
    {
        FlashFreezeStates freezes = raid.First.Raid.FlashFreezes!;
        double latest = raid.World + LongestWait;
        while (freezes.View.Area is null && raid.World < latest)
        {
            raid.Run(0.1);
        }

        return freezes.Design.Areas[Assert.NotNull(freezes.View.Area)];
    }

    // What opens the actor's channel for a player, whose sequence it has.
    private static ReadOnlyMemory<byte> Open(RaidWorld world, FlashFreezeView view, ScriptedPlayer player)
    {
        int channel = world.Channels.FlashFreezes.Channel(0);
        return world.FlashFreezeCatalog!.OpenBunch(0, channel, player.Sent.First(bunch => bunch.Channel == channel && bunch.Opened).Sequence!.Value, view).Payload;
    }

    private static bool Same(ChannelBunch bunch, ChannelBunch expected) => bunch.Channel == expected.Channel && !bunch.PackageExports && bunch.PayloadBits == expected.PayloadBits
        && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload);
}
