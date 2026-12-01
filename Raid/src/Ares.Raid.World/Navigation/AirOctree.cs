using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Navigation;

/// <summary>Whether a cell of an air navigation octree can be flown through.</summary>
internal enum AirCellState
{
    /// <summary>Outside the octree's root cube.</summary>
    Outside,

    /// <summary>Free throughout.</summary>
    Free,

    /// <summary>Blocked throughout.</summary>
    Blocked,
}

/// <summary>
/// A leaf cell of an air navigation octree: a cube the tree marks free or blocked as a whole, at some depth (the root
/// cube is depth 0, a voxel depth <see cref="AirOctree.Depth"/>), with its index along each axis at that depth.
/// </summary>
/// <param name="State">Free or blocked, or outside the tree.</param>
/// <param name="Depth">Depth of the cell.</param>
/// <param name="X">Index along X at its depth.</param>
/// <param name="Y">Index along Y at its depth.</param>
/// <param name="Z">Index along Z at its depth.</param>
internal readonly record struct AirCell(AirCellState State, int Depth, int X, int Y, int Z)
{
    /// <summary>A value that names the cell among the tree's cells (no two cells share it).</summary>
    public long Key => ((long)Depth << 60) | ((long)X << 40) | ((long)Y << 20) | (uint)Z;

    /// <summary>Whether it is free.</summary>
    public bool IsFree => State == AirCellState.Free;
}

/// <summary>
/// Queries on one air navigation octree (<see cref="AirNavigationOctree"/>): what cell a point lies in, whether a
/// segment stays in free space, the free cells next to a free cell, and the free point nearest a blocked one. Free space
/// keeps at least the tree's voxel size from the map's collision. Read-only, so queries may run on any thread.
/// </summary>
public sealed class AirOctree
{
    // Steps past a cell's face when a segment walks from cell to cell, in centimetres.
    private const double WalkEpsilon = 0.5;

    // Unit directions to the 26 neighbours of a cube, straight up first, then the rest from top to bottom.
    private static readonly Double3[] s_shellDirections = [.. Directions().OrderByDescending(direction => direction.Z).ThenBy(direction => direction.X).ThenBy(direction => direction.Y)];

    private readonly Double3 _origin;
    private readonly int[] _firstChildren;
    private readonly byte[] _childMasks;
    private readonly byte[] _bricks;
    private readonly int _brickParentDepth;
    private readonly int _voxels;

    /// <summary>Wraps an octree for queries.</summary>
    /// <param name="octree">The octree.</param>
    public AirOctree(AirNavigationOctree octree)
    {
        ArgumentNullException.ThrowIfNull(octree);
        Name = octree.Name;
        VoxelSize = octree.VoxelSize;
        Depth = octree.Depth;
        _origin = Double3.From(octree.Origin);
        RootSize = octree.RootSize;
        _firstChildren = [.. octree.FirstChildren];
        _childMasks = [.. octree.ChildMasks];
        _bricks = [.. octree.Bricks];
        _brickParentDepth = Depth - OctreeNavigationTree.BrickParentLevelsAboveVoxels;
        _voxels = 1 << Depth;
    }

    /// <summary>The octree's name.</summary>
    public string Name { get; }

    /// <summary>Edge of one voxel, the radius of the agents the tree is built for, in centimetres.</summary>
    public double VoxelSize { get; }

    /// <summary>Depth of the voxels.</summary>
    public int Depth { get; }

    /// <summary>Edge of the root cube, in centimetres.</summary>
    public double RootSize { get; }

    /// <summary>Whether a point lies in free space.</summary>
    /// <param name="point">World point, in centimetres.</param>
    public bool IsFree(Vector3D point) => Locate(Double3.From(point)).IsFree;

    /// <summary>Whether a segment stays in free space from end to end.</summary>
    /// <param name="from">Start, in world centimetres.</param>
    /// <param name="to">End, in world centimetres.</param>
    public bool IsClear(Vector3D from, Vector3D to) => SegmentClear(Double3.From(from), Double3.From(to));

