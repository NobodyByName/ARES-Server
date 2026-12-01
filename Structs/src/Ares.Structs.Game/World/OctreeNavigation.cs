using System.Numerics;

namespace Ares.Structs.Game.World;

/// <summary>
/// Members of a placed <c>AEmbarkOctreeNavigation</c> actor, the free space that flying AI paths through. The class is
/// native, so its own members come first in the unversioned property chain and <c>AActor</c>'s follow
/// (<see cref="RootComponent"/>). The actor's root component places the octree: its location is the octree cube's
/// minimum corner.
/// </summary>
public static class OctreeNavigationMembers
{
    /// <summary>Script path of the class.</summary>
    public const string ClassPath = "/Script/EmbarkAINavigation.EmbarkOctreeNavigation";

    /// <summary>Number of the class's own members, before <c>AActor</c>'s.</summary>
    public const int OwnMemberCount = 15;

    /// <summary>Not yet understood: int32.</summary>
    public const int Unknown0 = 0;

    /// <summary>Edge of one voxel in centimetres (int32), the radius of the agents the octree is built for.</summary>
    public const int VoxelSize = 4;

    /// <summary>Size of the navigable bounds from the actor's location in centimetres: three int32 (X, Y, Z).</summary>
    public const int BoundsSize = 5;

    /// <summary>Edge of the octree's root cube in centimetres (int32): the voxel size times two to the depth.</summary>
    public const int RootSize = 11;

    /// <summary>Depth of the voxels below the root cube (int32).</summary>
    public const int Depth = 12;

    /// <summary>The tree's nodes: an array of <see cref="OctreeNodeMembers"/> structs, the root first.</summary>
    public const int Nodes = 13;

    /// <summary>The voxel bricks: a byte array, one byte per brick of 2 × 2 × 2 voxels.</summary>
    public const int Bricks = 14;

    /// <summary><c>RootComponent</c>: object reference (4 bytes).</summary>
    public const int RootComponent = OwnMemberCount + ActorMembers.RootComponent;

    /// <summary>The voxel size when the actor does not store one, in centimetres.</summary>
    public const int DefaultVoxelSize = 100;
}

/// <summary>Members of one node of an <c>AEmbarkOctreeNavigation</c> tree; each node has its own unversioned header.</summary>
public static class OctreeNodeMembers
{
    /// <summary>Number of members.</summary>
    public const int MemberCount = 2;

    /// <summary>Index of the node's first child node or brick (int32), or <see cref="OctreeNavigationTree.SolidNode"/>.</summary>
    public const int FirstChild = 0;

    /// <summary>Which of the eight octants have a child (one byte, bit n for octant n).</summary>
    public const int ChildMask = 1;
}

/// <summary>
/// How an <c>AEmbarkOctreeNavigation</c> tree encodes free and blocked space. The root cube's minimum corner is the
/// actor's location and its edge is the voxel size times two to the depth D. An octant is numbered
/// <c>x | y &lt;&lt; 1 | z &lt;&lt; 2</c>, each bit 1 for the upper half along its axis. A node's present children are
/// packed from its first child, in octant order. A node whose first child is <see cref="SolidNode"/> is blocked
/// throughout; an octant without a child is free throughout. Nodes at depth D − 2 index bricks instead of nodes: a brick
/// is one byte for its 2 × 2 × 2 voxels, bit n for the voxel in octant n, set when the voxel is blocked.
/// </summary>
public static class OctreeNavigationTree
{
    /// <summary>First-child value of a node that is blocked throughout.</summary>
    public const int SolidNode = -1;

    /// <summary>How many levels above the voxels the nodes that index bricks are.</summary>
    public const int BrickParentLevelsAboveVoxels = 2;

    /// <summary>The deepest tree a reader accepts.</summary>
    public const int MaxDepth = 20;

    /// <summary>The number of an octant: 1 in a bit for the upper half along that axis.</summary>
    /// <param name="upperX">Upper half along X.</param>
    /// <param name="upperY">Upper half along Y.</param>
    /// <param name="upperZ">Upper half along Z.</param>
    public static int Octant(bool upperX, bool upperY, bool upperZ) => (upperX ? 1 : 0) | (upperY ? 2 : 0) | (upperZ ? 4 : 0);

    /// <summary>Whether a node with child mask <paramref name="childMask"/> has a child in <paramref name="octant"/>.</summary>
    public static bool HasChild(byte childMask, int octant) => ((childMask >> octant) & 1) != 0;

    /// <summary>
    /// Index of a present child: its node's first child plus the number of present children in lower octants.
    /// </summary>
    public static int ChildIndex(int firstChild, byte childMask, int octant) =>
        firstChild + BitOperations.PopCount((uint)(childMask & ((1 << octant) - 1)));

    /// <summary>Whether the voxel in <paramref name="octant"/> of a brick is blocked.</summary>
    public static bool IsVoxelBlocked(byte brick, int octant) => ((brick >> octant) & 1) != 0;
}
