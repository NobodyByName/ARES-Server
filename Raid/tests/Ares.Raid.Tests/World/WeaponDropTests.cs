using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>Dropping a firearm that is held, queued, or waiting as the offhand behind a quick-use item.</summary>
public sealed class WeaponDropTests
{
    private const string Pistol = "DA_Item_Pistol_01";
    private const ulong FirstObject = 30;
    private const ulong SecondObject = 31;
    private const ulong UnarmedObject = 32;

    [Fact]
    public void Dropping_the_only_held_firearm_settles_to_empty_hands()
    {
        (RaidInventory inventory, RaidWeapons weapons, Dictionary<Guid, ulong> objects) = OneGun();
        weapons.Apply(new WeaponInput(Drawn, 0, FirstObject, 1), objects);
        Assert.Equal((ulong)WeaponProtocol.FirstWeaponSlot, Field(weapons, Drawn, WeaponProtocol.InventoryCurrentField));

        Assert.True(inventory.Apply(DropCommand(inventory, InventoryBlackboard.Firearm1Slot)));
        weapons.Apply(new WeaponInput(Drawn + 1, 0, FirstObject, 1), objects);

        Assert.Equal((ulong)WeaponProtocol.UnarmedHandle, Field(weapons, Drawn + 1, WeaponProtocol.InventoryCurrentField));
        Assert.Equal((ulong)WeaponProtocol.EquipPhaseIdle, Field(weapons, Drawn + 1, WeaponProtocol.InventoryEquipPhaseField));
        Assert.Equal((ulong)WeaponProtocol.NoItemHandle, Field(weapons, Drawn + 1, WeaponProtocol.InventoryTargetField));
    }

    [Fact]
    public void Dropping_the_held_firearm_with_a_second_equipped_settles_to_the_second()
    {
        (RaidInventory inventory, RaidWeapons weapons, _, _, Dictionary<Guid, ulong> objects) = TwoGuns();
        weapons.Apply(new WeaponInput(Drawn, 0, FirstObject, 1), objects);
        Assert.Equal((ulong)WeaponProtocol.FirstWeaponSlot, Field(weapons, Drawn, WeaponProtocol.InventoryCurrentField));

        Assert.True(inventory.Apply(DropCommand(inventory, InventoryBlackboard.Firearm1Slot)));
        weapons.Apply(new WeaponInput(Drawn + 1, 0, FirstObject, 1), objects);

        // The remaining firearm in the second weapon slot is now the settled item in hand.
        Assert.Equal((ulong)(WeaponProtocol.FirstWeaponSlot + 1), Field(weapons, Drawn + 1, WeaponProtocol.InventoryCurrentField));
        Assert.Equal((ulong)WeaponProtocol.EquipPhaseIdle, Field(weapons, Drawn + 1, WeaponProtocol.InventoryEquipPhaseField));
        Assert.Equal((ulong)WeaponProtocol.NoItemHandle, Field(weapons, Drawn + 1, WeaponProtocol.InventoryTargetField));
    }

    [Fact]
    public void Dropping_the_target_firearm_mid_switch_settles_without_switching_to_a_stale_item()
    {
        (RaidInventory inventory, RaidWeapons weapons, _, _, Dictionary<Guid, ulong> objects) = TwoGuns();
        weapons.Apply(new WeaponInput(Drawn, 0, FirstObject, 1), objects);
        // Start switching from the first firearm to the second.
        weapons.Apply(new WeaponInput(Drawn + 1, 0, SecondObject, 2), objects);
        Assert.Equal((ulong)WeaponProtocol.EquipPhaseUnequipping, Field(weapons, Drawn + 1, WeaponProtocol.InventoryEquipPhaseField));

        Assert.True(inventory.Apply(DropCommand(inventory, InventoryBlackboard.Firearm2Slot)));
        weapons.Apply(new WeaponInput(Drawn + 2, 0, SecondObject, 2), objects);

        Assert.Equal((ulong)WeaponProtocol.FirstWeaponSlot, Field(weapons, Drawn + 2, WeaponProtocol.InventoryCurrentField));
        Assert.Equal((ulong)WeaponProtocol.EquipPhaseIdle, Field(weapons, Drawn + 2, WeaponProtocol.InventoryEquipPhaseField));
        Assert.Equal((ulong)WeaponProtocol.NoItemHandle, Field(weapons, Drawn + 2, WeaponProtocol.InventoryTargetField));
    }

