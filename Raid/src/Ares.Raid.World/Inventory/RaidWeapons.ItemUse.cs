using Ares.Common.Game.Healing;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using static Ares.Raid.World.Inventory.SimulationUnits;

namespace Ares.Raid.World.Inventory;

/// <summary>A completed use of a healing item, waiting for its effect to be applied to the raider.</summary>
/// <param name="Item">What the item restores.</param>
/// <param name="ItemId">Inventory identity of the used item (a consumed item leaves its stack on the next frame).</param>
/// <param name="Frame">Input frame the use completed on.</param>
public sealed record CompletedUse(HealingItemDefinition Item, Guid ItemId, uint Frame);

/// <summary>The use state of an item as its item object shares it (<c>BeingUsedData</c>).</summary>
/// <param name="Item">Inventory identity of the item.</param>
/// <param name="BeingUsed">Whether the item's primary use runs.</param>
/// <param name="EndReason">Why the use ended; null while it runs.</param>
public readonly record struct ItemUseState(Guid Item, bool BeingUsed, ItemEndUseReason? EndReason);

/// <summary>
/// The use of a healing item in hand. A use starts from a buffered primary press (also one made while the item was being
/// drawn) on a frame the item runs its update, with the use allowed and the healing rules allowing it on the raider's
/// vitals; it lasts until the primary control is released. Releasing the control, putting the item away, a blocked
/// primary control or the client's cancel end it on that frame. After the item's hold time, counted in input frames, its
/// hold timer completes it: the rules are checked again, the use ends and the completion waits in
/// <see cref="TakeCompletedUses"/> for its effect. The item node shows an end the hold timer decides one frame later,
/// when one item leaves the used stack.
/// </summary>
public sealed partial class RaidWeapons
{
    private readonly Func<RaiderVitals> _healingVitals = healingVitals ?? (() => UnmodelledVitals(inventory, data.PlayerHealth.MaxHealth));
    private readonly List<CompletedUse> _completedUses = [];
    private readonly Dictionary<Guid, uint> _lastCompletion = [];
    private ItemNode? _using;
    private Guid? _cancelRequested;
    private (Guid Item, NodeUse Use)? _latestUse;

    /// <summary>One use of an item while its node lives, from its start frame to the frame its node shows its end.</summary>
    private sealed class NodeUse(HealingItemDefinition item, uint start)
    {
        internal HealingItemDefinition Item { get; } = item;
        internal uint Start { get; } = start;

        /// <summary>The frame the use ended on, which its item object shows.</summary>
        internal uint? End { get; private set; }

        /// <summary>
        /// The frame the item node shows the end from: the end frame for an end the frame's input decides, the frame after
        /// for one the hold timer decides.
        /// </summary>
        internal uint? NodeEnd { get; private set; }

        internal ItemEndUseReason Reason { get; private set; }

        /// <summary>Whether the completed use takes one item from the stack, when the node shows its end.</summary>
        internal bool Consumes { get; set; }

        /// <summary>Whether the frame the node shows the end from was applied.</summary>
        internal bool Shown { get; set; }

        /// <summary>The frame one item left the stack for the use, or null.</summary>
        internal uint? TakenAt { get; set; }

        internal bool Running(uint frame) => frame >= Start && (NodeEnd is not { } end || frame < end);

        internal void Finish(uint frame, ItemEndUseReason reason, bool timed)
        {
            End = frame;
            NodeEnd = timed ? frame + 1 : frame;
            Reason = reason;
        }
    }

    /// <summary>Healing item uses that completed and wait for their effect.</summary>
    public int CompletedItemUses { get; private set; }

    /// <summary>The latest healing item use as the used item's object shares it, or null before any.</summary>
    public ItemUseState? UseState => _latestUse is { } latest
        ? new ItemUseState(latest.Item, latest.Use.End is null, latest.Use.End is null ? null : latest.Use.Reason)
        : null;

