using Ares.Common.Maps;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Common.Tests;

public sealed class HeightFieldTileSurfaceAtTests
{
    private static HeightFieldTile CreateTile() => new(
        CellIndex: 0,
        Origin: new Vector3D(100, 200, 0),
        SpacingX: 100,
        SpacingY: 100,
        HeightScale: 1,
        CountX: 3,
        CountY: 3,
        Heights: [0, 0, 0, 0, 0, 0, 0, 0, 0],
        CellFlags: [HeightFieldCellFlags.None, HeightFieldCellFlags.None, HeightFieldCellFlags.None, HeightFieldCellFlags.None],
        CellSurfaces:
        [
            PhysicalSurfaceType.Default, PhysicalSurfaceType.Concrete,
            PhysicalSurfaceType.Metal, PhysicalSurfaceType.SaltFlat,
        ]);

    [Fact]
    public void SurfaceAt_FarOutOfRangePositiveCoordinates_ClampsToHighEdge()
    {
        HeightFieldTile tile = CreateTile();

        // Values above int.MaxValue overflowed (int)Math.Floor(...) to int.MinValue,
        // which Math.Clamp erroneously mapped to cell 0 instead of the high edge.
        Assert.Equal(PhysicalSurfaceType.SaltFlat, tile.SurfaceAt(1e20, 1e20));
        Assert.Equal(PhysicalSurfaceType.SaltFlat, tile.SurfaceAt(double.PositiveInfinity, double.PositiveInfinity));
        Assert.Equal(PhysicalSurfaceType.Concrete, tile.SurfaceAt(1e20, 250));
        Assert.Equal(PhysicalSurfaceType.Metal, tile.SurfaceAt(150, 1e20));
    }

    [Fact]
    public void SurfaceAt_NegativeAndNanCoordinates_ClampsToLowEdge()
    {
        HeightFieldTile tile = CreateTile();

        Assert.Equal(PhysicalSurfaceType.Default, tile.SurfaceAt(-1e20, -1e20));
        Assert.Equal(PhysicalSurfaceType.Default, tile.SurfaceAt(double.NegativeInfinity, double.NegativeInfinity));
        Assert.Equal(PhysicalSurfaceType.Default, tile.SurfaceAt(double.NaN, double.NaN));
    }
}
