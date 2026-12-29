using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players near the flocks of birds, on a map that has them and through their connections.</summary>
public sealed class BirdFlockTests
{
    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => !candidate.BirdFlocks.IsEmpty) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void Every_client_near_hears_of_a_scared_flock_and_of_the_end()
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data is older than the flocks of birds");
        ScriptedRaiders raid = new(new ScriptedPlayer(loadout: InventoryTests.StandardLoadout(), gameData: s_raid.Value) { Member = { Vanished = true } });
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        int index = Enumerable.Range(0, world.BirdFlocks!.Count).First(flock => Placed(flock).DataLayer is not { } layer || world.ActiveDataLayers.Contains(layer));
        BirdFlock flock = Placed(index);
        ScriptedPlayer other = raid.Join(43);
        other.Member.Vanished = true;
        Vector3D away = flock.Location with { X = flock.Location.X + flock.TriggerRadius + 500 };
        int channel = world.Channels.BirdFlocks.Channel(index);
        raid.StandAt(player, away);
        raid.StandAt(other, away);
        player.ReportVisible((flock.Cell, true, false));
        other.ReportVisible((flock.Cell, true, false));
        raid.Run(1);
        Assert.False(world.BirdFlocks.Known(index));
        Assert.DoesNotContain(player.Sent, bunch => bunch.Channel == channel);

        raid.StandAt(player, flock.Location);
        raid.Run(1);
        Assert.True(world.BirdFlocks.Scared(index));
        Assert.All([player, other], client =>
        {
            ChannelBunch open = Assert.Single(client.Sent, bunch => bunch.Channel == channel && bunch.Opened);
            Assert.Equal(world.BirdFlockCatalog!.OpenBunch(index, channel, open.Sequence!.Value, true).Payload, open.Payload);
        });

        raid.StandAt(player, away);
        raid.Run(1);
        Assert.False(world.BirdFlocks.Scared(index));
        Assert.Equal(world.BirdFlockCatalog!.UpdateBunch(index, channel, true, false).Payload, other.Sent.Last(bunch => bunch.Channel == channel).Payload);
        return;

        BirdFlock Placed(int place) => s_raid.Value!.Map.BirdFlocks[place];
    }
}
