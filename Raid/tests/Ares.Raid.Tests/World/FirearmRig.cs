using Ares.Common.Game.Inventory;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>
/// A raider with a gun in hand, for the tests of the guns: the input flags a client sends, frames of input, and what the
/// gun's node tells the clients.
/// </summary>
internal static class FirearmRig
{
    /// <summary>The trigger is held and may fire.</summary>
    internal const ulong Fire = (1UL << WeaponProtocol.FireDownBit) | (1UL << WeaponProtocol.AllowPrimaryBit);

    /// <summary>The trigger was pressed on this frame.</summary>
    internal const ulong Pressed = 1UL << WeaponProtocol.FirePressedBit;

    /// <summary>The reload button is down.</summary>
    internal const ulong Reload = 1UL << WeaponProtocol.ReloadDownBit;

    /// <summary>The aim button is down.</summary>
    internal const ulong Aim = 1UL << WeaponProtocol.SecondaryDownBit;

    /// <summary>The frame of the first input, which draws the gun.</summary>
    internal const uint Drawn = 30;

    /// <summary>One tick in the client's time units.</summary>
    internal const long Tick = PawnBlackboard.TimePerTick;

    /// <summary>
    /// A loadout gun in hand after the first input, with <paramref name="rounds"/> of its own ammunition carried: one
    /// stack in the loadout, which loads the gun at the raid's start, and the rest picked up.
    /// </summary>
    /// <param name="name">The gun's technical name.</param>
    /// <param name="rounds">Rounds carried.</param>
    /// <param name="quality">Its quality level, from 0.</param>
    /// <param name="mods">Technical names of its installed mods, each in the slot that takes it.</param>
    internal static (RaidInventory Inventory, RaidWeapons Weapons, ContainerItem Gun) Armed(string name, int rounds, int quality = 0, params string[] mods)
    {
        ushort ammo = checked((ushort)TestGameData.Items.Traits.Of(Item(name).UsableIndex).Ammunition!.Value);
        RaidInventory inventory = new(TestGameData.Items, Loadout(name, rounds, quality, mods));
        for (int left = rounds - Math.Min(rounds, TestGameData.Items.MaxAmount(ammo)); left > 0; left -= TestGameData.Items.MaxAmount(ammo))
        {
            int amount = Math.Min(left, TestGameData.Items.MaxAmount(ammo));
            Assert.Equal(amount, inventory.PickUp(new ContainerItem(ammo, Guid.NewGuid(), amount, 1)));
        }

        RaidWeapons weapons = new(inventory, TestGameData.Data);
        weapons.Apply(new WeaponInput(Drawn, 0, 0, 0));
        return (inventory, weapons, inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!);
    }

    /// <summary>A loadout with a gun in its first weapon slot and up to one stack of the gun's own ammunition.</summary>
    /// <param name="name">The gun's technical name.</param>
    /// <param name="rounds">Rounds carried, a stack at most.</param>
    /// <param name="quality">Its quality level, from 0.</param>
    /// <param name="mods">Technical names of its installed mods, each in the slot that takes it.</param>
    internal static PlayerLoadout Loadout(string name, int rounds, int quality = 0, params string[] mods)
    {
        ItemDefinition gun = Item(name);
        long asset = gun.QualityAssetIds.Count > 0 ? gun.QualityAssetIds[quality] : gun.AssetId;
        ushort ammo = checked((ushort)TestGameData.Items.Traits.Of(gun.UsableIndex).Ammunition!.Value);
        int stack = Math.Min(rounds, TestGameData.Items.MaxAmount(ammo));
        PlayerLoadout loadout = WeaponTests.WithWeapons(weapon: asset);
        loadout = loadout with
        {
            Items = [.. loadout.Items.Select(item => item.GameAssetId == TestGameData.Items.HeavyAmmo.AssetId ? item with { GameAssetId = TestGameData.Items.AssetIds[ammo], Amount = stack } : item)],
        };
        return mods.Aggregate(loadout, (current, mod) => WithMod(current, asset, Item(mod).AssetId));
    }

