using System.Buffers.Binary;
using System.Numerics;
using Ares.Common.Maps;
using Ares.GameDataExtract.Archives;
using Ares.Structs.Core.Geometry;

namespace Ares.GameDataExtract.World;

/// <summary>
/// The mesh in the native data of a cooked Recast navigation mesh actor: the format version, the size of what follows, the
/// tile grid with the agent's size, then the tiles. A tile holds its polygons with the edges that touch each other joined;
/// edges on its border only name the side they are on, and <see cref="ToMesh"/> joins them to the edges they meet in the
/// tiles beside it and in the other layers of its own place. Its links are the ways between places the ground does not
/// join, repeated in each layer of the tile they start in.
/// </summary>
/// <remarks>
/// Recast's axes are the game's negative X, Z and negative Y. Not kept: the search tree, the clusters and the build cache.
/// </remarks>
internal sealed class RecastMeshData
{
    private const uint FormatVersion = 27;

    // A map can still hold a mesh as an earlier build of it left it, beside the one built since.
    private const uint OutdatedFormatVersion = 26;
    private const int MaxTiles = 1 << 20;
    private const int MaxPolygonCorners = 6;
    private const int VectorSize = 3 * sizeof(double);
    private const int ResolutionCount = 3;

    // Sizes of the parts of a tile that are passed over.
    private const int DetailMeshSize = 6;
    private const int DetailTriangleSize = 4;
    private const int SearchNodeSize = 16;
    private const int ClusterSize = VectorSize;
    private const int PolygonClusterSize = sizeof(ushort);

    // An edge names nothing (0), one more than the polygon it shares with, or with this bit the side of the tile it is on.
    private const ushort SideBit = 0x8000;

    // The sides of a tile: towards greater X, greater Z, lesser X and lesser Z.
    private const int SideMask = 0xFF;
    private const int SideGreaterX = 0;
    private const int SideGreaterZ = 2;
    private const int SideLesserX = 4;
    private const int SideLesserZ = 6;

    // A polygon's kind is above its area.
    private const int KindShift = 6;
    private const int AreaMask = (1 << KindShift) - 1;
    private const int GroundKind = 0;
    private const int LinkKind = 1;

    // How links between two points that can be taken both ways are marked; no others are known.
    private const byte TwoWayPointLink = 0xC0;

    // How far apart the lines of two edges that meet may be, and what an overlap leaves out at each end, in centimetres.
    private const double BorderTolerance = 0.01;

    private readonly List<Tile> _tiles;

    private RecastMeshData(double agentRadius, double agentHeight, double stepHeight, List<Tile> tiles)
    {
        AgentRadius = agentRadius;
        AgentHeight = agentHeight;
        StepHeight = stepHeight;
        _tiles = tiles;
    }

    /// <summary>The radius the mesh keeps from walls and ledges, in centimetres.</summary>
    public double AgentRadius { get; }

    /// <summary>The height the mesh keeps free above it, in centimetres.</summary>
    public double AgentHeight { get; }

    /// <summary>The highest step it joins, in centimetres.</summary>
    public double StepHeight { get; }

    /// <summary>How many tiles it has.</summary>
    public int TileCount => _tiles.Count;

    /// <summary>How many links its tiles hold, counting each time one is repeated.</summary>
    public int StoredLinkCount => _tiles.Sum(tile => tile.Links.Count);

    /// <summary>Whether the native data is a mesh left from an earlier build of its map, which the game has another one instead of.</summary>
    /// <param name="data">The data from the format version to the export's end.</param>
    public static bool IsOutdated(ReadOnlySpan<byte> data) => data.Length >= sizeof(uint) && BinaryPrimitives.ReadUInt32LittleEndian(data) == OutdatedFormatVersion;