    /// <summary>
    /// The vitals the healing rules read when no raider's vitals are given: no health of the raider's maximum, so health
    /// items can be used, and the equipped shield's charge of its maximum.
    /// </summary>
    /// <param name="inventory">The raider's inventory.</param>
    /// <param name="maxHealth">The raider's maximum health.</param>
    /// <returns>The vitals.</returns>
    public static RaiderVitals UnmodelledVitals(RaidInventory inventory, double maxHealth)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        double shieldMax = inventory.Shield is { } shield && inventory.Items.Shields.TryGetValue(shield.AssetIndex, out ShieldDefinition? type)
            ? type.MaxArmorHealth
            : 0;
        return new RaiderVitals(0, maxHealth, false, inventory.ShieldHealth, shieldMax, false, false);
    }

    /// <summary>The client cancelled the use of an item (<c>Server_CancelUse</c>): a running use of it ends with the next input frame.</summary>
    /// <param name="item">Inventory identity of the item.</param>
    public void CancelUse(Guid item) => _cancelRequested = item;

    /// <summary>The healing item uses that completed since the last call, oldest first.</summary>
    /// <returns>The completed uses.</returns>
    public IReadOnlyList<CompletedUse> TakeCompletedUses()
    {
        CompletedUse[] completed = [.. _completedUses];
        _completedUses.Clear();
        return completed;
    }

    /// <summary>Ends, completes or starts the use of the healing item in hand for one input frame.</summary>
    private void UseItem(WeaponInput input, uint frame, HandState hand)
    {
        Guid? cancelled = _cancelRequested;
        _cancelRequested = null;
        if (_using is { } node && node.Uses[^1] is { End: null } running)
        {
            if (cancelled == node.Item || hand.Current.Node != node || hand.Phase == WeaponProtocol.EquipPhaseUnequipping || Belt(node.Item) is null
                || input.FireBlocked)
            {
                End(node, running, frame, ItemEndUseReason.Cancelled, timed: false);
            }
            else if (frame >= running.Start + Frames(running.Item.HoldDuration))
            {
                Complete(node, running, frame);
            }
            else if (_fireDown && !input.FireDown)
            {
                // A release ends the use; a use started from a press released before the item could take it runs on.
                End(node, running, frame, ItemUseProtocol.InputReleasedEndUseReason, timed: false);
            }
        }

        if (_using is not null || !_buffer.Buffered || hand.Current.Node is not { } held || _items.Traits.Of(held.Asset).Healing is not { } item
            || !ItemUpdates(frame, hand) || input is not { AllowPrimary: true, FireBlocked: false }
            || Belt(held.Item) is not { Amount: > 0 } || HealingRules.CanUse(item, _healingVitals(), SecondsSinceLastUse(held.Item, frame)) != HealingRefusal.None)
        {
            return;
        }

        TakeBufferedFire();

        int stale = held.Uses.FindLastIndex(use => use.End is { } end && end + 64 < frame);
        if (stale > 0)
        {
            held.Uses.RemoveRange(0, stale);
        }

        NodeUse started = new(item, frame);
        held.Uses.Add(started);
        _using = held;
        _latestUse = (held.Item, started);
        Version++;
        if (Frames(item.HoldDuration) == 0)
        {
            Complete(held, started, frame);
        }
    }

    /// <summary>
    /// The hold timer of a use whose hold time passed: with the rules still allowing it and the stack holding an item to
    /// consume, the use finishes (its item leaves the stack once the node shows the end); otherwise it is cancelled.
    /// </summary>
    private void Complete(ItemNode node, NodeUse use, uint frame)
    {
        HealingItemDefinition item = use.Item;
        bool consumes = item is { ConsumedOnUse: true, InfiniteUses: false };
        if (HealingRules.CanUse(item, _healingVitals(), SecondsSinceLastUse(node.Item, frame)) != HealingRefusal.None
            || (consumes && Belt(node.Item) is not { Amount: > 0 }))
        {
            End(node, use, frame, ItemEndUseReason.Cancelled, timed: true);
            return;
        }

        use.Consumes = consumes;
        _lastCompletion[node.Item] = frame;
        _completedUses.Add(new CompletedUse(item, node.Item, frame));
        CompletedItemUses++;
        End(node, use, frame, ItemEndUseReason.Finished, timed: true);
    }

    private void End(ItemNode node, NodeUse use, uint frame, ItemEndUseReason reason, bool timed)
    {
        use.Finish(frame, reason, timed);
        _using = _using == node ? null : _using;
        Version++;
    }

    /// <summary>The client these weapons belong to is gone: the item of a finished use leaves its stack although the next frame never came.</summary>
    public void Close() => TakeFinishedUses(uint.MaxValue);

    /// <summary>
    /// Ends whose node frame came: a finished use that consumes its item takes it from the stack now, and the node's
    /// change gets a frame.
    /// </summary>
    private void TakeFinishedUses(uint frame)
    {
        foreach (ItemNode node in _nodes)
        {
            foreach (NodeUse use in node.Uses.Where(use => use.NodeEnd <= frame && !use.Shown))
            {
                use.Shown = true;
                if (use.Consumes && inventory.TakeFrom(node.Item, 1))
                {
                    use.TakenAt = frame;
                }

                Version++;
            }
        }
    }

    private double SecondsSinceLastUse(Guid item, uint frame) =>
        _lastCompletion.TryGetValue(item, out uint completed) ? (frame - completed) * PawnBlackboard.TickSeconds : double.PositiveInfinity;

    /// <summary>
    /// The held item's movement members, with a healing item's own walk and sprint rules, or a gun's sprint rule, while it
    /// is in hand.
    /// </summary>
    private HeldItemMovementParameters ItemMovement(HeldItemMovementParameters parameters, HandState hand) =>
        HealingItemInHand(hand) is { } item
            ? parameters with { WalkOnPrimaryUse = item.WalkOnPrimaryUse, BlockSprintDuringPrimaryUse = item.BlockSprintDuringPrimaryUse }
            : hand.Current.Node is null && Active(Equipped(), hand.Current.Item) is { } gun ? parameters with { BlockSprintDuringPrimaryUse = Stats(gun).BlocksSprint }
            : parameters;

    /// <summary>The healing item in hand, or null when the item in hand is not one.</summary>
    private HealingItemDefinition? HealingItemInHand(HandState hand) => hand.Current.Node is { } node ? _items.Traits.Of(node.Asset).Healing : null;

    /// <summary>A quick-use item node's durability: the item's own, or full for an item that does not wear.</summary>
    private ulong NodeDurability(ItemNode node) =>
        _items.Carried.TryGetValue(checked((ushort)node.Asset), out ItemDefinition? definition) && !definition.HasDurability
            ? WeaponProtocol.DurabilityMaximum
            : (ulong)((Belt(node.Item)?.Durability ?? 1) * WeaponProtocol.DurabilityMaximum);

    /// <summary>
    /// A plain item node's stack and use fields at a frame: the stack's amount (one more
    /// until the frame its completed use took one), the latest use's start, whether it runs, and the reason of the latest
    /// use the node shows ended. The latest use's end time keeps its default.
    /// </summary>
    private List<PendulumIntegerValue> UseValues(ItemNode node, uint frame)
    {
        QuickItemNodeLayout layout = node.Layout;
        List<PendulumIntegerValue> values = [];
        if (layout.ItemCountField is { } countField)
        {
            int taken = node.Uses.Count(use => use.TakenAt > frame);
            values.Add(new PendulumIntegerValue(countField, Signed((Belt(node.Item)?.Amount ?? 0) + taken)));
        }

        if (node.Uses.LastOrDefault(use => use.Start <= frame) is { } latest)
        {
            Add(layout.UseStartTimeField, Time(latest.Start));
            Add(layout.LastUseStateField, (ulong)LastItemUseState.PrimaryUse);
            Add(layout.UseBitsField, latest.Running(frame) ? 1UL << QuickItemNodes.ItemBeingUsedBit : 0);
        }

        if (node.Uses.LastOrDefault(use => use.NodeEnd <= frame) is { } last)
        {
            Add(layout.LastEndUseReasonField, (ulong)last.Reason);
        }

        return values;

        void Add(int? field, ulong value)
        {
            if (field is { } index)
            {
                values.Add(new PendulumIntegerValue(index, value));
            }
        }

        static ulong Time(uint at) => PawnSlideState.TimeBias + (ulong)SnapHookUse.Time(at);
    }
}
