using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>What the variables of a ram show, and the node slots of its reaction. Its node and its own clip node have a dodge roll's.</summary>
/// <param name="Heading">Horizontal unit direction of the ram.</param>
/// <param name="Weak">Whether it is a weak one.</param>
/// <param name="Exhausting">Whether it took the last of the character's stamina.</param>
public readonly record struct RamSlots(Vector3D Heading, bool Weak, bool Exhausting)
{
    /// <summary>What the ram plays since it ran into something, or null before.</summary>
    public RamReaction? Reaction { get; init; }

    /// <summary>The tick on which it ran into something.</summary>
    public uint ReactionStart { get; init; }

    /// <summary>Slot of the transition from the ram's own clip node into the reaction's, or -1 once it is over.</summary>
    public int Entry { get; init; } = -1;

    /// <summary>Slot of the reaction's clip node variable, or -1.</summary>
    public int Clip { get; init; } = -1;
}

/// <summary>
/// The ram's node slots. A ram takes the place of a dodge roll: its node and clip node come and go like a roll's
/// (<see cref="RollSlot"/>, <see cref="RollClipSlot"/>), out of ground movement only. What it runs into adds a transition inside
/// the node and the reaction's clip node; once the transition is over, it ends together with the ram's own clip node.
/// </summary>
public readonly partial record struct NodeLayout
{
    // Whether a slot holds one of the reaction's variables.
    private bool HoldsRam(int slot) => Ram is { } ram && (slot == ram.Entry || slot == ram.Clip);

    // The ram's part of a tick, after the roll's: what the node shows, and the slots of a reaction.
    private NodeLayout StepRam(uint frame, RollNodeStep step, RamState? rammed)
    {
        if (rammed is not { } ram || step == RollNodeStep.None || RollSlot < 0)
        {
            return this;
        }

        RamSlots slots = Ram ?? new RamSlots(ram.Heading, ram.Weak, ram.Exhausting);
        NodeLayout next = this with { Roll = null, Ram = slots };
        if (ram.Reaction is { } reaction && slots.Reaction is null)
        {
            int entry = next.Free();
            int clip = next.Free(entry);
            return next with
            {
                LaidOut = next.LaidOut | (1UL << entry) | (1UL << clip),
                Ram = slots with { Reaction = reaction, ReactionStart = frame, Entry = entry, Clip = clip },
            };
        }

        return slots.Entry >= 0 && frame - slots.ReactionStart >= ram.BlendTicks
            ? next with { RollClipSlot = -1, Ram = slots with { Entry = -1 } }
            : next;
    }

    // The ram's variables as a frame holds them.
    private static NodeLayout ReadRam(NodeLayout layout, IReadOnlyDictionary<int, PendulumSlot> frame, Func<int, int> logical, CharacterGraph graph)
    {
        if (frame.Values.FirstOrDefault(slot => slot.DescriptorId == PawnRamState.DescriptorId) is not { } node)
        {
            return layout;
        }

        ulong flags = Integer(node, PawnRamState.FlagsField);
        uint start = Time(node, PawnRamState.StartTimeField);
        int child = (int)Integer(node, PawnRamState.ClipSlotField);
        layout = layout with { RollSlot = logical(node.Slot), RollStart = start };
        RamSlots ram = new(default, (flags & PawnRamState.WeakFlag) != 0, (flags & PawnRamState.ExhaustingFlag) != 0);
        if (frame.TryGetValue(child, out PendulumSlot? transition) && transition.DescriptorId == PawnTransitionState.DescriptorId)
        {
            ram = ram with { Entry = logical(child) };
            layout = layout with { RollClipSlot = logical((int)Integer(transition, PawnTransitionState.FromSlotField)) };
            child = (int)Integer(transition, PawnTransitionState.ToSlotField);
        }

        if (!frame.TryGetValue(child, out PendulumSlot? clip) || clip.DescriptorId != PawnDeathClipState.DescriptorId)
        {
            return layout with { Ram = ram };
        }

        PendulumQuaternionField orientation = (PendulumQuaternionField)Fields(clip)[PawnDeathClipState.OrientationField];
        double heading = PendulumRotations.Yaw(PendulumCodec.Quaternion(orientation, clip.Value), orientation);
        ram = ram with { Heading = new Vector3D(Math.Cos(heading), Math.Sin(heading), 0) };
        ulong id = Integer(clip, PawnDeathClipState.ClipIdField);
        foreach (RamReaction reaction in Enum.GetValues<RamReaction>().Where(reaction => graph.RamReactionClip(reaction) == id))
        {
            ulong offset = ((PendulumScalarField)Fields(clip)[PawnDeathClipState.ClipTimeOffsetField]).Default - Integer(clip, PawnDeathClipState.ClipTimeOffsetField);
            ram = ram with { Reaction = reaction, ReactionStart = start + (uint)(offset / PawnBlackboard.TimePerTick), Clip = logical(child) };
        }

        return layout with { Ram = ram, RollClipSlot = ram.Reaction is null ? logical(child) : layout.RollClipSlot };

        static IReadOnlyList<PendulumField> Fields(PendulumSlot variable) => PendulumRegistry.Descriptors[variable.DescriptorId!.Value].Fields;
        static ulong Integer(PendulumSlot variable, int field) => PendulumCodec.Integer(Fields(variable)[field], variable.Value);
        static uint Time(PendulumSlot variable, int field) => (uint)((Integer(variable, field) - PawnSlideState.TimeBias) / PawnBlackboard.TimePerTick);
    }
}
