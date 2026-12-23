using Ares.Common.Game;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>A raider who carries too much, as their own client is shown it and as the server moves them.</summary>
public sealed class PlayerCarriedLoadTests
{
    private const float Limit = 30;

    [Fact]
    public void Carrying_less_than_the_limit_changes_nothing()
    {
        ScriptedPlayer session = Ready(Limit / 2, out _, out _);
        Assert.Empty(Speeds(session));
        Assert.Equal(CarriedMovement.None, session.Channels.MovementLoad);
    }

    [Fact]
    public void Picking_items_up_and_losing_them_changes_the_load()
    {
        ScriptedPlayer session = Ready(0, out uint frame, out double at);
        Load(session, Limit + 10);
        Run(session, ref frame, ref at);
        CarriedMovement expected = CarriedMovement.Of((float)session.Member.Inventory.Weight, Limit, RaidSettings.DefaultOverweightSlowdownPercent);
        Assert.Equal(CarriedLoad.OverEncumbered, expected.Load);
        Assert.Equal(0.75f, expected.SpeedMultiplier);
        Assert.Equal(expected, session.Channels.MovementLoad);
        Assert.Equal(expected.SpeedMultiplier, Speeds(session)[^1]);

        session.Sent.Clear();
        Unload(session);
        Run(session, ref frame, ref at);
        Assert.Equal(CarriedMovement.None, session.Channels.MovementLoad);
        Assert.Equal([1f], Speeds(session));
    }

    [Fact]
    public void A_shock_replaces_the_slowdown_and_gives_it_back()
    {
        ScriptedPlayer session = Ready(Limit + 10, out uint frame, out double at);
        float slowed = session.Channels.MovementLoad.SpeedMultiplier;
        session.Sent.Clear();
        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        Run(session, ref frame, ref at);
        at += 1;
        Run(session, ref frame, ref at);
        Assert.Equal([ElectrifiedEffects.SlowMaxSpeedModifier, slowed], Speeds(session));
    }

    [Fact]
    public void Dying_takes_the_load_off()
    {
        ScriptedPlayer session = Ready(Limit + 35, out uint frame, out double at);
        Assert.Equal(CarriedLoad.SuperHeavy, session.Channels.MovementLoad.Load);
        session.Sent.Clear();
        Assert.True(session.Member.Vitals.Kill());
        Run(session, ref frame, ref at);
        Assert.Equal([1f], Speeds(session));
    }

    [Fact]
    public void Other_players_see_the_weight_and_from_the_limit_on_the_lowered_speed_and_the_loads_tags()
    {
        ScriptedPlayer session = Ready(0, out uint frame, out double at);
        ScriptedPlayer other = new(session, 43);
        other.Possess();
        (_, at) = other.Settle(30, at);
        Watch(session, other, ref frame, ref at);

        // The weight of a raider below the limit changes alone.
        WeightAttributes before = Weight(session);
        Load(session, Limit / 2);
        Watch(session, other, ref frame, ref at);
        WeightAttributes light = Weight(session);
        Assert.Equal(1, Shown(session, other, light, before, null, [], []));

        // The load comes in one update: speed and weight, then the tag.
        Load(session, Limit + 1);
        Watch(session, other, ref frame, ref at);
        WeightAttributes heavy = Weight(session);
        string[] heavyTags = [GameNames.GraphTags.AttributeMovementHeavy];
        Assert.Equal(1, Shown(session, other, heavy, light, 0.75f, [], heavyTags));

        // Far above the limit the speed stays, and the tags that force the walk and block the jump come too.
        Load(session, Limit + 35);
        Watch(session, other, ref frame, ref at);
        WeightAttributes loaded = Weight(session);
        string[] walkTags = [GameNames.GraphTags.AttributeMovementSuperHeavy, GameNames.CarriedLoadEffects.JumpBlock];
        Assert.Equal(1, Shown(session, other, loaded, heavy, null, [], walkTags));

        Unload(session);
        Watch(session, other, ref frame, ref at);
        Assert.Equal(1, Shown(session, other, Weight(session), loaded, 1, [.. heavyTags, .. walkTags], []));
    }

