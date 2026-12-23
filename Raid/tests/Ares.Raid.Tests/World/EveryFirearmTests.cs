using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>What every firearm of the game does alike: it is drawn, fires, takes its own ammunition, reloads and comes home.</summary>
public sealed class EveryFirearmTests
{
    private const uint Press = Drawn + 60;

    public static TheoryData<string> Firearms => [.. TestGameData.Items.Definitions.CarriedItems
        .Where(item => TestGameData.Items.Firearms.ContainsKey(checked((ushort)item.UsableIndex))).Select(item => item.TechnicalName)];

    [Fact]
    public void Every_firearm_of_the_game_can_be_carried_into_a_raid()
    {
        Assert.Equal(TestGameData.Items.Firearms.Count, Firearms.Count);
        Assert.All(TestGameData.Items.Firearms.Keys, gun => Assert.Contains(gun, TestGameData.Items.HeldItemClasses.Keys));
    }

    [Theory]
    [MemberData(nameof(Firearms))]
    public void A_firearm_is_drawn_fires_reloads_and_comes_home(string name)
    {
        (RaidInventory inventory, RaidWeapons weapons, ContainerItem gun) = Armed(name, 2 * Stack(name));
        FirearmStats stats = Stats(inventory, gun);
        Assert.Equal(name, weapons.Firearm);
        Assert.Equal(stats.ClipSize, Loaded(inventory, gun).AmmoInClip);
        Assert.Equal(WeaponProtocol.FirstWeaponSlot, weapons.Variables(Drawn).Single(node => node.DescriptorId == Layout(weapons, Drawn).Descriptor).Slot);

        // Four seconds of trigger charge and fire every kind; the charged bursts go with the release.
        weapons.Apply(new WeaponInput(Press, Fire | Pressed, 0, 0));
        const uint Released = Press + (uint)(4 / PawnBlackboard.TickSeconds);
        Run(weapons, Press + 1, Released - 1, Fire);
        Run(weapons, Released, Released + 30, 0);
        Assert.True(weapons.ShotsFired > 0, "it fired nothing");
        int left = Loaded(inventory, gun).AmmoInClip;
        Assert.True(left < stats.ClipSize, "its shots cost no round");

        int reserve = inventory.Rounds(Ammo(gun));
        weapons.Apply(new WeaponInput(Released + 31, Reload, 0, 0));
        Run(weapons, Released + 32, Released + 32 + (uint)(30 / PawnBlackboard.TickSeconds), 0);
        int loaded = Loaded(inventory, gun).AmmoInClip;
        Assert.True(loaded > left, "it did not reload");
        Assert.Equal(stats.Firearm.OneAmmoReloadsFullClip ? 1 : loaded - left, reserve - inventory.Rounds(Ammo(gun)));

        CarriedItem home = inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.MainWeapon);
        Assert.Equal(gun.Id.ToString("D"), home.Item.InstanceId);
        Assert.True(home.Item.Durability < gun.Durability, "its shots did not wear it");
    }

    [Theory]
    [MemberData(nameof(Firearms))]
    public void The_weapon_weight_skill_halves_a_loaded_firearm(string name)
    {
        PlayerLoadout loadout = Loadout(name, Stack(name));
        RaidInventory plain = new(TestGameData.Items, loadout);
        RaidInventory lighter = new(TestGameData.Items, loadout, lighterWeapons: true);

        ContainerItem gun = plain.Containers[plain.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.True(gun.AmmoInClip > 0);
        int rounds = Stats(plain, gun).Firearm.OneAmmoReloadsFullClip ? 0 : gun.AmmoInClip;
        double weight = TestGameData.Items.UnitWeights[gun.AssetIndex] + (rounds * TestGameData.Items.UnitWeights[Ammo(gun)]);
        Assert.Equal(weight / 2, plain.Weight - lighter.Weight, 6);
    }

    private static int Stack(string gun) =>
        TestGameData.Items.MaxAmount(checked((ushort)TestGameData.Items.Traits.Of(TestGameData.Data.Items.ByTechnicalName[gun].UsableIndex).Ammunition!.Value));
}
