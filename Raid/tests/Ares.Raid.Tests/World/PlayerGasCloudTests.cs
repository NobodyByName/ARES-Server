using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What clients are sent about a cloud of gas, and what it does to the raiders in it.</summary>
public sealed class PlayerGasCloudTests
{
    private const long Self = 42;
    private const long Other = 43;
    private const double Step = 3 * PawnBlackboard.TickSeconds;

    [Fact]
    public void A_client_near_a_cloud_gets_it_with_its_place_until_it_is_gone_and_one_far_away_does_not()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        Vector3D spawn = session.Member.Spawn.Location;
        double world = session.Raid.WorldSeconds(at);
        session.Raid.Gas.Spread(GasClouds.GasMine, spawn with { X = spawn.X + session.Raid.GameData.Mines.CullDistance + 1000 }, world);
        RaidGasCloud near = session.Raid.Gas.Spread(GasClouds.GasMine, spawn with { X = spawn.X + 3000 }, world);
        Run(session, ref frame, ref at, 20);

        ChannelBunch opened = Assert.Single(OfClouds(session));
        ChannelBunch export = Assert.Single(session.Sent, bunch => bunch.PackageExports && Roots(bunch).Contains(GasCloudBunches.Archetype(GasClouds.GasMine)));
        Assert.True(session.Sent.IndexOf(export) < session.Sent.IndexOf(opened));
        Assert.Equal((GasCloudBunches.Guid(near), GasCloudBunches.Archetype(GasClouds.GasMine)), Ids(opened));
        ChannelBunch expected = GasCloudBunches.OpenBunch(session.Raid.State.Replication, near, opened.Channel, 1);
        Assert.Equal(expected.Payload, opened.Payload);
        Assert.Equal(1, session.Channels.GasCloudChannelsInUse);

