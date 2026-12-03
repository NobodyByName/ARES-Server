using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>Items players hold that the raid carries without gameplay of their own yet: other weapons, higher qualities and augments without a frame.</summary>
public sealed class HeldItemSupportTests
{
    [Fact]
    public void An_equipped_weapon_the_raid_cannot_draw_is_carried_with_its_mod_container_and_comes_home()
    {
        ItemDefinition weapon = InertWeapon();
        int modSlots = ((StructuralItemSlots)TestGameData.Items.Definitions.ByAsset[weapon.AssetId].SlotConfig!).SlotAssetIds.Count;
        PlayerLoadout loadout = WeaponTests.WithWeapons(weapon: weapon.AssetId);

        RaidInventory inventory = new(TestGameData.Items, loadout);
        RaidWeapons weapons = new(inventory, TestGameData.Data);

        ContainerItem carried = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.Equal(weapon.UsableIndex, carried.AssetIndex);
        Assert.Equal(0, carried.AmmoInClip);
        Assert.Equal(modSlots, inventory.Containers[carried.ModContainerId!.Value].Items.Count);
        Assert.Null(weapons.Firearm);
        InventoryItem home = inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.MainWeapon).Item;
        Assert.Equal((carried.Id.ToString("D"), weapon.AssetId), (home.InstanceId, home.GameAssetId));
    }

    [Fact]
    public void A_player_with_an_equipped_weapon_the_raid_cannot_draw_joins_without_a_held_object_for_it()
    {
        ScriptedPlayer session = new(loadout: WeaponTests.WithWeapons(weapon: InertWeapon().AssetId));

        session.Possess();

        ContainerItem carried = session.Member.Inventory.Containers[session.Member.Inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.Equal(InertWeapon().UsableIndex, carried.AssetIndex);
        Assert.DoesNotContain(carried.Id, session.Player.HeldItems.Keys);
    }

    [Fact]
    public void A_higher_quality_ferro_is_carried_as_the_ferro_and_comes_home_with_its_quality()
    {
        long quality = TestGameData.Items.FerroI.QualityAssetIds[^1];
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons(weapon: quality));

        ContainerItem carried = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.Equal(TestGameData.Items.FerroIIndex, carried.AssetIndex);
        Assert.Equal(TestGameData.Items.FerroI.AssetId, TestGameData.Items.AssetIds[TestGameData.Items.FerroIIndex]);
        InventoryItem home = inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.MainWeapon).Item;
        Assert.Equal((carried.Id.ToString("D"), quality), (home.InstanceId, home.GameAssetId));
    }

    [Fact]
    public void An_augment_without_a_frame_is_carried_in_the_backpack_and_comes_home()
    {
        ItemDefinition augment = TestGameData.Data.Items.All.First(item => item.Category == ItemCategory.Augment
            && !TestGameData.Items.Definitions.SupportsAugment(item.AssetId));
        RaidInventory inventory = new(TestGameData.Items, InventoryTests.StandardLoadout(spareAugmentAssetId: augment.AssetId));

        Assert.Null(inventory.AugmentAssetId);
        Assert.Contains(inventory.Containers[inventory.Backpack].Items, item => item?.AssetIndex == augment.UsableIndex);
        Assert.Contains(inventory.CarriedHome(RaidOutcomes.Extracted), item => item.Place == CarriedPlaces.Backpack && item.Item.GameAssetId == augment.AssetId);
    }

    /// <summary>A carried weapon with mod slots and no held class: one the raid cannot draw or fire yet.</summary>
    internal static ItemDefinition InertWeapon() => TestGameData.Items.Definitions.CarriedItems.First(item => item.Category == ItemCategory.Rifle
        && !TestGameData.Items.HeldItemClasses.ContainsKey(checked((ushort)item.UsableIndex))
        && TestGameData.Items.Definitions.ByAsset[item.AssetId].SlotConfig is StructuralItemSlots);
}
