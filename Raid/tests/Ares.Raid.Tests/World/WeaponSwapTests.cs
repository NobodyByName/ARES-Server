using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>A raider who fires one gun, then draws another.</summary>
public sealed class WeaponSwapTests
{
    private const string Rifle = "DA_Item_BattleRifle_SemiAuto_Light_01";
    private const string Pistol = "DA_Item_Pistol_01";
    private const string Launcher = "DA_Item_Launcher_AntiArc_Medium_01";
    private const ulong FirstObject = 30;
    private const ulong SecondObject = 31;

    /// <summary>The first gun's shot.</summary>
    private const uint FirstShot = Drawn + 1;

    /// <summary>The second gun's shot, once it is drawn.</summary>
    private const uint SecondShot = 121;

    [Fact]
    public void A_hit_waits_for_the_shot_of_its_own_frame_whatever_the_gun_before_fired()
    {
        Swapped raider = Swap(Rifle, Pistol);

        // Both guns' first shots have the same number. The pistol's hit comes with the input that fires it.
        Assert.Null(raider.Weapons.Report(1, SecondShot));
        raider.Apply(SecondShot, Fire | Pressed);

        Assert.Equal(raider.Second, raider.Weapons.Report(1, SecondShot)!.Gun);
    }

    [Fact]
    public void A_hit_reported_before_the_second_gun_fired_is_the_first_guns()
    {
        Swapped raider = Swap(Rifle, Pistol);
        raider.Apply(SecondShot, Fire | Pressed);

        Assert.Equal(raider.First, raider.Weapons.Report(1, SecondShot - 1)!.Gun);
        Assert.Equal(raider.Second, raider.Weapons.Report(1, SecondShot)!.Gun);
        Assert.Null(raider.Weapons.Report(1, SecondShot));
    }

    [Fact]
    public void A_launchers_round_takes_no_hit_of_the_gun_drawn_after_it()
    {
        Swapped raider = Swap(Launcher, Pistol);
        raider.Apply(SecondShot, Fire | Pressed);

        Assert.Equal(raider.Second, raider.Weapons.Report(1, SecondShot)!.Gun);
        Assert.Null(raider.Weapons.Report(1, SecondShot));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_gun_put_away_loses_its_cooldown_unless_it_is_drawn_again_at_once(bool turnsBack)
    {
        Swapped raider = Arm(TestGameData.Items.FerroI.TechnicalName, Pistol);
        raider.Apply(FirstShot, Fire | Pressed);
        long cooldown = (long)Read(raider.Weapons, WeaponProtocol.WeaponFireCooldownField, FirstShot);

        // The put-away ends well before the cooldown does.
        const uint Asked = 5;
        uint end = FirstShot + (uint)Ceiling(cooldown) - 3;
        for (uint frame = FirstShot + 1; frame <= end; frame++)
        {
            (ulong item, byte change) = turnsBack && frame > FirstShot + Asked ? (FirstObject, (byte)2) : (SecondObject, (byte)1);
            raider.Draw(frame, item, change);
        }

        long left = cooldown - ((end - FirstShot) * Tick);
        Assert.True(left > 0);
        Assert.Equal(turnsBack ? (ulong)left : 0, Read(raider.Weapons, WeaponProtocol.WeaponFireCooldownField, end));
    }

    // The first gun fires, then the second is drawn.
    private static Swapped Swap(string first, string second)
    {
        Swapped raider = Arm(first, second);
        raider.Apply(FirstShot, Fire | Pressed);
        for (uint frame = FirstShot + 1; frame < SecondShot; frame++)
        {
            raider.Draw(frame, SecondObject, 1);
        }

        Assert.Equal(1, raider.Weapons.ShotsFired);
        return raider;
    }

    private static Swapped Arm(string first, string second)
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons(weapon: Asset(first), secondary: Asset(second)));
        Guid[] guns = [.. new[] { InventoryBlackboard.Firearm1Slot, InventoryBlackboard.Firearm2Slot }.Select(slot => inventory.Containers[inventory.Loadout].Items[slot]!.Id)];
        foreach (Guid gun in guns)
        {
            inventory.SetChamber(gun, 1);
        }

        Swapped raider = new(new RaidWeapons(inventory, TestGameData.Data), guns[0], guns[1]);
        raider.Weapons.Apply(new WeaponInput(Drawn, 0, 0, 0), raider.Objects);
        return raider;

        static long Asset(string name)
        {
            ItemDefinition gun = TestGameData.Data.Items.ByTechnicalName[name];
            return gun.QualityAssetIds.Count > 0 ? gun.QualityAssetIds[0] : gun.AssetId;
        }
    }

    /// <summary>A raider with two guns.</summary>
    private sealed record Swapped(RaidWeapons Weapons, Guid First, Guid Second)
    {
        private (ulong Item, byte Change) _drawn;

        internal Dictionary<Guid, ulong> Objects { get; } = new() { [First] = FirstObject, [Second] = SecondObject };

        internal void Draw(uint frame, ulong item, byte change)
        {
            _drawn = (item, change);
            Apply(frame, 0);
        }

        internal void Apply(uint frame, ulong flags) => Weapons.Apply(new WeaponInput(frame, flags, _drawn.Item, _drawn.Change), Objects);
    }
}
