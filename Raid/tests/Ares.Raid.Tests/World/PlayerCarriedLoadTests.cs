using Ares.Common.Game;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;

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