    [Fact]
    public void A_raider_who_shows_up_overloaded_is_shown_so()
    {
        ScriptedPlayer session = Ready(Limit + 1, out uint frame, out double at);
        ScriptedPlayer other = new(session, 43);
        other.Possess();
        (_, at) = other.Settle(30, at);
        Watch(session, other, ref frame, ref at);
        WeightAttributes heavy = Weight(session);
        Assert.Equal(1, Shown(session, other, heavy, heavy, 0.75f, [], [GameNames.GraphTags.AttributeMovementHeavy]));
    }

    private static WeightAttributes Weight(ScriptedPlayer session) => WeightAttributes.Of(session.Member.Inventory, session.Member.Skills);

    // How often the other client was sent this change of the raider's weight, speed and tags.
    private static int Shown(ScriptedPlayer session, ScriptedPlayer other, WeightAttributes weight, WeightAttributes before, float? speed, string[] removed, string[] added)
    {
        WorldState state = session.Raid.State;
        HealthAttributes health = HealthAttributes.Of(session.Member.Vitals);
        ChannelBunch expected = Bunches.Actor(0, writer =>
        {
            state.ObservedAttributesContent(session.Player, health, health, (weight, before), speed).Write(writer);
            if (removed.Length + added.Length > 0)
            {
                state.TagCountChange(session.Player, Tags(removed), Tags(added)).Write(writer);
            }
        });
        return other.Sent.Count(bunch => bunch.PayloadBits == expected.PayloadBits && bunch.Payload.AsSpan().SequenceEqual(expected.Payload));
    }

    private static NetGameplayTag[] Tags(string[] names) => [.. names.Select(TestGameData.Raid.Data.GameplayTags.Find).OfType<NetGameplayTag>()];

    // Lets both players' services run until the other client has the raider's latest state.
    private static void Watch(ScriptedPlayer session, ScriptedPlayer other, ref uint frame, ref double at)
    {
        for (int step = 0; step < 3; step++)
        {
            Run(session, ref frame, ref at);
            other.Service(at);
        }
    }

    // Picks up the heaviest item there is until the raider carries at least this weight.
    private static void Load(ScriptedPlayer session, double weight)
    {
        while (session.Member.Inventory.Weight < weight)
        {
            Assert.Equal(1, session.Member.Inventory.PickUp(new ContainerItem(Heaviest(session), Guid.NewGuid(), 1, 1)));
        }
    }

    private static void Unload(ScriptedPlayer session)
    {
        HashSet<ushort> heaviest = [Heaviest(session)];
        Assert.True(session.Member.Inventory.Take(heaviest, session.Member.Inventory.Carrying(heaviest)));
    }

    private static ushort Heaviest(ScriptedPlayer session) => session.Member.Inventory.Items.UnitWeights.MaxBy(item => item.Value).Key;

    // A possessed player who carries at least this weight, past the spawn-in effect, with its abilities granted.
    private static ScriptedPlayer Ready(double weight, out uint frame, out double at)
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        (frame, at) = session.Settle(30, 100);
        at += SpawnInEffect.Seconds;
        Load(session, weight);
        Run(session, ref frame, ref at);
        return session;
    }

    private static void Run(ScriptedPlayer session, ref uint frame, ref double at)
    {
        for (int step = 0; step < 8; step++)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Input(frame + 3, frame + 4, position: session.Member.Spawn.Location);
            frame += 4;
            session.Service(at += 0.05);
        }
    }

    // The current values of the speed attribute the client was sent.
    private static List<float> Speeds(ScriptedPlayer session) =>
        [.. InventoryTests.AttributeDeliveries(session).Select(values => values.GetValueOrDefault($"{PropertyNames.MaxSpeedModifier}.{PropertyNames.CurrentValue}")).OfType<float>()];
}