        Run(session, ref frame, ref at, (int)(GasClouds.GasMine.Seconds / Step));
        ChannelBunch[] sent = [.. OfClouds(session)];
        Assert.Equal((2, Bunches.Destroyed, 0), (sent.Length, sent[^1].CloseReason, session.Channels.GasCloudChannelsInUse));
        Assert.Empty(session.Raid.Gas.Live);
    }

    [Fact]
    public void The_actor_tells_the_client_that_the_gas_spread_and_where()
    {
        RaidGasCloud cloud = new(3, GasClouds.GasMine, new Vector3D(100, -200, 50), 0);
        ChannelBunch bunch = GasCloudBunches.OpenBunch(new ScriptedPlayer().Raid.State.Replication, cloud, 1, 1);
        Dictionary<string, object?> values = PlayerFirePatchTests.Opened(bunch, GasClouds.ActorClass, new Dictionary<ulong, string>());

        Assert.Equal((cloud.Location, true), (values[GasClouds.Middle], values[GasClouds.HasSpread]));
        // The client stops the actor's own body itself as long as it is not told that this happened.
        Assert.DoesNotContain($"{PropertyNames.GasEffectGrenadeData}.{PropertyNames.HasClientStoppedGrenade}", values.Keys);
    }

    [Fact]
    public void Who_joins_while_a_cloud_is_there_sees_it()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        Vector3D spawn = session.Member.Spawn.Location;
        session.Raid.Gas.Spread(GasClouds.GasMine, spawn with { X = spawn.X + 3000 }, session.Raid.WorldSeconds(at));
        Run(session, ref frame, ref at, 40);
        ScriptedPlayer late = new(session, Other);
        late.Possess();
        for (int step = 0; step < 40; step++)
        {
            late.Service(at += 0.05);
        }

        Assert.True(Assert.Single(OfClouds(late)).Opened);
    }

    [Fact]
    public void A_raider_in_a_cloud_loses_their_stamina_and_cannot_sprint_until_the_gas_wore_off()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        ulong effect = PlayerBurningTests.EffectDefault(session, GassedEffects.StaminaDrain);
        session.Sent.Clear();
        double spread = session.Raid.WorldSeconds(at);
        session.Raid.Gas.Spread(GasClouds.GasMine, session.Member.Spawn.Location, spread);
        Run(session, ref frame, ref at, 6);
        Assert.InRange(Stamina(session), 65, 85);
        Assert.True(session.Channels.MovementLoad.Gassed);

        double since = Assert.NotNull(session.Member.Gas.SinceAt(session.Raid.WorldSeconds(at)));
        Assert.InRange(since, spread, spread + 0.11);
        // The spawn-in effect was added and removed before.
        ActiveEffectKeys keys = (ActiveEffectKeys.Initial.Next with { LastId = 1 }).Next;
        (StableSubobjectContent added, _, _) = session.Raid.State.SelfEffectsAdded(session.Player, [new SelfEffect(effect, 1.5f, 0.1f)], since, keys);
        Assert.Equal(1, PlayerBurningTests.Count(session, added));

        // Until the end the gas takes all of the little that comes back every fifth of a second.
        Run(session, ref frame, ref at, 19);
        for (int step = 0; step < 75; step++)
        {
            Run(session, ref frame, ref at, 1);
            Assert.InRange(Stamina(session), 0, 1.81f);
            Assert.True(session.Channels.MovementLoad.Gassed);
        }

        // The last dose is a second before the cloud goes and lasts a second and a half.
        Run(session, ref frame, ref at, 10);
        Assert.False(session.Channels.MovementLoad.Gassed);
        Run(session, ref frame, ref at, 50);
        Assert.True(Stamina(session) > 20);
        Assert.True(session.Member.Vitals.IsFullHealth);
        // Kept going by each dose, it was one effect to the client.
        Assert.Equal(1, PlayerBurningTests.Count(session, added));
    }

    [Fact]
    public void A_raider_outside_a_cloud_keeps_their_stamina()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        Vector3D spawn = session.Member.Spawn.Location;
        session.Raid.Gas.Spread(GasClouds.GasMine, spawn with { X = spawn.X + GasClouds.GasMine.Radius + 200 }, session.Raid.WorldSeconds(at));
        Run(session, ref frame, ref at, 40);

        Assert.Equal((100f, false), (Stamina(session), session.Channels.MovementLoad.Gassed));
    }

    [Fact]
    public void A_new_client_does_not_pay_for_the_gas_breathed_before_it_came()
    {
        RaidPlayer member = new ScriptedPlayer().Member;
        Assert.Equal(0, member.Gas.Take(10));
        member.Gas.Breathe(10);
        Assert.Equal(5 * GassedEffects.StaminaPerExecution, member.Gas.Take(10.5));
        member.Gas.Breathe(11);
        member.NewClient();
        Assert.Equal(0, member.Gas.Take(12));
        Assert.Equal(10, Assert.NotNull(member.Gas.SinceAt(12)));
        Assert.Equal(2 * GassedEffects.StaminaPerExecution, member.Gas.Take(12.2));
    }

    [Fact]
    public void Other_players_see_the_tags_of_a_raider_in_gas()
    {
        ScriptedPlayer first = new();
        ScriptedPlayer second = new(first, Other);
        first.Possess();
        second.Possess();
        (_, double at) = first.Settle(30, 101);
        (_, at) = second.Settle(30, at);
        NetGameplayTag[] tags = [.. GassedEffects.StaminaDrain.GrantedTags.Select(TestGameData.Data.GameplayTags.Find).OfType<NetGameplayTag>()];
        Assert.Equal(3, tags.Length);
        first.Member.Gas.Breathe(first.Raid.WorldSeconds(at));
        second.Service(at += 0.01);
        second.Service(at += 0.01);
        Assert.Equal(1, PlayerBurningTests.Count(second, Bunches.Actor(0, first.Raid.State.TagCountChange(first.Player, [], tags).Write)));

        second.Service(at += 2);
        second.Service(at + 0.01);
        Assert.Equal(1, PlayerBurningTests.Count(second, Bunches.Actor(0, first.Raid.State.TagCountChange(first.Player, tags, []).Write)));
    }

    [Fact]
    public void A_gas_mine_leaves_a_cloud_where_it_burst_and_hurts_nobody()
    {
        Assert.SkipWhen(TestGameData.Data.Items.JumpMines.All(mine => mine.Burst.Leaves is null), "The game data has no mine that leaves something.");
        JumpMineDefinition definition = TestGameData.Data.Items.JumpMines.First(mine => mine.Burst.Leaves is not null);
        ScriptedPlayer session = Ready(out uint frame, out double at);
        Vector3D spawn = session.Member.Spawn.Location;
        Vector3D place = spawn with { X = spawn.X + 300 };
        RaidMine mine = session.Raid.Mines.Place(new RoundShooter(Self, 0, 0, place, false), new PlacedMine(definition, new DeployPlacement(place, default), 0),
            session.Raid.WorldSeconds(at));
        Assert.True(session.Raid.Mines.Hit(mine.Index, 1000, Self, session.Raid.WorldSeconds(at)));
        for (int step = 0; step < 40 && !session.Raid.Mines.All[mine.Index].Gone; step++)
        {
            Assert.Empty(session.Raid.Gas.Live);
            Run(session, ref frame, ref at, 1);
        }

        RaidGasCloud cloud = Assert.Single(session.Raid.Gas.Live);
        Assert.Equal((GasClouds.GasMine, session.Raid.Mines.All[mine.Index].Location), (cloud.Kind, cloud.Location));
        Run(session, ref frame, ref at, 6);
        Assert.InRange(Stamina(session), 65, 85);
        Assert.True(session.Member.Vitals.IsFullHealth);
    }

    private static float Stamina(ScriptedPlayer session) => session.Channels.SimulatedCharacter!.Value.Stamina.Stamina;

    // A possessed player past the spawn-in effect.
    private static ScriptedPlayer Ready(out uint frame, out double at)
    {
        ScriptedPlayer session = new();
        session.Possess();
        (frame, at) = session.Settle(30, 100);
        at += SpawnInEffect.Seconds;
        Run(session, ref frame, ref at, 8);
        return session;
    }

    // Steps of three frames, as long as those take: the gas costs stamina by the raid's clock.
    private static void Run(ScriptedPlayer session, ref uint frame, ref double at, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Service(at += Step);
            frame += 3;
        }
    }

    private static IEnumerable<ChannelBunch> OfClouds(ScriptedPlayer session) => session.Sent.Where(bunch => session.Raid.Channels.GasClouds.Contains(bunch.Channel));

    // The actor and the class default a channel opens with.
    private static (ulong Actor, ulong Archetype) Ids(ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        if (bunch.MustBeMapped)
        {
            MustMapGuids.Read(reader);
        }

        return (NetGuid.Read(reader), NetGuid.Read(reader));
    }

    private static IReadOnlyList<ulong> Roots(ChannelBunch bunch) => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Roots;
}
