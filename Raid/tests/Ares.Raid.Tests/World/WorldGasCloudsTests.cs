using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>When clouds of gas have their effect, and what a breath of it costs a raider, without a client.</summary>
public sealed class WorldGasCloudsTests
{
    [Theory]
    [InlineData(1.0 / 30)]
    [InlineData(0.05)]
    [InlineData(0.5)]
    public void A_cloud_has_its_effect_as_it_spreads_and_every_second_until_it_goes(double tick)
    {
        List<double> doses = [];
        int given = 0;
        WorldGasClouds clouds = new(_ => given++);
        clouds.Spread(GasClouds.GasMine, default, 5);
        for (int step = 0; step * tick <= 12; step++)
        {
            double world = 5 + (step * tick);
            clouds.Advance(world);
            doses.AddRange(Enumerable.Repeat(world, given - doses.Count));
            Assert.Equal(world < 15 ? 1 : 0, clouds.Live.Count);
        }

        Assert.Equal(10, doses.Count);
        Assert.All(doses.Index(), dose => Assert.InRange(dose.Item, 5 + dose.Index - 1e-6, 5 + dose.Index + tick));
    }

    [Fact]
    public void An_advance_that_skipped_doses_gives_one_and_none_after_the_end()
    {
        int doses = 0;
        WorldGasClouds clouds = new(_ => doses++);
        clouds.Spread(GasClouds.GasMine, default, 0);
        clouds.Advance(4.5);
        Assert.Equal(1, doses);
        clouds.Advance(5);
        Assert.Equal(2, doses);
        clouds.Advance(20);
        Assert.Equal(2, doses);
        Assert.Empty(clouds.Live);
    }

    [Fact]
    public void A_breath_takes_stamina_every_tenth_of_a_second_but_not_at_once()
    {
        PlayerGas gas = new(new ScriptedPlayer().Member.Vitals);
        gas.Breathe(10);
        Assert.Equal((0f, 10.0), (gas.Take(10), gas.SinceAt(10)));
        Assert.Equal(6, gas.Take(10.1));
        Assert.Equal(12, gas.Take(10.35));
        Assert.Equal(72, gas.Take(30));
        Assert.Null(gas.SinceAt(11.5));
        Assert.Equal(0, gas.Take(40));
    }

    [Fact]
    public void Another_breath_makes_the_gas_last_longer_at_the_same_rate()
    {
        PlayerGas gas = new(new ScriptedPlayer().Member.Vitals);
        gas.Breathe(10);
        gas.Breathe(11);
        Assert.Equal(10, gas.SinceAt(12.4));
        Assert.Null(gas.SinceAt(12.5));
        Assert.Equal(25 * GassedEffects.StaminaPerExecution, gas.Take(20));

        gas.Breathe(20);
        Assert.Equal((20.0, 0f), (gas.SinceAt(20), gas.Take(20)));
    }

    [Fact]
    public void Who_goes_down_or_leaves_has_no_gas_in_them_and_breathes_none()
    {
        ScriptedPlayer session = new();
        PlayerGas gas = session.Member.Gas;
        gas.Breathe(10);
        Assert.True(session.Member.Vitals.Down());
        Assert.Equal((null, 0f), (gas.SinceAt(10.5), gas.Take(10.5)));
        gas.Breathe(11);
        Assert.Null(gas.SinceAt(11));

        PlayerGas left = new(new ScriptedPlayer().Member.Vitals);
        left.Breathe(10);
        left.Close();
        left.Breathe(10.2);
        Assert.Null(left.SinceAt(10.3));
    }
}
