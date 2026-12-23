namespace Ares.Structs.Game.Movement;

/// <summary>
/// The variables of a jump off a vault: its node (<c>UPendulumVaultJumpOffASNode</c>) and its clip node
/// (<c>UPendulumVaultJumpOffClipNode</c>), each in one page of the blackboard. Their vectors span
/// <see cref="PawnSlideState.InitialDirectionRange"/>.
/// </summary>
public static class PawnVaultJumpState
{
    /// <summary>Descriptor of the node's variable.</summary>
    public const int DescriptorId = 98;

    /// <summary>Descriptor of the clip node's variable.</summary>
    public const int ClipDescriptorId = 99;

    /// <summary>Field of the node holding the X of the jump's direction (Y and Z follow).</summary>
    public const int DirectionXField = 0;

    /// <summary>Field naming the jump's node data (biased like the times).</summary>
    public const int NodeDataField = 3;

    /// <summary>Value of <see cref="NodeDataField"/> in every jump.</summary>
    public const ulong NodeDataValue = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.VaultJumpOff;

    /// <summary>Field holding the jump's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 4;

    /// <summary>Field holding the slot of the jump's clip node variable.</summary>
    public const int ClipSlotField = 5;

    /// <summary>Field of the clip node holding the heading of the clip's placement.</summary>
    public const int ClipOrientationField = 0;

    /// <summary>Field of the clip node holding the X of the velocity the character flies off with (Y and Z follow).</summary>
    public const int ClipVelocityXField = 1;

    /// <summary>
    /// Field of the clip node holding the clip's id: the first of the graph's <see cref="CharacterGraphClips.VaultJumpOff"/>
    /// run plus its <see cref="VaultJumpOffClip"/>.
    /// </summary>
    public const int ClipIdField = 4;

    /// <summary>Field of the clip node holding the animation time the clip starts at, in time units above the field's default.</summary>
    public const int ClipTimeOffsetField = 5;

    /// <summary>Field of the clip node holding its flags.</summary>
    public const int ClipFlagsField = 6;

    /// <summary>Flag set once the character flies.</summary>
    public const ulong LaunchedFlag = 1UL << 0;

    /// <summary>Field of the clip node holding the X of the clip's placement; Y and Z follow.</summary>
    public const int ClipLocationXField = 11;
}
