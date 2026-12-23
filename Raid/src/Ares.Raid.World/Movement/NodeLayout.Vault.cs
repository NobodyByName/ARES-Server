using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>What a tick does with the vault's node.</summary>
public enum VaultNodeStep : byte
{
    /// <summary>No vault runs on this tick; a vault node still running ends with a transition back to ground movement.</summary>
    None,

    /// <summary>The vault's first tick: the transition into it, its node and its clip node start.</summary>
    Start,

    /// <summary>The vault runs.</summary>
    Vaulting,

    /// <summary>The first tick of a jump off the vault: the transition from the vault into it, its node and its clip node start.</summary>
    JumpOff,

    /// <summary>The last tick of the vault, or of the jump off it: the transition back to ground movement and a new ground node start.</summary>
    Exit,
}

/// <summary>The slots of a jump off a vault.</summary>
/// <param name="Entry">Slot of the transition from the vault into it, or -1 once it is over.</param>
/// <param name="Node">Slot of its node.</param>
/// <param name="Clip">Slot of its clip node.</param>
/// <param name="EntryTicks">Ticks the transition into it has lasted after its first one.</param>
public readonly record struct VaultJumpSlots(int Entry, int Node, int Clip, int EntryTicks = 0)
{
    /// <summary>Slot of the active node: the transition while it runs, else the jump's node.</summary>
    public int ActiveSlot => Entry >= 0 ? Entry : Node;
}

/// <summary>The vault a vault node shows.</summary>
/// <param name="ClipId">Id of the clip node the vault plays (<see cref="PawnVaultState.ClipId"/>).</param>
/// <param name="TimeOffset">Animation time the clip starts at, in time units.</param>
/// <param name="Location">World position the clip's root path is placed at: the obstacle edge.</param>
/// <param name="Heading">Heading of the root path's forward axis, in radians.</param>
/// <param name="Over">Whether the vault goes over the obstacle (else onto it).</param>
/// <param name="StepUp">Whether the clip is a step up.</param>
/// <param name="Surface">Physical surface at the placement.</param>
public readonly record struct VaultNode(ulong ClipId, ulong TimeOffset, Vector3D Location, double Heading, bool Over, bool StepUp, PhysicalSurfaceType Surface)
{
    /// <summary>What the node of a vault that starts shows: its clip, start time and placement.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="world">The level's collision, which gives the surface at the placement; null for none.</param>
    /// <param name="vault">The vault from <see cref="VaultMovement.Begin"/>.</param>
    /// <param name="set">The definition set its clip comes from.</param>
    /// <returns>The vault node.</returns>
    public static VaultNode Of(GameDataSet data, CollisionWorld? world, VaultState vault, VaultDefinitionSet set)
    {
        ArgumentNullException.ThrowIfNull(data);
        PhysicalSurfaceType surface = world is not null ? BodyMotion.Start(world, vault.Anchor).Ground.Surface : default;
        return new VaultNode(data.Movement.VaultClipId(set, vault.Clip), (ulong)Math.Round(vault.StartTime * PawnBlackboard.TimePerSecond), vault.Anchor,
            vault.Heading, vault.Kind == VaultKind.Over, vault.Clip.StepUp, surface);
    }
}

