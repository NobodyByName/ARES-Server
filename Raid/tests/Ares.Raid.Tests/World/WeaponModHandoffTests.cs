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
        FirearmStats plain = FirearmStats.Of(TestGameData.Items.Firearms[gun.AssetIndex], 0, []);
        FirearmStats expected = FirearmStats.Of(TestGameData.Items.Firearms[gun.AssetIndex], 0, [definition]);
        Assert.NotEqual(Values(plain), Values(expected));
        Assert.Equal(Values(expected), Values(inventory.Firearm(gun)!));

        // An installed mod adds its own weight to the same loadout without it.
        double modWeight = TestGameData.Items.Definitions.ItemWeight(modAsset);
        Assert.True(modWeight > 0);
        Assert.Equal(new RaidInventory(TestGameData.Items, WeaponTests.WithWeapons()).Weight + modWeight, inventory.Weight, precision: 9);

        IReadOnlyList<CarriedItem> carried = inventory.CarriedHome(RaidOutcomes.Extracted, out _);
        CarriedItem home = Assert.Single(carried, item => item.Place == CarriedPlaces.MainWeapon);
        Assert.Equal(weaponId, home.Item.InstanceId);
        CarriedMod reported = Assert.Single(home.Mods);
        Assert.Equal(modSlot, reported.Slot);
        Assert.Equal(modId, reported.Item.InstanceId);
        Assert.Equal(modAsset, reported.Item.GameAssetId);
        Assert.Equal(0.8, reported.Item.Durability);
        Assert.Equal(1, reported.Item.MaxDurability);
    }

    [Fact]
    public void A_dropped_modded_weapon_takes_its_mods_weight_along_and_comes_back_without_them()
    {
        RaidInventory inventory = new(TestGameData.Items, ModdedLoadout().Loadout);
        ContainerItem gun = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        double gunWeight = TestGameData.Items.UnitWeights[gun.AssetIndex] + (gun.AmmoInClip * TestGameData.Items.HeavyAmmo.Weight);
        RaidInventory bare = new(TestGameData.Items, WeaponTests.WithWeapons());
        InventoryCommand swap = ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.Firearm1Slot, inventory.Loadout, InventoryBlackboard.Firearm1Slot);
        InventoryCommand drop = swap with { Type = InventoryCommandType.DropItem };

        Assert.True(inventory.Apply(drop));
        Assert.True(inventory.TryTakeDropped(out ContainerItem dropped));

        Assert.True(bare.Apply(drop));
        Assert.Equal(bare.Weight, inventory.Weight, precision: 9);
        Assert.DoesNotContain(inventory.CarriedHome(RaidOutcomes.Extracted), item => item.Mods.Count > 0);

        // Its old mod container still holds the mods and is not given out again.
        Assert.Equal(1, inventory.PickUp(dropped));
        ContainerItem held = Assert.Single(inventory.Containers[inventory.Backpack].Items.OfType<ContainerItem>(), item => item.Id == gun.Id);
        Assert.NotEqual(gun.ModContainerId, held.ModContainerId);
        Assert.All(inventory.Containers[held.ModContainerId!.Value].Items, Assert.Null);
        Assert.Equal(bare.Weight + gunWeight, inventory.Weight, precision: 9);
        Assert.Empty(Assert.Single(inventory.CarriedHome(RaidOutcomes.Extracted), item => item.Item.InstanceId == gun.Id.ToString("D")).Mods);
    }

    [Fact]
    public void A_modded_weapon_in_an_open_world_container_does_not_count_until_it_is_taken_back()
    {
        RaidInventory inventory = new(TestGameData.Items, ModdedLoadout().Loadout);
        RaidInventory bare = new(TestGameData.Items, WeaponTests.WithWeapons());
        double carried = inventory.Weight;
        int loot = inventory.OpenWorldContainer([null], TestGameData.Items.UnitWeights);
        Assert.Equal(loot, bare.OpenWorldContainer([null], TestGameData.Items.UnitWeights));

        InventoryCommand away = ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.Firearm1Slot, loot, 0);
        Assert.True(inventory.Apply(away));
        Assert.True(bare.Apply(away));
        Assert.Equal(bare.Weight, inventory.Weight, precision: 9);

        Assert.True(inventory.Apply(ShieldTests.Swap(loot, 0, inventory.Loadout, InventoryBlackboard.Firearm1Slot)));
        Assert.Equal(carried, inventory.Weight, precision: 9);
        Assert.Single(Assert.Single(inventory.CarriedHome(RaidOutcomes.Extracted), item => item.Place == CarriedPlaces.MainWeapon).Mods);
    }

    [Fact]
    public void Every_quality_of_a_weapon_has_the_mod_slots_of_its_mod_container()
    {
        LoadoutDefinitions definitions = TestGameData.Items.Definitions;
        Assert.All(definitions.All.Where(item => item.SlotConfig is StructuralItemSlots && definitions.SupportsCarriedItem(item.GameAssetId)), item =>
            Assert.Equal(((StructuralItemSlots)item.SlotConfig!).SlotAssetIds.Count, TestGameData.Items.Traits.Of(definitions.UsableIndex(item.GameAssetId)).ModSlotCount));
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
        mod.Modifiers.Stats.ContainsKey(WeaponStat.ClipSize) || mod.Modifiers.Stats.ContainsKey(WeaponStat.FireRate) || mod.Modifiers.Stats.ContainsKey(WeaponStat.ReloadTime);

    private static (int Clip, double Rate, double Reload) Values(FirearmStats stats) => (stats.ClipSize, stats.FireRate, stats.ReloadSeconds);
}