    /// <summary>The client takes any handle but the no-item one for an item's.</summary>
    [Fact]
    public void A_weapon_slot_without_a_gun_has_the_no_item_handle_also_once_its_gun_is_dropped()
    {
        const ulong None = WeaponProtocol.NoItemHandle;
        const ulong First = WeaponProtocol.FirstWeaponSlot;
        RaidWeapons unarmed = new(new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data);
        Assert.Equal((None, None), Guns(unarmed, Drawn));

        (_, RaidWeapons one, _) = OneGun();
        Assert.Equal((First, None), Guns(one, Drawn));

        (RaidInventory inventory, RaidWeapons weapons, _, _, Dictionary<Guid, ulong> objects) = TwoGuns();
        weapons.Apply(new WeaponInput(Drawn, 0, FirstObject, 1), objects);
        Assert.Equal((First, First + 1), Guns(weapons, Drawn));

        Assert.True(inventory.Apply(DropCommand(inventory, InventoryBlackboard.Firearm1Slot)));
        weapons.Apply(new WeaponInput(Drawn + 1, 0, FirstObject, 1), objects);
        Assert.Equal((None, First + 1), Guns(weapons, Drawn + 1));

        Assert.True(inventory.Apply(DropCommand(inventory, InventoryBlackboard.Firearm2Slot)));
        weapons.Apply(new WeaponInput(Drawn + 2, 0, FirstObject, 1), objects);
        Assert.Equal((None, None), Guns(weapons, Drawn + 2));
    }

    [Fact]
    public void Switching_away_from_empty_hands_after_dropping_the_offhand_does_not_fail()
    {
        (RaidInventory inventory, RaidWeapons weapons, Dictionary<Guid, ulong> objects) = OneGun();
        Guid unarmed = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.UnarmedSlot]!.Id;
        objects[unarmed] = UnarmedObject;
        weapons.Apply(new WeaponInput(Drawn, 0, FirstObject, 1), objects);

        Assert.True(inventory.Apply(DropCommand(inventory, InventoryBlackboard.Firearm1Slot)));
        weapons.Apply(new WeaponInput(Drawn + 1, 0, FirstObject, 1), objects);
        weapons.Apply(new WeaponInput(Drawn + 2, 0, UnarmedObject, 2), objects);

        Assert.Equal((ulong)WeaponProtocol.UnarmedHandle, Field(weapons, Drawn + 2, WeaponProtocol.InventoryCurrentField));
    }

    private static (RaidInventory Inventory, RaidWeapons Weapons, Dictionary<Guid, ulong> Objects) OneGun()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        Guid gun = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!.Id;
        inventory.SetChamber(gun, 1);
        return (inventory, new RaidWeapons(inventory, TestGameData.Data), new Dictionary<Guid, ulong> { [gun] = FirstObject });
    }

    private static (RaidInventory Inventory, RaidWeapons Weapons, Guid First, Guid Second, Dictionary<Guid, ulong> Objects) TwoGuns()
    {
        ItemDefinition pistol = TestGameData.Data.Items.ByTechnicalName[Pistol];
        long pistolAsset = pistol.QualityAssetIds.Count > 0 ? pistol.QualityAssetIds[0] : pistol.AssetId;
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons(secondary: pistolAsset));
        Guid first = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!.Id;
        Guid second = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm2Slot]!.Id;
        inventory.SetChamber(first, 1);
        inventory.SetChamber(second, 1);
        return (inventory, new RaidWeapons(inventory, TestGameData.Data), first, second,
            new Dictionary<Guid, ulong> { [first] = FirstObject, [second] = SecondObject });
    }

    private static InventoryCommand DropCommand(RaidInventory inventory, int slot) =>
        ShieldTests.Swap(inventory.Loadout, slot, inventory.Loadout, slot) with { Type = InventoryCommandType.DropItem };

    private static (ulong First, ulong Second) Guns(RaidWeapons weapons, uint frame) =>
        (Field(weapons, frame, WeaponProtocol.InventoryPrimaryField), Field(weapons, frame, WeaponProtocol.InventorySecondaryField));

    private static ulong Field(RaidWeapons weapons, uint frame, int field) =>
        weapons.Variables(frame).Single(variable => variable.Slot == WeaponProtocol.InventorySlot)
            .Values.OfType<PendulumIntegerValue>().Single(value => value.Field == field).Value;
}