    /// <summary>Edge of a cell at a depth, in centimetres.</summary>
    internal double SizeAt(int depth) => VoxelSize * (1L << (Depth - depth));

    /// <summary>The cell's minimum corner, in world centimetres.</summary>
    internal Double3 Minimum(AirCell cell)
    {
        double size = SizeAt(cell.Depth);
        return _origin + new Double3(cell.X * size, cell.Y * size, cell.Z * size);
    }

    /// <summary>The leaf cell a point lies in.</summary>
    internal AirCell Locate(Double3 point)
    {
        Double3 local = point - _origin;
        double vx = Math.Floor(local.X / VoxelSize);
        double vy = Math.Floor(local.Y / VoxelSize);
        double vz = Math.Floor(local.Z / VoxelSize);
        if (vx < 0 || vy < 0 || vz < 0 || vx >= _voxels || vy >= _voxels || vz >= _voxels)
        {
            return new AirCell(AirCellState.Outside, 0, 0, 0, 0);
        }

        return Locate((int)vx, (int)vy, (int)vz);
    }

    /// <summary>The leaf cell of a voxel.</summary>
    private AirCell Locate(int x, int y, int z)
    {
        int node = 0;
        for (int depth = 0; ; depth++)
        {
            int first = _firstChildren[node];
            if (first == OctreeNavigationTree.SolidNode)
            {
                return Cell(AirCellState.Blocked, depth, x, y, z);
            }

            int shift = Depth - 1 - depth;
            int octant = ((x >> shift) & 1) | (((y >> shift) & 1) << 1) | (((z >> shift) & 1) << 2);
            byte mask = _childMasks[node];
            if (!OctreeNavigationTree.HasChild(mask, octant))
            {
                return Cell(AirCellState.Free, depth + 1, x, y, z);
            }

            int child = OctreeNavigationTree.ChildIndex(first, mask, octant);
            if (depth == _brickParentDepth)
            {
                int voxel = (x & 1) | ((y & 1) << 1) | ((z & 1) << 2);
                return Cell(OctreeNavigationTree.IsVoxelBlocked(_bricks[child], voxel) ? AirCellState.Blocked : AirCellState.Free, Depth, x, y, z);
            }

            node = child;
        }
    }

    private AirCell Cell(AirCellState state, int depth, int x, int y, int z)
    {
        int shift = Depth - depth;
        return new AirCell(state, depth, x >> shift, y >> shift, z >> shift);
    }

    /// <summary>Whether the segment from <paramref name="from"/> to <paramref name="to"/> runs through free cells only.</summary>
    internal bool SegmentClear(Double3 from, Double3 to)
    {
        Double3 way = to - from;
        double length = way.Length();
        if (length < 1e-6)
        {
            return Locate(from).IsFree;
        }

        Double3 direction = way * (1 / length);
        double along = 0;
        while (true)
        {
            Double3 at = from + (direction * Math.Min(along, length));
            AirCell cell = Locate(at);
            if (!cell.IsFree)
            {
                return false;
            }

            if (along >= length)
            {
                return true;
            }

            along = Math.Min(length, along + Exit(cell, at, direction) + WalkEpsilon);
        }
    }

    // Distance from a point inside a cell along a unit direction to where it leaves the cell.
    private double Exit(AirCell cell, Double3 at, Double3 direction)
    {
        Double3 minimum = Minimum(cell);
        double size = SizeAt(cell.Depth);
        return Math.Min(Axis(at.X, direction.X, minimum.X, size), Math.Min(Axis(at.Y, direction.Y, minimum.Y, size), Axis(at.Z, direction.Z, minimum.Z, size)));

        static double Axis(double at, double direction, double minimum, double size) => direction switch
        {
            > 1e-12 => Math.Max(0, (minimum + size - at) / direction),
            < -1e-12 => Math.Max(0, (minimum - at) / direction),
            _ => double.PositiveInfinity,
        };
    }

