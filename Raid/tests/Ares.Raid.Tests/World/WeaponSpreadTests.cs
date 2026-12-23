using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory.Handling;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using static Ares.Raid.Tests.World.HandlingRig;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The spread of made-up guns, against values worked out by hand from the client's formulas. Every change blends over a
/// second in a straight line. The client counts it in steps of 1/75 s and from the end of the tick it happens on: on that
/// tick it is 1/150 of the way, 14 ticks later 71/150.
/// </summary>
public sealed class WeaponSpreadTests
{
    /// <summary>The spread is stored in steps of 0.0015, and up to three stored values make it up.</summary>
    private const double Tolerance = 0.003;

    private const double Begun = 1 / 150.0;
    private const double Halfway = 71 / 150.0;

    /// <summary>A tick by which a change on the first one is over; changes at its number take the shares above.</summary>
    private const int Settled = 60;

    /// <summary>A weight that keeps a weighted curve between two keys a second and 1 apart straight.</summary>
    private const float Straight = 0.47140452f;

    private static readonly Guid s_gun = Guid.NewGuid();

    private static readonly SpreadSettings s_settings = new(SpreadProfile.Default, new SpreadCurves([Key(0, 0), Key(1, 1)], [Key(0, 0), Key(1, 1)], [Key(0, 0), Key(1, 1)],
        [Key(0, 0), Key(1, 1)], [Key(0, 0), Key(1, 1)], [Key(0, 0), Key(1, 1)], [new WeightedCurveKey(0, 0, 1, Straight, 1, Straight), new WeightedCurveKey(1, 1, 1, Straight, 1, Straight)]));

    [Fact]
    public void A_shot_on_the_tick_that_ends_the_aim_spreads_as_an_aimed_one()
    {
        // Aiming leaves 0.3 of the spread at rest, 1, and half of what a shot adds, 1 for good and 2 for 0.3 s.
        FirearmStats gun = Gun(SpreadProfile.Default with
        {
            Modes = [.. SpreadProfile.Default.Modes.Select(mode => mode with { ZoomFireMultiplier = 0.5 })],
            FireGain = [Key(0, 1), Key(4, 1)],
            RecoverySeconds = 1000,
        });
        WeaponSpread spread = new();
        for (int tick = 0; tick < Settled; tick++)
        {
            spread = spread.Advance(s_settings, Tick(tick, gun, s_gun) with { ZoomedShot = true, Zoomed = true });
        }

        Assert.Equal(0.3, Current(spread), Tolerance);
        spread = spread.Advance(s_settings, Tick(Settled, gun, s_gun) with { Fired = true, ZoomedShot = true });
        Assert.Equal(0.5, Fire(spread), Tolerance);
        Assert.Equal(Hip(Begun) + 2, Current(spread), Tolerance);

        for (int tick = 1; tick <= 14; tick++)
        {
            spread = spread.Advance(s_settings, Tick(Settled + tick, gun, s_gun));
        }

        Assert.Equal(Hip(Halfway), Current(spread), Tolerance);
        return;

        static double Hip(double share) => 0.3 + (0.7 * share) + (0.5 * (0.5 + (0.5 * share)));
    }

    [Fact]
    public void Another_gun_blends_over_from_the_spread_of_the_one_before()
    {
        FirearmStats narrow = Gun(AtRest(2));
        FirearmStats wide = Gun(AtRest(4));
        Guid next = Guid.NewGuid();
        WeaponSpread spread = new();
        for (int tick = 0; tick < Settled; tick++)
        {
            spread = spread.Advance(s_settings, Tick(tick, narrow, s_gun));
        }

        Assert.Equal(2, Current(spread), Tolerance);
        spread = spread.Advance(s_settings, Tick(Settled, wide, next));
        Assert.Equal(2 + (2 * Begun), Current(spread), Tolerance);
        Assert.Equal(1UL, Stored(spread.Values(gun => gun == next ? 1UL : 0), WeaponHandlingFields.WeaponField));
        for (int tick = 1; tick <= 14; tick++)
        {
            spread = spread.Advance(s_settings, Tick(Settled + tick, wide, next));
        }

        Assert.Equal(2 + (2 * Halfway), Current(spread), Tolerance);
        return;

        static SpreadProfile AtRest(double amount) => SpreadProfile.Default with { Modes = [.. SpreadProfile.Default.Modes.Select(mode => mode with { Amount = amount })] };
    }

    [Fact]
    public void A_new_character_has_the_spread_a_new_client_has()
    {
        WeaponSpread spread = new();

        // The gun is a link, to none at first; the rest are numbers.
        Assert.Equal(0UL, Stored(spread.Values(_ => 1), WeaponHandlingFields.WeaponField));
        Assert.All(spread.Values(_ => 0).Where(value => value.Field != WeaponHandlingFields.WeaponField),
            value => Assert.Equal((value.Field, Default(value.Field)), (value.Field, value.Value)));
        Assert.Equal(DefaultFlags & WeaponHandlingFields.FirePendingFlag, spread.Flags);

        // It opens up from nothing to the spread at rest, 1.
        spread = spread.Advance(s_settings, Tick(0));
        Assert.Equal(Begun, Current(spread), Tolerance);
        for (int tick = 1; tick <= 14; tick++)
        {
            spread = spread.Advance(s_settings, Tick(tick));
        }

        Assert.Equal(Halfway, Current(spread), Tolerance);
    }

    private static double Current(WeaponSpread spread) => Read(spread.Values(_ => 0), WeaponHandlingFields.SpreadField, 0, WeaponHandlingFields.MostSpread);

    private static double Fire(WeaponSpread spread) => Read(spread.Values(_ => 0), WeaponHandlingFields.FireSpreadField, 0, WeaponHandlingFields.MostSpread);
}
