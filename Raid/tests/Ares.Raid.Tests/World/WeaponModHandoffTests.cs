using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The raid handoff of a weapon with an installed mod: the raid parses the mod out of the loadout tree, carries it in
/// the weapon's mod container, fires with its stats, and reports the layout home.
/// </summary>
public sealed class WeaponModHandoffTests
{
    [Fact]
    public void A_modded_weapon_enters_the_raid_with_its_mod_and_carries_it_home()
    {
        (PlayerLoadout loadout, string weaponId, string modId, long modAsset, int modSlot) = ModdedLoadout();
        ScriptedPlayer session = new(loadout: loadout);
        session.Possess();

        RaidInventory inventory = session.Member.Inventory;
        ContainerItem gun = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.Equal(Guid.Parse(weaponId), gun.Id);
        int container = gun.ModContainerId!.Value;
        ContainerItem mod = Assert.IsType<ContainerItem>(inventory.Containers[container].Items[modSlot]);
        Assert.Equal(Guid.Parse(modId), mod.Id);
        Assert.Equal(TestGameData.Items.Definitions.UsableIndex(modAsset), mod.AssetIndex);

        // The gun fires with the mod's stats, not the bare firearm's.
        WeaponModDefinition definition = TestGameData.Items.WeaponMods[mod.AssetIndex];
        FirearmStats plain = FirearmStats.Of(TestGameData.Items.Firearms[gun.AssetIndex], []);
        FirearmStats expected = FirearmStats.Of(TestGameData.Items.Firearms[gun.AssetIndex], [definition]);
        Assert.NotEqual(plain, expected);
        Assert.Equal(expected, inventory.Firearm(gun));

        // An installed mod adds no carried weight of its own: the same loadout without the mod weighs the same.
        ScriptedPlayer bare = new(loadout: WeaponTests.WithWeapons());
        bare.Possess();
        Assert.Equal(bare.Member.Inventory.Weight, inventory.Weight);

        IReadOnlyList<CarriedItem> carried = inventory.CarriedHome(RaidOutcomes.Extracted, out _);
        CarriedItem home = Assert.Single(carried, item => item.Place == CarriedPlaces.MainWeapon);
        Assert.Equal(weaponId, home.Item.InstanceId);
        CarriedMod reported = Assert.Single(home.Mods!);
        Assert.Equal(modSlot, reported.Slot);
        Assert.Equal(modId, reported.Item.InstanceId);
        Assert.Equal(modAsset, reported.Item.GameAssetId);
        Assert.Equal(0.8, reported.Item.Durability);
        Assert.Equal(1, reported.Item.MaxDurability);
    }

    // The loadout WeaponTests.WithWeapons builds, with a stat-changing mod installed in the first slot that accepts one.
    private static (PlayerLoadout Loadout, string WeaponId, string ModId, long ModAsset, int ModSlot) ModdedLoadout()
    {
        PlayerLoadout loadout = WeaponTests.WithWeapons();
        LoadoutDefinitions definitions = TestGameData.Items.Definitions;
        InventoryItem weapon = loadout.Items.Single(item => item.GameAssetId == TestGameData.Items.FerroI.AssetId);
        StructuralItemSlots slots = (StructuralItemSlots)definitions.ByAsset[weapon.GameAssetId].SlotConfig!;
        for (int index = 0; index < slots.SlotAssetIds.Count; index++)
        {
            SingleItemSlot slot = (SingleItemSlot)definitions.ByAsset[slots.SlotAssetIds[index]].SlotConfig!;
            foreach (long asset in slot.AllowedSlotAssetIds)
            {
                ushort usable = checked((ushort)definitions.UsableIndex(asset));
                if (!TestGameData.Items.WeaponMods.TryGetValue(usable, out WeaponModDefinition? mod) || !ChangesStats(mod))
                {
                    continue;
                }

                string modId = Guid.NewGuid().ToString("D");
                InventoryItem modSlotNode = loadout.Items.Single(item => item.InstanceId == weapon.Slots[index]);
                InventoryItem installed = new(modId, asset, 1, [], 0.8, 1, "", "mod-test", 0);
                PlayerLoadout modded = loadout with
                {
                    Items = [.. loadout.Items.Select(item => item.InstanceId == modSlotNode.InstanceId ? item with { Slots = [modId] } : item), installed],
                };
                return (modded, weapon.InstanceId, modId, asset, index);
            }
        }

        throw new InvalidOperationException("The Ferro has no mod slot accepting a stat-changing mod");
    }

    private static bool ChangesStats(WeaponModDefinition mod) =>
        mod.ClipSize != WeaponStatModifier.None || mod.FireRate != WeaponStatModifier.None || mod.ReloadTime != WeaponStatModifier.None;
}