    /// <summary>
    /// The free point nearest <paramref name="point"/> within <paramref name="maxDistance"/>: the point itself when it is
    /// free, else the first free point on growing shells around it (one voxel apart, 26 directions each, straight up
    /// first), or null.
    /// </summary>
    internal Double3? NearestFree(Double3 point, double maxDistance)
    {
        if (Locate(point).IsFree)
        {
            return point;
        }

        for (double radius = VoxelSize; radius <= maxDistance; radius += VoxelSize)
        {
            foreach (Double3 direction in s_shellDirections)
            {
                Double3 candidate = point + (direction * radius);
                if (Locate(candidate).IsFree)
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static IEnumerable<Double3> Directions()
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    if (x != 0 || y != 0 || z != 0)
                    {
                        yield return new Double3(x, y, z).Normalized();
                    }
                }
            }
        }
    }

    /// <summary>Adds the free leaf cells that share a face with <paramref name="cell"/> to <paramref name="neighbours"/>.</summary>
    internal void FreeNeighbours(AirCell cell, List<AirCell> neighbours)
    {
        int span = 1 << (Depth - cell.Depth);
        int minX = cell.X * span;
        int minY = cell.Y * span;
        int minZ = cell.Z * span;
        for (int axis = 0; axis < 3; axis++)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                // The one-voxel-thick slab of voxels just across the face.
                int[] low = [minX, minY, minZ];
                int[] high = [minX + span, minY + span, minZ + span];
                low[axis] = side > 0 ? high[axis] : low[axis] - 1;
                high[axis] = low[axis] + 1;
                if (low[axis] < 0 || high[axis] > _voxels)
                {
                    continue;
                }

                Collect(0, 0, 0, 0, 0, new VoxelBox(low[0], low[1], low[2], high[0], high[1], high[2]), neighbours);
            }
        }
    }

    // Adds the free leaves under a node (at a depth, with its index along each axis) that overlap a box of voxels.
    private void Collect(int node, int depth, int x, int y, int z, VoxelBox box, List<AirCell> found)
    {
        int first = _firstChildren[node];
        if (first == OctreeNavigationTree.SolidNode)
        {
            return;
        }

        byte mask = _childMasks[node];
        int childSpan = 1 << (Depth - depth - 1);
        for (int octant = 0; octant < 8; octant++)
        {
            int cx = (x * 2) + (octant & 1);
            int cy = (y * 2) + ((octant >> 1) & 1);
            int cz = (z * 2) + ((octant >> 2) & 1);
            if (!box.Overlaps(cx * childSpan, cy * childSpan, cz * childSpan, childSpan))
            {
                continue;
            }

            if (!OctreeNavigationTree.HasChild(mask, octant))
            {
                found.Add(new AirCell(AirCellState.Free, depth + 1, cx, cy, cz));
                continue;
            }

            int child = OctreeNavigationTree.ChildIndex(first, mask, octant);
            if (depth != _brickParentDepth)
            {
                Collect(child, depth + 1, cx, cy, cz, box, found);
                continue;
            }

            byte brick = _bricks[child];
            for (int voxel = 0; voxel < 8; voxel++)
            {
                int vx = (cx * 2) + (voxel & 1);
                int vy = (cy * 2) + ((voxel >> 1) & 1);
                int vz = (cz * 2) + ((voxel >> 2) & 1);
                if (!OctreeNavigationTree.IsVoxelBlocked(brick, voxel) && box.Overlaps(vx, vy, vz, 1))
                {
                    found.Add(new AirCell(AirCellState.Free, Depth, vx, vy, vz));
                }
            }
        }
    }

    // A box of voxels, minimum inclusive and maximum exclusive.
    private readonly record struct VoxelBox(int MinX, int MinY, int MinZ, int MaxX, int MaxY, int MaxZ)
    {
        public bool Overlaps(int x, int y, int z, int span) =>
            x < MaxX && x + span > MinX && y < MaxY && y + span > MinY && z < MaxZ && z + span > MinZ;
    }
}
