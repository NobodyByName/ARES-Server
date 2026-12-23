using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>The values of the vault's node variables in a pawn frame.</summary>
internal static class VaultNodeValues
{
    private const int PositionBits = 24;

    private static readonly IReadOnlyList<PendulumField> s_nodeFields = PendulumRegistry.Descriptors[PawnVaultState.DescriptorId].Fields;

    private static readonly IReadOnlyList<PendulumField> s_clipFields = PendulumRegistry.Descriptors[PawnVaultState.ClipDescriptorId].Fields;

    /// <summary>The variable of a vault's node slot: the transition into the vault, the vault node or its clip node.</summary>
    /// <param name="layout">The node layout.</param>
    /// <param name="node">The node slot.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="nodeSlots">How the client numbers the node slots.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable, or null when the slot is not one of the vault's.</returns>
    public static PendulumSlot? Slot(NodeLayout layout, int node, int slot, int position, NodeSlots nodeSlots, CharacterGraph graph)
    {
        if (node == layout.VaultEntrySlot)
        {
            List<PendulumValue> entry =
            [
                new PendulumIntegerValue(PawnTransitionState.UnknownField0, graph.Transition(layout.VaultOffWallRun
                    ? CharacterGraphTransitionKind.WallRunToVault
                    : CharacterGraphTransitionKind.VaultEntry)),
                new PendulumIntegerValue(PawnTransitionState.StartTimeField, PawnSlideState.TimeBias + ((ulong)layout.VaultStart * PawnBlackboard.TimePerTick)),
                new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)nodeSlots.Slot(layout.VaultEntrySlots.From)),
                new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)nodeSlots.Slot(layout.VaultEntrySlots.To)),
            ];
            return new PendulumSlot(slot, position, 1, PawnTransitionState.DescriptorId, PendulumCodec.Default.Value(PawnTransitionState.DescriptorId, entry));
        }

        if (layout.Vault is not { } vault || (node != layout.VaultSlot && node != layout.VaultClipSlot))
        {
            return null;
        }

        return node == layout.VaultSlot
            ? new PendulumSlot(slot, position, 1, PawnVaultState.DescriptorId,
                PendulumCodec.Default.Value(PawnVaultState.DescriptorId, Node(vault, layout.VaultStart, nodeSlots.Slot(layout.VaultClipSlot))))
            : new PendulumSlot(slot, position, 1, PawnVaultState.ClipDescriptorId, PendulumCodec.Default.Value(PawnVaultState.ClipDescriptorId, Clip(vault)));
    }

    /// <summary>The vault node's variable: its placement, start, flags, surface and its clip node's slot.</summary>
    /// <param name="vault">The vault.</param>
    /// <param name="start">The vault's first tick.</param>
    /// <param name="clipSlot">Slot of the clip node's variable, as the client numbers it.</param>
    /// <returns>The values.</returns>
    private static List<PendulumValue> Node(VaultNode vault, uint start, int clipSlot) =>
    [
        new PendulumQuaternionValue(PawnVaultState.OrientationField,
            PendulumRotations.FromYaw(vault.Heading, (PendulumQuaternionField)s_nodeFields[PawnVaultState.OrientationField])),
        .. Location(PawnVaultState.LocationXField, vault.Location),
        new PendulumIntegerValue(PawnVaultState.UnknownField7, PawnVaultState.UnknownField7Value),
        new PendulumIntegerValue(PawnVaultState.StartTimeField, PawnSlideState.TimeBias + ((ulong)start * PawnBlackboard.TimePerTick)),
        new PendulumIntegerValue(PawnVaultState.FlagsField, (vault.Over ? PawnVaultState.OverFlag : 0) | (vault.StepUp ? PawnVaultState.StepUpFlag : 0)),
        new PendulumIntegerValue(PawnVaultState.ClipSlotField, (ulong)clipSlot),
        new PendulumIntegerValue(PawnVaultState.SurfaceTypeField, (ulong)vault.Surface),
    ];

    /// <summary>The vault's clip node variable: its heading, clip, start time and placement.</summary>
    /// <param name="vault">The vault.</param>
    /// <returns>The values.</returns>
    private static List<PendulumValue> Clip(VaultNode vault) =>
    [
        new PendulumQuaternionValue(PawnVaultState.ClipOrientationField,
            PendulumRotations.FromYaw(vault.Heading, (PendulumQuaternionField)s_clipFields[PawnVaultState.ClipOrientationField])),
        new PendulumIntegerValue(PawnVaultState.ClipIdField, vault.ClipId),
        new PendulumIntegerValue(PawnVaultState.ClipTimeOffsetField, ((PendulumScalarField)s_clipFields[PawnVaultState.ClipTimeOffsetField]).Default + vault.TimeOffset),
        .. Location(PawnVaultState.ClipLocationXField, vault.Location),
        new PendulumIntegerValue(PawnVaultState.ClipUnknownField13, PawnVaultState.ClipUnknownField13Value),
    ];

    /// <summary>A world position three fields hold, from the given X field on.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="value">The variable's value.</param>
    /// <param name="xField">The X field.</param>
    /// <returns>The position.</returns>
    public static Vector3D Location(IReadOnlyList<PendulumField> fields, byte[] value, int xField) =>
        new(World(PendulumCodec.Integer(fields[xField], value)), World(PendulumCodec.Integer(fields[xField + 1], value)),
            World(PendulumCodec.Integer(fields[xField + 2], value)));

    /// <summary>A world position in three fields, from the given X field on.</summary>
    /// <param name="xField">The X field.</param>
    /// <param name="location">The position.</param>
    /// <returns>The values.</returns>
    public static IEnumerable<PendulumValue> Location(int xField, Vector3D location) =>
    [
        new PendulumIntegerValue(xField, Quantize(location.X)),
        new PendulumIntegerValue(xField + 1, Quantize(location.Y)),
        new PendulumIntegerValue(xField + 2, Quantize(location.Z)),
    ];

    // A world coordinate on the blackboard's position scale, kept inside it as in PawnBlackboardFrames.
    private static ulong Quantize(double world)
    {
        double quantized = Math.Round((world + PawnBlackboard.PositionRange) * ((1 << PositionBits) - 1) / (2 * PawnBlackboard.PositionRange), MidpointRounding.ToEven);
        return (ulong)Math.Clamp(quantized, 0, (1 << PositionBits) - 1);
    }

    private static double World(ulong quantized) => (quantized * 2 * PawnBlackboard.PositionRange / ((1 << PositionBits) - 1.0)) - PawnBlackboard.PositionRange;
}
