using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The character state of a raider who starts without a gun, as their own client and the others get it: every frame has the
/// node of each item its inventory names, and no gun's node that it does not name.
/// </summary>
public sealed class GunlessFramesTests
{
    private const int First = WeaponProtocol.FirstWeaponSlot;
    private const int None = WeaponProtocol.NoItemHandle;
    private const int Unarmed = WeaponProtocol.UnarmedHandle;

    private static readonly int[] s_handles =
    [
        WeaponProtocol.InventoryPrimaryField, WeaponProtocol.InventorySecondaryField, WeaponProtocol.InventoryCurrentField, WeaponProtocol.InventoryTargetField,
        WeaponProtocol.InventoryUnequipFromField, WeaponProtocol.InventoryOffhandField, WeaponProtocol.InventoryLastWantedField,
    ];

    [Fact]
    public void Every_frame_has_the_nodes_it_names_while_a_raider_without_a_gun_takes_guns_drops_them_and_is_knocked_down()
    {
        Raider raider = new();
        Assert.Equal((None, None, Unarmed, None), raider.Hands);

        // An item in hand has the first weapon slot, with empty hands to return to.
        raider.Equip(raider.ItemObject(0));
        Assert.Equal((None, None, First, Unarmed), raider.Hands);
        raider.Equip(raider.ItemObject(1));
        Assert.Equal((None, None, First + 1, Unarmed), raider.Hands);

        // A gun for the second weapon slot only, taken with the item still in hand. The item put away last keeps its node
        // until the next switch: the inventory still names it.
        raider.TakeGun(InventoryBlackboard.Firearm2Slot);
        Assert.Equal((None, First + 2, First + 1, Unarmed), raider.Hands);
        raider.Equip(raider.GunObject(First + 2));
        Assert.Equal((None, First + 2, First + 2, None), raider.Hands);

        // Dropped while an item is in hand, then another gun for the first weapon slot.
        raider.Equip(raider.ItemObject(0));
        Assert.Equal((None, First + 2, First, First + 2), raider.Hands);
        raider.Drop(InventoryBlackboard.Firearm2Slot);
        Assert.Equal((None, None, First, Unarmed), raider.Hands);
        raider.TakeGun(InventoryBlackboard.Firearm1Slot);
        Assert.Equal((First + 1, None, First, Unarmed), raider.Hands);

        raider.Drop(InventoryBlackboard.Firearm1Slot);
        raider.KnockDown();
        Assert.Equal((None, None), (raider.Hands.Main, raider.Hands.Secondary));
        Assert.Contains(raider.Others.Values, slot => slot.DescriptorId == PawnDownedNodeState.DescriptorId);
    }

    private sealed class Raider
    {
        private readonly ScriptedPlayer _session;
        private Dictionary<int, PendulumSlot> _own;
        private uint _frame = 30;
        private double _at = 100;
        private byte _changes;

        public Raider()
        {
            PlayerLoadout loadout = InventoryTests.StandardLoadout();
            for (int slot = 0; slot < 2; slot++)
            {
                string name = TestGameData.Data.Items.HealingItems[slot].TechnicalName;
                loadout = HealingItemUseTests.AddBeltItem(loadout, slot, TestGameData.Data.Items.ByTechnicalName[name].AssetId, 3);
            }

            _session = new ScriptedPlayer(loadout: loadout);
            _session.Possess();
            _own = _session.SpawnState;
            Run();
        }

        /// <summary>The state another client has after the latest frame.</summary>
        public IReadOnlyDictionary<int, PendulumSlot> Others { get; private set; } = new Dictionary<int, PendulumSlot>();

        public (int Main, int Secondary, int Current, int Offhand) Hands =>
            (Handle(_own, WeaponProtocol.InventoryPrimaryField), Handle(_own, WeaponProtocol.InventorySecondaryField), Handle(_own, WeaponProtocol.InventoryCurrentField),
                Handle(_own, WeaponProtocol.InventoryOffhandField));

        private RaidInventory Inventory => _session.Member.Inventory;

        public ulong ItemObject(int slot) => _session.Player.HeldItems[Inventory.Containers[Inventory.Belt].Items[slot]!.Id];

        public ulong GunObject(int node) => PendulumCodec.Integer(
            PendulumRegistry.Descriptors[WeaponProtocol.WeaponDescriptor].Fields[WeaponProtocol.WeaponItemInstanceField], _own[node].Value);

        public void Equip(ulong item)
        {
            _session.Equip(_frame + 1, item, ++_changes);
            Run();
        }

        public void TakeGun(ushort slot)
        {
            ushort index = TestGameData.Items.FerroIIndex;
            ContainerItem gun = new(index, Guid.NewGuid(), 1, 1);
            Assert.Equal(1, Inventory.PickUp(gun));
            int taken = Inventory.Containers[Inventory.Loadout].Items.ToList().FindIndex(item => item?.AssetIndex == index);
            Assert.True(taken >= 0);
            if (taken != slot)
            {
                Assert.True(Inventory.Apply(ShieldTests.Swap(Inventory.Loadout, taken, Inventory.Loadout, slot)));
            }

            Run();
        }

        public void Drop(ushort slot)
        {
            Assert.True(Inventory.Apply(InventoryTests.Drop(Inventory.Loadout, slot)));
            Run();
        }

        public void KnockDown()
        {
            _session.Suffer("downed");
            Run();
        }

        private void Run()
        {
            for (int step = 0; step < 60; step++)
            {
                _session.Sent.Clear();
                _session.Input(_frame, _frame + 3, position: _session.Member.Spawn.Location);
                _frame += 3;
                _session.Service(_at += 0.1);
                if (_session.Sent.Any(bunch => bunch.Channel == ChannelLayout.Pawn && (bunch.Payload[0] & 3) == 2))
                {
                    _own = _session.PawnFrame(_own);
                    AssertNamed(_own);
                }

                if (_session.Member.Motion is not { } motion)
                {
                    continue;
                }

                // As somebody who joins now gets it, and as the change for those who have the frame before.
                IReadOnlyDictionary<int, PendulumSlot> state = new ObservedStates(null).At(TestGameData.Data, motion, interactionKnown: true, attacker: 0);
                AssertNamed(state);
                Others = PawnBlackboardFrames.WithEndedSlots(state, Others) ?? state;
                AssertNamed(Others);
            }
        }

        private static void AssertNamed(IReadOnlyDictionary<int, PendulumSlot> state)
        {
            int[] named = [.. s_handles.Select(field => Handle(state, field)).Where(handle => handle != None)];
            Assert.All(named, handle => Assert.NotNull(state[handle].DescriptorId));
            int[] guns = [.. state.Values.Where(slot => slot.DescriptorId == WeaponProtocol.WeaponDescriptor).Select(slot => slot.Slot).Order()];
            Assert.Equal(s_handles[..2].Select(field => Handle(state, field)).Where(handle => handle != None).Order(), guns);
            int[] pages = [.. state.Values.SelectMany(slot => Enumerable.Range(slot.Position, slot.Size))];
            Assert.Equal(pages.Distinct().Count(), pages.Length);
        }

        private static int Handle(IReadOnlyDictionary<int, PendulumSlot> state, int field) => (int)PendulumCodec.Integer(
            PendulumRegistry.Descriptors[WeaponProtocol.InventoryDescriptor].Fields[field], state[WeaponProtocol.InventorySlot].Value);
    }
}