/// <summary>
/// The vault's node slots. A vault's first tick adds the transition into it from the ground node, its node and its clip
/// node in the three lowest free slots; a transition still blending into the ground node blends into the new one instead.
/// When that transition is over it ends together with the ground node it left. The vault's last tick adds the transition
/// out of it and a new ground node in the lowest free slots (a transition into the vault still running then blends into
/// that one and keeps the ground node it left); when that transition is over, it ends together with the vault's variables.
/// A jump off the vault adds the transition from the vault into it, its node and its clip node the same way; the transition
/// ends together with the vault's variables, and the jump's last tick is like a vault's.
/// </summary>
public readonly partial record struct NodeLayout
{
    // Ticks the transition from a vault into a jump off it lasts, its first tick included.
    private static readonly int s_jumpEntryTicks = (int)Math.Round(VaultJumpParameters.BlendSeconds / PawnBlackboard.TickSeconds);

    /// <summary>Whether a vault or a jump off it runs: its node is laid out and the transition out of it has not started.</summary>
    public bool VaultRunning => (VaultSlot >= 0 || VaultJump is not null) && !LeavingVault;

    // Whether the running transition blends out of the vault or the jump off it.
    private bool LeavingVault => TransitionSlot >= 0 && Transition is NodeTransition.VaultExit or NodeTransition.VaultJumpExit;

    // Whether a slot holds one of the variables of a jump off a vault.
    private bool HoldsVaultJump(int slot) => VaultJump is { } jump && (slot == jump.Entry || slot == jump.Node || slot == jump.Clip);

    // Whether a slot holds the ground node the transition into the vault blends from, after a new ground node took over.
    private bool HoldsVaultEntrySource(int slot) => VaultEntrySlot >= 0 && slot == VaultEntrySlots.From;

    // The vault's step on a tick, after the other nodes' steps: slots taken this tick are taken before the transition into
    // the vault ends, so a slot that transition frees stays empty for a tick.
    private NodeLayout StepVault(uint frame, VaultNodeStep step, VaultNode? vaulted)
    {
        NodeLayout next = step switch
        {
            VaultNodeStep.Start when vaulted is { } node => StartVault(frame, node),
            VaultNodeStep.JumpOff when VaultRunning || WallRun is not null => StartVaultJump(),
            VaultNodeStep.Exit or VaultNodeStep.None when VaultRunning => ExitVault(frame).StepVaultJump(),
            _ => StepVaultJump(),
        };
        if (step == VaultNodeStep.Start || next.VaultEntrySlot < 0)
        {
            return next;
        }

        return next.VaultEntryTicks + 1 < PawnTransitionState.Ticks
            ? next with { VaultEntryTicks = next.VaultEntryTicks + 1 }
            : next with { VaultEntrySlot = -1, VaultEntryTicks = 0, GroundSlot = next.GroundSlot == next.VaultEntrySlots.From ? -1 : next.GroundSlot };
    }

    // The vault's first tick. A vault that starts while the last one's exit still blends ends that one's variables first.
    private NodeLayout StartVault(uint frame, VaultNode node)
    {
        NodeLayout next = LeavingVault ? EndVault() with { TransitionSlot = -1, TransitionTicks = 0 } : this;
        next = next with { VaultEntrySlot = -1, VaultEntryTicks = 0 };
        int entry = next.Free();
        int vaulting = next.Free(entry);
        int clip = next.Free(entry, vaulting);
        int from = next.GroundSlot >= 0 ? next.GroundSlot : next.WallRun?.ActiveSlot ?? next.ActiveSlot;
        bool retarget = next.TransitionSlot >= 0 && next.TransitionSlots.To == from;
        return next with
        {
            LaidOut = next.LaidOut | (1UL << entry) | (1UL << vaulting) | (1UL << clip),
            VaultEntrySlot = entry,
            VaultEntrySlots = (from, vaulting),
            VaultSlot = vaulting,
            VaultClipSlot = clip,
            VaultStart = frame,
            Vault = node,
            TransitionSlots = retarget ? (next.TransitionSlots.From, entry) : next.TransitionSlots,
        };
    }

    // The first tick of a jump off the vault or a wall run: a transition into the vault still running blends into the new
    // one. Out of a wall run, the exit of the vault before it may still blend; it ends that one's variables first.
    private NodeLayout StartVaultJump()
    {
        NodeLayout next = LeavingVault ? EndVault() with { TransitionSlot = -1, TransitionTicks = 0 } : this;
        int entry = next.Free();
        int node = next.Free(entry);
        int clip = next.Free(entry, node);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << entry) | (1UL << node) | (1UL << clip),
            VaultJump = new VaultJumpSlots(entry, node, clip),
            VaultEntrySlots = next.VaultEntrySlot >= 0 ? (next.VaultEntrySlots.From, entry) : next.VaultEntrySlots,
        };
    }

    // The transition into a jump off the vault goes on; when it is over, it ends together with the vault it left.
    private NodeLayout StepVaultJump() => VaultJump switch
    {
        { Entry: >= 0 } jump when jump.EntryTicks + 1 < s_jumpEntryTicks => this with { VaultJump = jump with { EntryTicks = jump.EntryTicks + 1 } },
        { Entry: >= 0 } jump => EndVault() with { VaultJump = jump with { Entry = -1 } },
        _ => this,
    };

    // The last tick of the vault or of the jump off it: the transition out of it and a new ground node.
    private NodeLayout ExitVault(uint frame)
    {
        NodeLayout next = ExitTo(frame, VaultJump?.Node ?? VaultSlot, VaultJump is null ? NodeTransition.VaultExit : NodeTransition.VaultJumpExit);
        return next.VaultEntrySlot >= 0 ? next with { VaultEntrySlots = (next.VaultEntrySlots.From, next.TransitionSlot) } : next;
    }

    // The transition from a node to a new ground node, which the last tick of a vault, a jump off it or a wall run starts.
    private NodeLayout ExitTo(uint frame, int from, NodeTransition transition)
    {
        NodeLayout next = TransitionSlot < 0 ? this : Transition switch
        {
            // A transition into the ground node still blending ends with the node it left.
            NodeTransition.SlideExit => this with { TransitionSlot = -1, TransitionTicks = 0, SlideSlot = -1, Slide = null },
            NodeTransition.DodgeRollExit => EndRoll() with { TransitionSlot = -1, TransitionTicks = 0 },
            NodeTransition.VaultExit or NodeTransition.VaultJumpExit => EndVault() with { TransitionSlot = -1, TransitionTicks = 0 },
            _ => this with { TransitionSlot = -1, TransitionTicks = 0 },
        };
        int exit = next.Free();
        int ground = next.Free(exit);
        return next with
        {
            LaidOut = next.LaidOut | (1UL << exit) | (1UL << ground),
            TransitionSlot = exit,
            TransitionTicks = 0,
            Transition = transition,
            TransitionStart = frame,
            TransitionSlots = (from, ground),
            GroundSlot = ground,
            GroundAdded = true,
        };
    }

    // The layout without the variables of the vault and of a jump off it (their slots stay laid out, empty).
    private NodeLayout EndVault() => this with { VaultSlot = -1, VaultClipSlot = -1, Vault = null, VaultJump = null };

    // The vault's variables and the transition into it as a frame holds them.
    private static NodeLayout ReadVault(NodeLayout layout, IReadOnlyDictionary<int, PendulumSlot> frame, uint tick, Func<int, int> logical, CharacterGraph graph)
    {
        if (frame.Values.FirstOrDefault(slot => slot.DescriptorId == PawnVaultState.DescriptorId) is not { } vault)
        {
            return layout;
        }

        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[PawnVaultState.DescriptorId].Fields;
        uint start = (uint)((PendulumCodec.Integer(fields[PawnVaultState.StartTimeField], vault.Value) - PawnSlideState.TimeBias) / PawnBlackboard.TimePerTick);
        layout = layout with { VaultSlot = logical(vault.Slot), VaultStart = start };
        if (frame.Values.FirstOrDefault(slot => slot.DescriptorId == PawnVaultState.ClipDescriptorId) is { } clip)
        {
            IReadOnlyList<PendulumField> clipFields = PendulumRegistry.Descriptors[PawnVaultState.ClipDescriptorId].Fields;
            PendulumQuaternionField orientation = (PendulumQuaternionField)fields[PawnVaultState.OrientationField];
            ulong flags = PendulumCodec.Integer(fields[PawnVaultState.FlagsField], vault.Value);
            layout = layout with
            {
                VaultClipSlot = logical(clip.Slot),
                Vault = new VaultNode(PendulumCodec.Integer(clipFields[PawnVaultState.ClipIdField], clip.Value),
                    PendulumCodec.Integer(clipFields[PawnVaultState.ClipTimeOffsetField], clip.Value) - ((PendulumScalarField)clipFields[PawnVaultState.ClipTimeOffsetField]).Default,
                    VaultNodeValues.Location(fields, vault.Value, PawnVaultState.LocationXField),
                    PendulumRotations.Yaw(PendulumCodec.Quaternion(orientation, vault.Value), orientation), (flags & PawnVaultState.OverFlag) != 0,
                    (flags & PawnVaultState.StepUpFlag) != 0, (PhysicalSurfaceType)PendulumCodec.Integer(fields[PawnVaultState.SurfaceTypeField], vault.Value)),
            };
        }

        IReadOnlyList<PendulumField> transitionFields = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        foreach (PendulumSlot transition in frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId))
        {
            ulong kind = PendulumCodec.Integer(transitionFields[PawnTransitionState.UnknownField0], transition.Value);
            if (kind != graph.Transition(CharacterGraphTransitionKind.VaultEntry) && kind != graph.Transition(CharacterGraphTransitionKind.FallCatchEntry))
            {
                continue;
            }

            uint entered = (uint)((PendulumCodec.Integer(transitionFields[PawnTransitionState.StartTimeField], transition.Value) - PawnSlideState.TimeBias)
                / PawnBlackboard.TimePerTick);
            layout = layout with
            {
                VaultEntrySlot = logical(transition.Slot),
                VaultEntrySlots = (logical((int)PendulumCodec.Integer(transitionFields[PawnTransitionState.FromSlotField], transition.Value)),
                    logical((int)PendulumCodec.Integer(transitionFields[PawnTransitionState.ToSlotField], transition.Value))),
                VaultEntryTicks = (int)(tick - entered),
            };
        }

        return layout;
    }
}
