namespace Ares.Structs.Game.Movement;

/// <summary>The variable of a wall run's node (<c>UPendulumWallClimbASNode</c>), in one page of the blackboard.</summary>
public static class PawnWallRunState
{
    /// <summary>Descriptor of the node's variable.</summary>
    public const int DescriptorId = 100;

    /// <summary>Field holding the X of the direction out of the wall (Y and Z follow), over <see cref="PawnSlideState.InitialDirectionRange"/>.</summary>
    public const int NormalXField = 0;

    /// <summary>Field holding the speed up the wall the run started with, from zero to <see cref="WallRunParameters.FastestClimb"/>.</summary>
    public const int EntryClimbField = 3;

    /// <summary>Field naming the run's node data (biased like the times).</summary>
    public const int NodeDataField = 4;

    /// <summary>Value of <see cref="NodeDataField"/> in every run.</summary>
    public const ulong NodeDataValue = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.WallClimb;

    /// <summary>Field holding the run's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 5;

    /// <summary>
    /// Field holding the time of the jump off the wall, biased like the start, or one of <see cref="JumpHeld"/> and
    /// <see cref="JumpReleased"/> before it.
    /// </summary>
    public const int JumpTimeField = 6;

    /// <summary>Jump time while the button that started the run is still down.</summary>
    public const int JumpHeld = -2;

    /// <summary>Jump time once the button was up, from when a press jumps off the wall.</summary>
    public const int JumpReleased = -1;

    /// <summary>Field counting the ticks in a row that found no wall.</summary>
    public const int LostTicksField = 8;
}
