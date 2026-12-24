using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core;
using static Ares.Raid.Tests.World.Collision.SyntheticMaps;

namespace Ares.Raid.Tests.World.Collision;

public sealed class MapCollisionLoaderTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("ares-game-data-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void Without_a_directory_no_collision_is_loaded()
    {
        Assert.Null(MapCollisionLoader.Load(null, MapName, out string? problem));
        Assert.Contains("game-data-dir", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void A_missing_directory_is_reported()
    {
        string missing = Path.Combine(_directory, "missing");
        Assert.Null(MapCollisionLoader.Load(missing, MapName, out string? problem));
        Assert.Contains(missing, problem, StringComparison.Ordinal);
    }

    [Fact]
    public void A_missing_file_is_reported_with_its_path()
    {
        Assert.Null(MapCollisionLoader.Load(_directory, MapName, out string? problem));
        Assert.Contains(Path.Combine(_directory, GameDataFiles.CollisionPath(MapName)), problem, StringComparison.Ordinal);
    }

    [Fact]
    public void A_file_for_another_game_build_is_refused_with_the_reason()
    {
        Write(GameBuild.GameDataBuildId + 1);
        Assert.Null(MapCollisionLoader.Load(_directory, MapName, out string? problem));
        Assert.Contains($"game build {GameBuild.GameDataBuildId + 1}, expected {GameBuild.GameDataBuildId}", problem, StringComparison.Ordinal);
    }

    /// <summary>A raid must not go on without its walls because the operator updated ARES and not the game data.</summary>
    [Fact]
    public void A_file_in_the_format_of_another_version_stops_the_raid()
    {
        Write(GameBuild.GameDataBuildId);
        string path = Path.Combine(_directory, GameDataFiles.CollisionPath(MapName));
        using (FileStream file = File.OpenWrite(path))
        {
            // The format version follows the eight letters the file starts with.
            file.Position = 8;
            file.Write(BitConverter.GetBytes(MapCollisionFile.FormatVersion - 1));
        }

        GameDataException error = Assert.Throws<GameDataException>(() => MapCollisionLoader.Load(_directory, MapName, out _));
        Assert.Contains(path, error.Message, StringComparison.Ordinal);
        Assert.Contains("Run ARES-GameDataExtract again", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_file_for_this_build_is_loaded()
    {
        Write(GameBuild.GameDataBuildId);
        MapCollision? map = MapCollisionLoader.Load(_directory, MapName, out string? problem);
        Assert.Null(problem);
        Assert.NotNull(map);
        Assert.Equal(10, new CollisionWorld(map).GroundHeight(0, 0, 100, 200, PlacementFlags.BlocksPawn));
    }

    /// <summary>Without the shapes of what lands, a raid goes on with its map's collision alone.</summary>
    [Fact]
    public void The_shapes_of_what_lands_have_a_file_of_their_own()
    {
        Write(GameBuild.GameDataBuildId);
        Assert.Null(MapCollisionLoader.LoadArrivals(_directory, out string? problem));
        Assert.Contains(Path.Combine(_directory, GameDataFiles.ArrivalCollision), problem, StringComparison.Ordinal);

        Write(GameBuild.GameDataBuildId, GameDataFiles.ArrivalCollision);
        Assert.Equal("/Game/Cell", Assert.Single(MapCollisionLoader.LoadArrivals(_directory, out problem)!.Cells).PackageName);
        Assert.Null(problem);
    }

    /// <summary>Game data from an earlier version has the file without the ship, which only a raid with a Frigate misses.</summary>
    [Fact]
    public void Shapes_without_the_raids_Frigate_are_reported()
    {
        MapCollision shapes = ArrivalCollisionTests.Shapes("/Game/Ship");
        Assert.Null(MapCollisionLoader.MissingShip(shapes, null));
        Assert.Null(MapCollisionLoader.MissingShip(shapes, "/Game/Ship"));
        Assert.Contains("/Game/OtherShip", MapCollisionLoader.MissingShip(shapes, "/Game/OtherShip"), StringComparison.Ordinal);
    }

    private void Write(int gameBuildId, string? file = null)
    {
        MapCollisionBuilder builder = Builder(gameBuildId);
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(Body("box", boxes: [Box(new Vector3(10, 10, 10))])), cell, At(0, 0, 0), PlacementFlags.BlocksPawn);
        string path = Path.Combine(_directory, file ?? GameDataFiles.CollisionPath(MapName));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using FileStream stream = File.Create(path);
        MapCollisionFile.Write(stream, builder.Build());
    }
}