    /// <summary>Reads the native data, which must be consumed exactly.</summary>
    /// <param name="data">The data from the format version to the export's end.</param>
    /// <exception cref="InvalidDataException">The data is not a mesh in the known format.</exception>
    public static RecastMeshData Read(ReadOnlySpan<byte> data)
    {
        ByteReader reader = new(data);
        uint version = reader.ReadUInt32();
        if (version != FormatVersion)
        {
            throw new InvalidDataException($"navigation mesh format version {version} is not supported (expected {FormatVersion})");
        }

        // The size counts itself.
        uint size = reader.ReadUInt32();
        if (size != (uint)reader.Remaining + sizeof(uint))
        {
            throw new InvalidDataException($"the navigation mesh has {reader.Remaining + sizeof(uint)} bytes, its size says {size}");
        }

        int count = reader.ReadCount(MaxTiles);
        reader.Skip(VectorSize + (2 * sizeof(double)) + (2 * sizeof(int)));
        double height = Double(ref reader);
        double radius = Double(ref reader);
        double stepHeight = Double(ref reader);
        reader.Skip(ResolutionCount * sizeof(double));
        List<Tile> tiles = [];
        for (int index = 0; index < count; index++)
        {
            int at = reader.Position;
            try
            {
                reader.Skip(sizeof(ulong));

                // A tile of no size was dropped when the mesh was built.
                if (reader.ReadInt32() != 0)
                {
                    tiles.Add(ReadTile(ref reader));
                }
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"tile {index} at offset {at}: {error.Message}", error);
            }
        }

