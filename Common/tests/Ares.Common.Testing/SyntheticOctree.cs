using Ares.Common.Maps;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Common.Testing;

/// <summary>
/// Builds made-up air navigation octrees for logic tests, encoded as the game encodes them (<see cref="OctreeNavigationTree"/>):
/// a voxel is blocked when it overlaps one of the given boxes; uniform cells become absent children (free) or solid nodes
/// (blocked), and the nodes are packed breadth first.
/// </summary>
public static class SyntheticOctree
{
    /// <summary>Builds an octree.</summary>
    /// <param name="voxelSize">Edge of one voxel, in centimetres.</param>
    /// <param name="depth">Depth of the voxels (at least 2).</param>
    /// <param name="origin">World position of the root cube's minimum corner.</param>
    /// <param name="blocked">The blocked boxes, each its minimum and maximum corner in world centimetres.</param>
    /// <param name="name">The octree's name.</param>
    public static AirNavigationOctree Build(int voxelSize, int depth, Vector3D origin, IReadOnlyList<(Vector3D Minimum, Vector3D Maximum)> blocked, string name = "Synthetic")
    {
        List<int> firstChildren = [0];
        List<byte> childMasks = [0];
        List<byte> bricks = [];
        Queue<(int Node, int Depth, int X, int Y, int Z)> pending = new();
        if (Classify(0, 0, 0, 0) == Fill.Blocked)
        {
            firstChildren[0] = OctreeNavigationTree.SolidNode;
            childMasks[0] = byte.MaxValue;
        }
        else
        {
            pending.Enqueue((0, 0, 0, 0, 0));
        }

        while (pending.TryDequeue(out (int Node, int Depth, int X, int Y, int Z) cell))
        {
            List<(int Octant, int X, int Y, int Z, Fill Fill)> children = [];
            for (int octant = 0; octant < 8; octant++)
            {
                (int x, int y, int z) = ((cell.X * 2) + (octant & 1), (cell.Y * 2) + ((octant >> 1) & 1), (cell.Z * 2) + ((octant >> 2) & 1));
                Fill fill = Classify(cell.Depth + 1, x, y, z);
                if (fill != Fill.Free)
                {
                    children.Add((octant, x, y, z, fill));
                }
            }

            byte mask = (byte)children.Sum(child => 1 << child.Octant);
            bool brickParent = cell.Depth == depth - OctreeNavigationTree.BrickParentLevelsAboveVoxels;
            firstChildren[cell.Node] = brickParent ? bricks.Count : firstChildren.Count;
            childMasks[cell.Node] = mask;
            foreach ((_, int x, int y, int z, Fill fill) in children)
            {
                if (brickParent)
                {
                    bricks.Add(Brick(x, y, z));
                    continue;
                }

                int node = firstChildren.Count;
                firstChildren.Add(fill == Fill.Blocked ? OctreeNavigationTree.SolidNode : 0);
                childMasks.Add(fill == Fill.Blocked ? byte.MaxValue : (byte)0);
                if (fill == Fill.Mixed)
                {
                    pending.Enqueue((node, cell.Depth + 1, x, y, z));
                }
            }
        }

        return new AirNavigationOctree(name, voxelSize, origin, depth, new Vector3D(voxelSize << depth, voxelSize << depth, voxelSize << depth), 0,
            [.. firstChildren], [.. childMasks], [.. bricks]);

        byte Brick(int x, int y, int z)
        {
            int bits = 0;
            for (int voxel = 0; voxel < 8; voxel++)
            {
                if (Classify(depth, (x * 2) + (voxel & 1), (y * 2) + ((voxel >> 1) & 1), (z * 2) + ((voxel >> 2) & 1)) != Fill.Free)
                {
                    bits |= 1 << voxel;
                }
            }

            return (byte)bits;
        }

        // Whether the cell at a depth with these indices is free, blocked throughout, or both.
        Fill Classify(int cellDepth, int x, int y, int z)
        {
            double size = voxelSize * (double)(1L << (depth - cellDepth));
            Vector3D low = new(origin.X + (x * size), origin.Y + (y * size), origin.Z + (z * size));
            Vector3D high = new(low.X + size, low.Y + size, low.Z + size);
            bool any = false;
            foreach ((Vector3D minimum, Vector3D maximum) in blocked)
            {
                if (minimum.X <= low.X && minimum.Y <= low.Y && minimum.Z <= low.Z && maximum.X >= high.X && maximum.Y >= high.Y && maximum.Z >= high.Z)
                {
                    return Fill.Blocked;
                }

                any |= minimum.X < high.X && maximum.X > low.X && minimum.Y < high.Y && maximum.Y > low.Y && minimum.Z < high.Z && maximum.Z > low.Z;
            }

            return !any ? Fill.Free : cellDepth == depth ? Fill.Blocked : Fill.Mixed;
        }
    }

    private enum Fill
    {
        Free,
        Blocked,
        Mixed,
    }
}
