using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The weapon-mod stat modifiers: the baked <c>FWeaponStatModifier</c> math, and a firearm with the game's authored mod
/// values applied (extended magazines add rounds, the active stabilizer raises the fire rate).
/// </summary>
public sealed class WeaponModTests
{
    [Fact]
    public void A_stat_modifier_adds_rounds_and_multiplies_by_its_ratios()
    {
        Assert.Equal(25, new WeaponStatModifier(5, 0, 0).Apply(20));
        Assert.Equal(23, new WeaponStatModifier(0, 1.15, 0).Apply(20), 1e-9);
        Assert.Equal(16, new WeaponStatModifier(0, 0.8, 0).Apply(20), 1e-9);
        Assert.Equal(30, new WeaponStatModifier(5, 1.5, 0).Apply(15), 1e-9);
        Assert.Equal(20, WeaponStatModifier.None.Apply(20));
        Assert.True(WeaponStatModifier.None.IsNone);
        Assert.False(new WeaponStatModifier(5, 0, 0).IsNone);
    }

    [Fact]
    public void An_extended_magazine_adds_its_authored_rounds_and_the_active_stabilizer_raises_the_fire_rate()
    {
        RaidItems items = TestGameData.Raid.Items;
        FirearmDefinition ferro = items.FerroIFirearm;

        FirearmDefinition magazine = items.WithMods(ferro, ["DA_Item_WeaponMod_MagazineMedium_Extended_01"]);
        Assert.Equal(ferro.ClipSize + 4, magazine.ClipSize);

        FirearmDefinition stabilizer = items.WithMods(ferro, ["DA_Item_WeaponMod_Stock_ActiveStabilizer_01"]);
        // The baked multiplier is a single-precision 1.15, so compare within float precision.
        Assert.Equal(ferro.FireRate * 1.15, stabilizer.FireRate, 1e-4);

        // A mod with no server-side effect (a recoil mod) and an unknown mod leave the firearm unchanged.
        Assert.Same(ferro, items.WithMods(ferro, ["DA_Item_WeaponMod_UnderBarrel_VerticalGrip_01"]));
        Assert.Same(ferro, items.WithMods(ferro, ["DA_Item_Not_A_Mod"]));
    }
}