    /// <summary>A shot of the gun in the first weapon slot, or null when there is none.</summary>
    internal static FiredShot? InHand(RaidInventory inventory) =>
        inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot] is { } gun && inventory.Firearm(gun) is { } stats
            ? new FiredShot(1, TestGameData.Items.Carried[gun.AssetIndex].TechnicalName, stats, stats.Damage, gun.Id)
            : null;

    /// <summary>The hit as one of a shot of the gun its shooter carries.</summary>
    internal static BulletHit FromHand(this BulletHit hit, RaidWorld raid) => hit with { Shot = raid.Player(hit.Shooter) is { } shooter ? InHand(shooter.Inventory) : null };

    /// <summary>Applies one input per frame from <paramref name="from"/> to <paramref name="to"/>, as the client sends them.</summary>
    internal static void Run(RaidWeapons weapons, uint from, uint to, ulong flags)
    {
        for (uint frame = from; frame <= to; frame++)
        {
            weapons.Apply(new WeaponInput(frame, flags, 0, 0));
        }
    }

    internal static ushort Ammo(ContainerItem gun) => checked((ushort)TestGameData.Items.Traits.Of(gun.AssetIndex).Ammunition!.Value);

    internal static FirearmStats Stats(RaidInventory inventory, ContainerItem gun) => inventory.Firearm(gun)!;

    internal static ContainerItem Loaded(RaidInventory inventory, ContainerItem gun) =>
        inventory.Containers[inventory.Loadout].Items.Single(item => item?.Id == gun.Id)!;

    /// <summary>Seconds as the client's time units.</summary>
    internal static long Units(double seconds) => (long)Math.Round(seconds * Tick / PawnBlackboard.TickSeconds);

    /// <summary>Ticks a time in units spans, rounded up.</summary>
    internal static long Ceiling(long units) => (units + Tick - 1) / Tick;

    /// <summary>What the gun's node holds after a frame at the place of a field of the plain weapon node.</summary>
    internal static ulong Read(RaidWeapons weapons, int field, uint frame) => ReadOwn(weapons, Layout(weapons, frame).Field(field), frame);

    /// <summary>A field of the gun's node after a frame, as its own kind of node numbers it.</summary>
    internal static ulong ReadOwn(RaidWeapons weapons, int field, uint frame)
    {
        PendulumVariable node = Node(weapons, WeaponProtocol.FirstWeaponSlot, frame);
        byte[] bytes = PendulumCodec.Default.Value(node.DescriptorId, node.Values);
        return PendulumCodec.Integer(PendulumRegistry.Descriptors[node.DescriptorId].Fields[field], bytes);
    }

    /// <summary>The layout of the gun's node.</summary>
    internal static FirearmNodeLayout Layout(RaidWeapons weapons, uint frame) =>
        FirearmNodes.ByScriptClass.Values.First(layout => layout.Descriptor == Node(weapons, WeaponProtocol.FirstWeaponSlot, frame).DescriptorId);

    /// <summary>The states of the gun's mod slots in its node after a frame.</summary>
    internal static IReadOnlyList<ulong> ModStates(RaidWeapons weapons, uint frame)
    {
        int field = Layout(weapons, frame).Field(WeaponProtocol.WeaponModSlotStatesField);
        return
        [
            .. Node(weapons, WeaponProtocol.FirstWeaponSlot, frame).Values.OfType<PendulumArrayValue>().Single(value => value.Field == field)
                .Elements.OrderBy(element => element.Index).Select(element => ((PendulumIntegerValue)element.Values[0]).Value),
        ];
    }

    /// <summary>The inventory state's reserve of one ammunition, after encoding the state (the array fits its field).</summary>
    internal static int Reserve(RaidWeapons weapons, uint frame, int index)
    {
        PendulumVariable node = Node(weapons, WeaponProtocol.InventorySlot, frame);
        _ = PendulumCodec.Default.Value(node.DescriptorId, node.Values);
        PendulumArrayValue reserve = node.Values.OfType<PendulumArrayValue>().Single(value => value.Field == WeaponProtocol.ReserveArrayField);
        ulong value = ((PendulumIntegerValue)reserve.Elements.Single(element => element.Index == index).Values[0]).Value;
        return unchecked((int)(uint)(value ^ 0x80000000UL));
    }

    private static PendulumVariable Node(RaidWeapons weapons, int slot, uint frame) => weapons.Variables(frame).Single(item => item.Slot == slot);

    private static ItemDefinition Item(string name) => TestGameData.Data.Items.ByTechnicalName[name];

    // The loadout with a mod in the first empty slot of its weapon that takes it.
    private static PlayerLoadout WithMod(PlayerLoadout loadout, long weaponAsset, long mod)
    {
        LoadoutDefinitions definitions = TestGameData.Items.Definitions;
        InventoryItem weapon = loadout.Items.Single(item => item.GameAssetId == weaponAsset);
        string slot = weapon.Slots.First(id => loadout.Items.Single(item => item.InstanceId == id) is { Slots.Count: 0 } node
            && ((SingleItemSlot)definitions.ByAsset[node.GameAssetId].SlotConfig!).AllowedSlotAssetIds.Contains(mod));
        InventoryItem installed = new(Guid.NewGuid().ToString("D"), mod, 1, [], 1, 1, "", "mod-test", 0);
        return loadout with { Items = [.. loadout.Items.Select(item => item.InstanceId == slot ? item with { Slots = [installed.InstanceId] } : item), installed] };
    }
}
