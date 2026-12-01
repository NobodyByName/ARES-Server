using System.Collections.Immutable;
using System.Numerics;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Common.Maps;

/// <summary>
/// One air navigation octree of a map: which space flying AI of a size can be in, as the game ships it (encoding in
/// <see cref="OctreeNavigationTree"/>). Blocked space is the map's collision for AI, grown by the voxel size, which is
/// the radius of the agents the tree is built for. Lengths are centimetres, Z is up.
/// </summary>
public sealed class AirNavigationOctree
{
    /// <summary>Creates an octree and checks its structure.</summary>
    /// <param name="name">The placed actor's label.</param>
    /// <param name="voxelSize">Edge of one voxel, the agent radius.</param>
    /// <param name="origin">World position of the root cube's minimum corner.</param>
    /// <param name="depth">Depth of the voxels below the root cube.</param>
    /// <param name="boundsSize">Size of the navigable bounds from <paramref name="origin"/>.</param>
    /// <param name="unknown0">Not yet understood.</param>
    /// <param name="firstChildren">Each node's first child, the root first.</param>
    /// <param name="childMasks">Each node's child mask.</param>
    /// <param name="bricks">The voxel bricks.</param>
    /// <exception cref="ArgumentException">
    /// A value is out of range, or the nodes and bricks do not form one tree that reaches each of them exactly once.
    /// </exception>
    public AirNavigationOctree(string name, int voxelSize, Vector3D origin, int depth, Vector3D boundsSize, int unknown0,
        ImmutableArray<int> firstChildren, ImmutableArray<byte> childMasks, ImmutableArray<byte> bricks)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(voxelSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(depth, OctreeNavigationTree.BrickParentLevelsAboveVoxels);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(depth, OctreeNavigationTree.MaxDepth);
        if (!double.IsFinite(origin.X) || !double.IsFinite(origin.Y) || !double.IsFinite(origin.Z))
        {
            throw new ArgumentException("The origin is not finite.", nameof(origin));
        }

        if (firstChildren.IsDefaultOrEmpty || childMasks.IsDefault || childMasks.Length != firstChildren.Length || bricks.IsDefault)
        {
            throw new ArgumentException("An octree needs a root node and one child mask per node.", nameof(firstChildren));
        }

        Name = name;
        VoxelSize = voxelSize;
        Origin = origin;
        Depth = depth;
        BoundsSize = boundsSize;
        Unknown0 = unknown0;
        FirstChildren = firstChildren;
        ChildMasks = childMasks;
        Bricks = bricks;
        CheckTree();
    }

    /// <summary>The placed actor's label.</summary>
    public string Name { get; }

    /// <summary>Edge of one voxel, the radius of the agents the tree is built for.</summary>
    public int VoxelSize { get; }

    /// <summary>World position of the root cube's minimum corner.</summary>
    public Vector3D Origin { get; }

    /// <summary>Depth of the voxels below the root cube.</summary>
    public int Depth { get; }

    /// <summary>Edge of the root cube: the voxel size times two to the depth.</summary>
    public double RootSize => VoxelSize * Math.Pow(2, Depth);

    /// <summary>Size of the navigable bounds from <see cref="Origin"/>.</summary>
    public Vector3D BoundsSize { get; }

    /// <summary>Not yet understood.</summary>
    public int Unknown0 { get; }

    /// <summary>
    /// Each node's first child (a node index, or a brick index for nodes at depth <see cref="Depth"/> − 2), or
    /// <see cref="OctreeNavigationTree.SolidNode"/>; the root is node 0.
    /// </summary>
    public ImmutableArray<int> FirstChildren { get; }

    /// <summary>Each node's child mask.</summary>
    public ImmutableArray<byte> ChildMasks { get; }

    /// <summary>The voxel bricks.</summary>
    public ImmutableArray<byte> Bricks { get; }

    // Walks the tree from the root: every child range lies inside its array, and every node and brick is reached once.
    private void CheckTree()
    {
        int nodeCount = FirstChildren.Length;
        bool[] nodeSeen = new bool[nodeCount];
        bool[] brickSeen = new bool[Bricks.Length];
        int brickParentDepth = Depth - OctreeNavigationTree.BrickParentLevelsAboveVoxels;
        Stack<(int Node, int Depth)> pending = new();
        pending.Push((0, 0));
        nodeSeen[0] = true;
        int nodesReached = 1;
        int bricksReached = 0;
        while (pending.TryPop(out (int Node, int Depth) entry))
        {
            int first = FirstChildren[entry.Node];
            if (first == OctreeNavigationTree.SolidNode)
            {
                continue;
            }

            int count = BitOperations.PopCount(ChildMasks[entry.Node]);
            bool bricks = entry.Depth == brickParentDepth;
            bool[] seen = bricks ? brickSeen : nodeSeen;
            if (first < 0 || (long)first + count > seen.Length)
            {
                throw new ArgumentException($"Node {entry.Node} of {Name} names children {first}..{first + count - 1} outside its {(bricks ? "bricks" : "nodes")}.");
            }

            for (int child = first; child < first + count; child++)
            {
                if (seen[child])
                {
                    throw new ArgumentException($"{(bricks ? "Brick" : "Node")} {child} of {Name} is reached twice.");
                }

                seen[child] = true;
                if (bricks)
                {
                    bricksReached++;
                }
                else
                {
                    nodesReached++;
                    pending.Push((child, entry.Depth + 1));
                }
            }
        }

        if (nodesReached != nodeCount || bricksReached != Bricks.Length)
        {
            throw new ArgumentException($"The tree of {Name} reaches {nodesReached} of {nodeCount} nodes and {bricksReached} of {Bricks.Length} bricks.");
        }
    }
}

/// <summary>The air navigation octrees of one map, ordered by voxel size. A map the game gives none has none.</summary>
public sealed class MapAirNavigation
{
    /// <summary>Creates the octrees of a map.</summary>
    /// <param name="gameBuildId">The game build they were read from.</param>
    /// <param name="mapName">The map's world name.</param>
    /// <param name="octrees">The octrees; they are ordered by voxel size, then name.</param>
    public MapAirNavigation(int gameBuildId, string mapName, IEnumerable<AirNavigationOctree> octrees)
    {
        ArgumentException.ThrowIfNullOrEmpty(mapName);
        ArgumentNullException.ThrowIfNull(octrees);
        GameBuildId = gameBuildId;
        MapName = mapName;
        Octrees = [.. octrees.OrderBy(octree => octree.VoxelSize).ThenBy(octree => octree.Name, StringComparer.Ordinal)];
    }

    /// <summary>The game build they were read from.</summary>
    public int GameBuildId { get; }

    /// <summary>The map's world name.</summary>
    public string MapName { get; }

    /// <summary>The octrees, ordered by voxel size, then name.</summary>
    public ImmutableArray<AirNavigationOctree> Octrees { get; }

    /// <summary>
    /// The octree for agents of a radius: the one with the smallest voxel size that is at least the radius, else the
    /// one with the largest voxel size; null without octrees.
    /// </summary>
    /// <param name="agentRadius">The agent's radius, in centimetres.</param>
    public AirNavigationOctree? For(double agentRadius) =>
        Octrees.FirstOrDefault(octree => octree.VoxelSize >= agentRadius) ?? (Octrees.IsEmpty ? null : Octrees[^1]);
}
