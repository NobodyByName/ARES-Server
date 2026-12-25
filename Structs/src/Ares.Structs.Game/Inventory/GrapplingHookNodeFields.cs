using Ares.Structs.Game.Movement;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The fields of the Grappling Hook's item node in the character state (<c>UPendulumGrapplingHookItemNode</c>). Other
/// clients draw the hook and its rope from them. The members the node shares with the plain item node are in
/// <see cref="QuickItemNodes.GrapplingHookNode"/>. The five time fields and the three objects are named by their order
/// in the class; the rest also fit by type, range and default.
/// </summary>
public static class GrapplingHookNodeFields
{
    /// <summary>Descriptor of the node.</summary>
    public const int Descriptor = 59;

    /// <summary>Pages the node takes in the character state: its members are smaller than a plain weapon node's, which takes one.</summary>
    public const int Pages = 1;

    /// <summary>First of three fields: where a retracting hook travels back from (<c>RetractStartLocation</c>).</summary>
    public const int RetractStartXField = 0;

    /// <summary>First of three fields: where the rope holds on to the level (<c>AttachmentLocation</c>).</summary>
    public const int AttachmentXField = 3;

    /// <summary>First of three fields: the normal of the surface it holds on to (<c>AttachmentNormal</c>).</summary>
    public const int AttachmentNormalXField = 6;

    /// <summary>Field holding the rope the ground reel holds (<c>HeldRopeLength</c>); its default stands for no reel.</summary>
    public const int HeldRopeLengthField = 9;

    /// <summary>Field holding the speed of the ground reel (<c>HeldWinchSpeed</c>).</summary>
    public const int HeldWinchSpeedField = 10;

    /// <summary>First of three fields: where the hook is (<c>HookPosition</c>).</summary>
    public const int HookPositionXField = 11;

    /// <summary>First of three fields: how the hook flies (<c>HookVelocity</c>).</summary>
    public const int HookVelocityXField = 14;

    /// <summary>Field naming the node data (<see cref="QuickItemProtocol.ItemNodeDataId"/>).</summary>
    public const int NodeDataField = 18;

    /// <summary>Field holding the amount of the item's stack.</summary>
    public const int ItemCountField = 20;

    /// <summary>Field holding when the latest use started (<c>UseStartTimestamp</c>).</summary>
    public const int UseStartTimeField = 22;

    /// <summary>Field holding when the hook was thrown (<c>HookCreatedTimeStamp</c>); its default stands for no hook out.</summary>
    public const int HookCreatedTimeField = 23;

    /// <summary>Field holding when the hook started to retract (<c>RetractStartTimeStamp</c>); its default stands for a hook that does not.</summary>
    public const int RetractStartTimeField = 24;

    /// <summary>Field holding the node's bits.</summary>
    public const int BitsField = 25;

    /// <summary>Field holding the usable-item index.</summary>
    public const int AssetField = 26;

    /// <summary>Field holding the durability over 0..<see cref="WeaponProtocol.DurabilityMaximum"/>.</summary>
    public const int DurabilityField = 27;

    /// <summary>Field naming the latest use (<see cref="LastItemUseState"/>).</summary>
    public const int LastUseStateField = 28;

    /// <summary>Field naming why the latest use ended (<see cref="ItemEndUseReason"/>).</summary>
    public const int LastEndUseReasonField = 29;

    /// <summary>Field holding the surface the hook holds on to (<c>AttachSurfaceType</c>).</summary>
    public const int SurfaceField = 31;

    /// <summary>Field linking the held item object.</summary>
    public const int ItemInstanceField = 32;

    /// <summary>Bit set while the primary use runs: the raider aims, or reels in a hook that holds.</summary>
    public const int ItemBeingUsedBit = QuickItemNodes.ItemBeingUsedBit;

    /// <summary>Bit set while the secondary use runs: it called the hook back.</summary>
    public const int SecondaryBeingUsedBit = 1;

    /// <summary>Bit set while a hook is out (<c>bHookThrown</c>).</summary>
    public const int HookThrownBit = 5;

    /// <summary>Bit set while the hook holds on to something (<c>bHookAttached</c>).</summary>
    public const int HookAttachedBit = 6;

    /// <summary>Bit set once the hook found something to hold on to (<c>bHasTarget</c>).</summary>
    public const int HasTargetBit = 7;

    /// <summary>Largest value of the node's positions, speeds and lengths: they span this far to both sides of zero.</summary>
    public const double NumberRange = 1_000_000;

    /// <summary>What a number field holds for a value: cut down to its grid, as the node's own defaults are.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The field value.</returns>
    public static ulong Number(double value)
    {
        const double Middle = 8388608;
        return (ulong)Math.Clamp(Math.Floor(Middle + (value * (Middle / NumberRange))), 0, (2 * Middle) - 1);
    }

    /// <summary>What a time field holds for a simulation time.</summary>
    /// <param name="time">The time, in <see cref="PawnBlackboard.TimePerSecond"/> units.</param>
    /// <returns>The field value.</returns>
    public static ulong Time(int time) => (ulong)((long)PawnSlideState.TimeBias + time);
}