        return reader.Remaining == 0
            ? new RecastMeshData(radius, height, stepHeight, tiles)
            : throw new InvalidDataException($"{reader.Remaining} bytes after the last tile");
    }

    /// <summary>The mesh with its tiles joined, in world centimetres.</summary>
    /// <param name="agent">The name of the agent size the mesh is for.</param>
    public GroundNavigationMesh ToMesh(string agent)
    {
        List<Vector3> vertices = [];
        List<GroundPolygon> polygons = [];
        List<int> cornerVertices = [];
        List<int> cornerNeighbours = [];
        List<Vector3> heightPoints = [];
        List<GroundTriangle> triangles = [];
        List<GroundLink> links = [];
        HashSet<GroundLink> known = [];
        Dictionary<(int X, int Y), List<List<BorderEdge>>> places = [];
        foreach (Tile tile in _tiles)
        {
            int firstVertex = vertices.Count;
            int firstPolygon = polygons.Count;
            List<BorderEdge> border = [];
            vertices.AddRange(tile.Vertices.Select(ToWorld));
            foreach (TilePolygon polygon in tile.Polygons)
            {
                int firstCorner = cornerVertices.Count;
                polygons.Add(new GroundPolygon(firstCorner, (byte)polygon.Vertices.Length, heightPoints.Count, (byte)polygon.HeightPoints.Length, triangles.Count,
                    (byte)polygon.Triangles.Length, polygon.Area, polygon.Flags));
                heightPoints.AddRange(polygon.HeightPoints);
                triangles.AddRange(polygon.Triangles);
                for (int corner = 0; corner < polygon.Vertices.Length; corner++)
                {
                    ushort edge = polygon.Edges[corner];
                    bool onBorder = (edge & SideBit) != 0;
                    cornerVertices.Add(firstVertex + polygon.Vertices[corner]);
                    cornerNeighbours.Add(edge == 0 || onBorder ? GroundNavigationMesh.NoNeighbour : firstPolygon + edge - 1);
                    if (onBorder)
                    {
                        border.Add(new BorderEdge(firstCorner + corner, edge & SideMask, tile.Vertices[polygon.Vertices[corner]],
                            tile.Vertices[polygon.Vertices[(corner + 1) % polygon.Vertices.Length]]));
                    }
                }
            }

            links.AddRange(tile.Links.Where(known.Add));
            if (!places.TryGetValue((tile.X, tile.Y), out List<List<BorderEdge>>? layers))
            {
                places[(tile.X, tile.Y)] = layers = [];
            }

            layers.Add(border);
        }

        return new GroundNavigationMesh(new GroundAgent(agent, AgentRadius, AgentHeight, StepHeight), [.. vertices], [.. polygons], [.. cornerVertices], [.. cornerNeighbours],
            [.. heightPoints], [.. triangles], [.. Passages(places)], [.. links]);
    }

    private static Tile ReadTile(ref ByteReader reader)
    {
        int vertexCount = UInt16(ref reader);
        int polygonCount = UInt16(ref reader);
        int connectionCount = UInt16(ref reader);
        int detailMeshCount = UInt16(ref reader);
        int detailVertexCount = UInt16(ref reader);
        int detailTriangleCount = UInt16(ref reader);
        int searchNodeCount = UInt16(ref reader);
        int linkCount = UInt16(ref reader);
        int segmentLinkCount = UInt16(ref reader);
        int clusterCount = UInt16(ref reader);
        reader.Skip(sizeof(ushort));

        // The tile's own header: its place and layer, its counts again, how many of its polygons are ground (the others are
        // its links'), its resolution, its bounds, and the counts of clusters and segment links.
        int x = reader.ReadInt32();
        int y = reader.ReadInt32();
        reader.Skip(sizeof(ushort));
        bool same = true;
        foreach (int count in (ReadOnlySpan<int>)[polygonCount, vertexCount, connectionCount, detailMeshCount, detailVertexCount, detailTriangleCount, searchNodeCount, linkCount])
        {
            same &= UInt16(ref reader) == count;
        }

        int groundCount = UInt16(ref reader);
        reader.Skip(sizeof(byte) + (2 * VectorSize));
        same &= UInt16(ref reader) == clusterCount;
        same &= UInt16(ref reader) == segmentLinkCount;
        reader.Skip(2 * sizeof(ushort));
        if (!same || segmentLinkCount != 0 || polygonCount != groundCount + linkCount || detailMeshCount != groundCount)
        {
            throw new InvalidDataException($"its counts do not fit together ({polygonCount} polygons, {groundCount} of ground, {linkCount} links, {segmentLinkCount} segment links)");
        }

        Vector3D[] vertices = new Vector3D[vertexCount];
        for (int index = 0; index < vertexCount; index++)
        {
            vertices[index] = Vector(ref reader);
        }

        TilePolygon[] ground = new TilePolygon[groundCount];
        TilePolygon[] linkPolygons = new TilePolygon[linkCount];
        for (int index = 0; index < polygonCount; index++)
        {
            bool isGround = index < groundCount;
            TilePolygon polygon = ReadPolygon(ref reader, isGround, vertexCount, groundCount);
            (isGround ? ground : linkPolygons)[isGround ? index : index - groundCount] = polygon;
        }

        ReadHeights(ref reader, ground, detailVertexCount, detailTriangleCount);
        reader.Skip(searchNodeCount * SearchNodeSize);
        List<GroundLink> links = [];
        for (int index = 0; index < linkCount; index++)
        {
            links.Add(ReadLink(ref reader, groundCount, linkPolygons));
        }

        // Each link's height, then the clusters, each ground polygon's cluster and the build cache with its size.
        reader.Skip(linkCount * sizeof(double));
        reader.Skip(clusterCount * ClusterSize);
        reader.Skip(groundCount * PolygonClusterSize);
        reader.Skip(Math.Max(0, reader.ReadInt32()));
        return new Tile(x, y, vertices, ground, links);
    }

    private static TilePolygon ReadPolygon(ref ByteReader reader, bool isGround, int vertexCount, int groundCount)
    {
        reader.Skip(sizeof(uint));
        ushort[] corners = new ushort[MaxPolygonCorners];
        ushort[] edges = new ushort[MaxPolygonCorners];
        for (int corner = 0; corner < MaxPolygonCorners; corner++)
        {
            corners[corner] = UInt16(ref reader);
        }

        for (int corner = 0; corner < MaxPolygonCorners; corner++)
        {
            edges[corner] = UInt16(ref reader);
        }

        ushort flags = UInt16(ref reader);
        int count = reader.ReadByte();
        byte kindAndArea = reader.ReadByte();
        int kind = kindAndArea >> KindShift;
        bool fits = isGround ? kind == GroundKind && count is >= GroundNavigationMesh.MinCorners and <= MaxPolygonCorners : kind == LinkKind && count == 2;
        if (!fits || corners.Take(count).Any(vertex => vertex >= vertexCount)
            || (isGround && edges.Take(count).Any(edge => (edge & SideBit) != 0
                ? (edge & ~SideBit) is not (SideGreaterX or SideGreaterZ or SideLesserX or SideLesserZ)
                : edge > groundCount)))
        {
            throw new InvalidDataException($"a polygon of kind {kind} with {count} corners does not fit the tile");
        }

        return new TilePolygon(corners[..count], edges[..count], (byte)(kindAndArea & AreaMask), flags, [], []);
    }

    // The tile's detail meshes, one per ground polygon in order: where its points and triangles start in the lists after
    // them (uint16 each) and how many it has (a byte each). A triangle is its three ends and a byte about its edges.
    private static void ReadHeights(ref ByteReader reader, TilePolygon[] ground, int pointCount, int triangleCount)
    {
        ReadOnlySpan<byte> meshes = reader.ReadBytes(ground.Length * DetailMeshSize);
        Vector3[] points = new Vector3[pointCount];
        for (int index = 0; index < pointCount; index++)
        {
            points[index] = ToWorld(Vector(ref reader));
        }

        ReadOnlySpan<byte> triangles = reader.ReadBytes(triangleCount * DetailTriangleSize);
        for (int index = 0; index < ground.Length; index++)
        {
            ReadOnlySpan<byte> mesh = meshes.Slice(index * DetailMeshSize, DetailMeshSize);
            int firstPoint = BinaryPrimitives.ReadUInt16LittleEndian(mesh);
            int firstTriangle = BinaryPrimitives.ReadUInt16LittleEndian(mesh[sizeof(ushort)..]);
            (int ownPoints, int ownTriangles) = (mesh[^2], mesh[^1]);
            if (firstPoint + ownPoints > pointCount || firstTriangle + ownTriangles > triangleCount)
            {
                throw new InvalidDataException($"the heights of polygon {index} are not in the tile");
            }

            // Without points of its own a polygon's triangles only join its corners.
            if (ownPoints == 0)
            {
                continue;
            }

            GroundTriangle[] own = new GroundTriangle[ownTriangles];
            for (int triangle = 0; triangle < ownTriangles; triangle++)
            {
                ReadOnlySpan<byte> ends = triangles.Slice((firstTriangle + triangle) * DetailTriangleSize, DetailTriangleSize);
                own[triangle] = new GroundTriangle(ends[0], ends[1], ends[2]);
            }

            ground[index] = ground[index] with { HeightPoints = points[firstPoint..(firstPoint + ownPoints)], Triangles = own };
        }
    }

    private static GroundLink ReadLink(ref ByteReader reader, int groundCount, TilePolygon[] linkPolygons)
    {
        Vector3D start = Vector(ref reader);
        Vector3D end = Vector(ref reader);
        double radius = Double(ref reader);
        int polygon = UInt16(ref reader) - groundCount;
        byte marks = reader.ReadByte();

        // The side of the tile it leaves by, and the object it belongs to.
        reader.Skip(sizeof(byte) + sizeof(ulong));
        return marks == TwoWayPointLink && polygon >= 0 && polygon < linkPolygons.Length
            ? new GroundLink(ToWorld(start), ToWorld(end), (float)radius, true, linkPolygons[polygon].Area, linkPolygons[polygon].Flags)
            : throw new InvalidDataException($"a link marked {marks:x2} with polygon {polygon + groundCount} is not supported");
    }

    // Joins the edges on greater sides to those they meet on lesser sides, in the same place's other layers and in the place beside it.
    private IEnumerable<GroundPassage> Passages(Dictionary<(int X, int Y), List<List<BorderEdge>>> places)
    {
        foreach (((int x, int y), List<List<BorderEdge>> layers) in places)
        {
            foreach (List<BorderEdge> layer in layers)
            {
                foreach (BorderEdge edge in layer.Where(edge => edge.Side is SideGreaterX or SideGreaterZ))
                {
                    (int X, int Y) beside = edge.Side == SideGreaterX ? (x + 1, y) : (x, y + 1);
                    IEnumerable<List<BorderEdge>> others = layers.Where(other => other != layer).Concat(places.GetValueOrDefault(beside) ?? []);
                    foreach (BorderEdge other in others.SelectMany(other => other).Where(other => Meet(edge, other)))
                    {
                        yield return new GroundPassage(edge.Corner, other.Corner);
                    }
                }
            }
        }
    }

    // Whether two edges face each other on the same line, overlap along it, and at either end of the overlap are no further
    // apart in height than twice the step the agent climbs, or cross in between.
    private bool Meet(BorderEdge edge, BorderEdge other)
    {
        bool alongZ = edge.Side == SideGreaterX;
        if (other.Side != (alongZ ? SideLesserX : SideLesserZ) || Math.Abs(Across(edge.Start) - Across(other.Start)) > BorderTolerance)
        {
            return false;
        }

        double from = Math.Max(Math.Min(Along(edge.Start), Along(edge.End)), Math.Min(Along(other.Start), Along(other.End))) + BorderTolerance;
        double to = Math.Min(Math.Max(Along(edge.Start), Along(edge.End)), Math.Max(Along(other.Start), Along(other.End))) - BorderTolerance;
        if (from > to)
        {
            return false;
        }

        double first = HeightAt(edge, from) - HeightAt(other, from);
        double last = HeightAt(edge, to) - HeightAt(other, to);
        return Math.Abs(first) <= 2 * StepHeight || Math.Abs(last) <= 2 * StepHeight || first * last < 0;

        double Along(Vector3D point) => alongZ ? point.Z : point.X;

        double Across(Vector3D point) => alongZ ? point.X : point.Z;

        double HeightAt(BorderEdge line, double along) =>
            line.Start.Y + ((line.End.Y - line.Start.Y) * ((along - Along(line.Start)) / (Along(line.End) - Along(line.Start))));
    }

    private static Vector3 ToWorld(Vector3D recast) => new((float)-recast.X, (float)-recast.Z, (float)recast.Y);

    private static ushort UInt16(ref ByteReader reader) => BinaryPrimitives.ReadUInt16LittleEndian(reader.ReadBytes(sizeof(ushort)));

    private static double Double(ref ByteReader reader)
    {
        double value = BinaryPrimitives.ReadDoubleLittleEndian(reader.ReadBytes(sizeof(double)));
        return double.IsFinite(value) ? value : throw new InvalidDataException($"a number at offset {reader.Position - sizeof(double)} is not finite");
    }

    private static Vector3D Vector(ref ByteReader reader) => new(Double(ref reader), Double(ref reader), Double(ref reader));

    private sealed record Tile(int X, int Y, Vector3D[] Vertices, TilePolygon[] Polygons, List<GroundLink> Links);

    private readonly record struct TilePolygon(ushort[] Vertices, ushort[] Edges, byte Area, ushort Flags, Vector3[] HeightPoints, GroundTriangle[] Triangles);

    // An edge on a tile's border: the mesh's corner it starts at, its side, and its ends.
    private readonly record struct BorderEdge(int Corner, int Side, Vector3D Start, Vector3D End);
}
