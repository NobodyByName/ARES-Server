using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>The values of the node variables of a wall run and of a jump off a vault or a wall in a pawn frame.</summary>
internal static class WallNodeValues
{
    private static readonly IReadOnlyList<PendulumField> s_runFields = PendulumRegistry.Descriptors[PawnWallRunState.DescriptorId].Fields;

    private static readonly IReadOnlyList<PendulumField> s_jumpFields = PendulumRegistry.Descriptors[PawnVaultJumpState.DescriptorId].Fields;

    private static readonly IReadOnlyList<PendulumField> s_clipFields = PendulumRegistry.Descriptors[PawnVaultJumpState.ClipDescriptorId].Fields;

    /// <summary>The variable of a slot of a wall run or a jump: the transition into it, its node or its clip node.</summary>
    /// <param name="layout">The node layout.</param>
    /// <param name="node">The node slot.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="nodeSlots">How the client numbers the node slots.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable, or null when the slot is none of theirs.</returns>
    public static PendulumSlot? Slot(NodeLayout layout, int node, int slot, int position, NodeSlots nodeSlots, CharacterGraph graph)
    {
        if (layout.WallRun is { } run)
        {
            if (node == run.Entry)
            {
                return Entry(CharacterGraphTransitionKind.WallRunEntry, run.Start, (run.Ground, run.EntryTo));
            }

            if (node == run.Node)
            {
                return Variable(PawnWallRunState.DescriptorId, Run(run));
            }
        }

        if (layout.VaultJump is not { } jump)
        {
            return null;
        }

        return node == jump.Entry
            ? Entry(jump.OffWallRun ? CharacterGraphTransitionKind.WallRunToVaultJump : CharacterGraphTransitionKind.VaultToVaultJump, jump.Start, jump.EntrySlots)
            : node == jump.Node ? Variable(PawnVaultJumpState.DescriptorId, Jump(jump, nodeSlots.Slot(jump.Clip)))
            : node == jump.Clip ? Variable(PawnVaultJumpState.ClipDescriptorId, Clip(jump.Shown))
            : null;

        PendulumSlot Variable(int descriptor, List<PendulumValue> values) =>
            new(slot, position, 1, descriptor, PendulumCodec.Default.Value(descriptor, values));

        PendulumSlot Entry(CharacterGraphTransitionKind kind, uint start, (int From, int To) slots) => Variable(PawnTransitionState.DescriptorId,
        [
            new PendulumIntegerValue(PawnTransitionState.UnknownField0, graph.Transition(kind)),
            new PendulumIntegerValue(PawnTransitionState.StartTimeField, Time(start)),
            new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)nodeSlots.Slot(slots.From)),
            new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)nodeSlots.Slot(slots.To)),
        ]);
    }

    private static List<PendulumValue> Run(WallRunSlots run)
    {
        PendulumScalarField climb = (PendulumScalarField)s_runFields[PawnWallRunState.EntryClimbField];
        double share = Math.Clamp(run.Shown.EntryClimb / WallRunParameters.FastestClimb, 0, 1);
        return
        [
            .. Vector(s_runFields, PawnWallRunState.NormalXField, run.Shown.Normal),
            new PendulumIntegerValue(PawnWallRunState.EntryClimbField, (ulong)Math.Round(share * (climb.Maximum - 1))),
            new PendulumIntegerValue(PawnWallRunState.NodeDataField, PawnWallRunState.NodeDataValue),
            new PendulumIntegerValue(PawnWallRunState.StartTimeField, Time(run.Start)),
            new PendulumIntegerValue(PawnWallRunState.JumpTimeField, (ulong)((long)PawnSlideState.TimeBias + run.Shown.JumpTime)),
            new PendulumIntegerValue(PawnWallRunState.LostTicksField, (ulong)run.Shown.LostTicks),
        ];
    }

    private static List<PendulumValue> Jump(VaultJumpSlots jump, int clipSlot) =>
    [
        .. Vector(s_jumpFields, PawnVaultJumpState.DirectionXField, jump.Shown.Direction),
        new PendulumIntegerValue(PawnVaultJumpState.NodeDataField, PawnVaultJumpState.NodeDataValue),
        new PendulumIntegerValue(PawnVaultJumpState.StartTimeField, Time(jump.Start)),
        new PendulumIntegerValue(PawnVaultJumpState.ClipSlotField, (ulong)clipSlot),
    ];

    private static List<PendulumValue> Clip(VaultJumpNode jump) =>
    [
        new PendulumQuaternionValue(PawnVaultJumpState.ClipOrientationField,
            PendulumRotations.FromYaw(jump.Heading, (PendulumQuaternionField)s_clipFields[PawnVaultJumpState.ClipOrientationField])),
        .. Vector(s_clipFields, PawnVaultJumpState.ClipVelocityXField, jump.Velocity),
        new PendulumIntegerValue(PawnVaultJumpState.ClipIdField, jump.ClipId),
        new PendulumIntegerValue(PawnVaultJumpState.ClipTimeOffsetField,
            ((PendulumScalarField)s_clipFields[PawnVaultJumpState.ClipTimeOffsetField]).Default + jump.TimeOffset),
        new PendulumIntegerValue(PawnVaultJumpState.ClipFlagsField, jump.Launched ? PawnVaultJumpState.LaunchedFlag : 0),
        .. VaultNodeValues.Location(PawnVaultJumpState.ClipLocationXField, jump.Location),
    ];

    private static ulong Time(uint tick) => PawnSlideState.TimeBias + ((ulong)tick * PawnBlackboard.TimePerTick);

    // A vector in three fields, on the scale the game gives every vector without one of its own.
    private static IEnumerable<PendulumValue> Vector(IReadOnlyList<PendulumField> fields, int xField, Vector3D vector) =>
        new[] { vector.X, vector.Y, vector.Z }.Select((value, axis) => PawnBlackboardFrames.Centered(fields, xField + axis, value));
}
