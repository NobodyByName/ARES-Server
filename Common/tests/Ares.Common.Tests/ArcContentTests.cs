using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;

namespace Ares.Common.Tests;

/// <summary>
/// <c>arc-spawners.json</c>, <c>arc-movement.json</c> and <c>bullet-impacts.json</c> in a content folder; the spawners are resolved against the
/// extracted game data, which the real-data tests need (<see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class ArcContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-arc-content-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [RealDataFact]
    public void The_shipped_dam_spawners_keep_to_routes_the_map_has_and_every_wasp_spawner_has_one()
    {
        MapData dam = RealGameData.Data.Names.Dam;
        IReadOnlyList<ArcSpawner> spawners = ShippedContent.Value.ArcSpawners(RealGameData.Data)[dam.WorldName];
        Assert.Equal(spawners.Count, spawners.Select(spawner => spawner.Id).Distinct(StringComparer.Ordinal).Count());
        ArcSpawner[] wasps = [.. spawners.Where(spawner => spawner.EnemyTypes.Contains(Arcs.Wasp.EnemyType))];
        Assert.NotEmpty(wasps);
        Assert.All(wasps, spawner => Assert.Single(spawner.Routes));
        Assert.All(spawners.SelectMany(spawner => spawner.Routes), route => Assert.Contains(dam.SplinePaths, path => path.Name == route));
    }

    [Fact]
    public void Every_arc_the_servers_spawn_has_a_movement_profile()
    {
        Assert.Contains(AresContent.ArcMovementFile, AresContent.FileNames);
        Assert.Equal(Arcs.All, ShippedContent.Value.ArcMovement.Keys);
    }

    [RealDataFact]
    public void A_spawner_on_a_route_the_map_lacks_is_refused()
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.ArcSpawnersFile);
        string text = File.ReadAllText(path);
        string route = ShippedContent.Value.ArcSpawners(RealGameData.Data)[RealGameData.Data.Names.Dam.WorldName].First(spawner => spawner.Routes.Count > 0).Routes[0];
        File.WriteAllText(path, text.Replace($"\"{route}\"", "\"BP_SplinePath_Missing\"", StringComparison.Ordinal));
        AresContentException error = Assert.Throws<AresContentException>(() => AresContent.Load(_directory).ArcSpawners(RealGameData.Data));
        Assert.Contains("BP_SplinePath_Missing", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_movement_profile_out_of_range_or_for_an_unknown_arc_is_refused()
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.ArcMovementFile);
        string text = File.ReadAllText(path);
        File.WriteAllText(path, text.Replace("\"turnBackChance\": 0.15", "\"turnBackChance\": 1.5", StringComparison.Ordinal));
        Assert.Contains("turnBackChance", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace("\"wasp\"", "\"hornet\"", StringComparison.Ordinal));
        Assert.Contains("hornet", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void The_shipped_wasp_physics_and_bullet_impacts_load()
    {
        ArcPhysicsProfile physics = ShippedContent.Value.ArcMovement[Arcs.Wasp].Physics;
        Assert.Equal((123.3, new Vector3D(190800, 222700, 357600), 1.0, 4.0), (physics.Mass, physics.Inertia, physics.LinearDamping, physics.AngularDamping));
        Assert.Equal(4, physics.Thrusters.Count);
        Assert.Equal(5, physics.Speeds.Count);
        Assert.Equal(new ArcHoverSpeedProfile(25, 3, 1000), physics.RecoverySpeed);
        Assert.Equal((true, 4.0, 200.0, ArcAlertness.Combat), (physics.RecoveryPush, physics.ThrusterResponse, physics.MinLookAhead, physics.HitAlertness));
        Assert.Equal(3.2, physics.HitMultipliers[ForceMagnitude.Medium]);
        // A medium hit: 160000 x 3.2 as an impulse.
        Assert.Equal(512000, physics.HitImpulse(ForceMagnitude.Medium), 1e-6);
        Assert.Equal(0, physics.HitImpulse(ForceMagnitude.None));

        Assert.Contains(AresContent.BulletImpactsFile, AresContent.FileNames);
        BulletImpacts impacts = ShippedContent.Value.BulletImpacts;
        Assert.Equal(ForceMagnitude.Small, impacts.Of(GameNames.Items.FerroI));
        Assert.Equal((ForceMagnitude.VerySmall, ForceMagnitude.VerySmall), (impacts.Of("DA_Item_NoSuchGun"), impacts.Of(null)));
    }

    [Fact]
    public void Physics_or_bullet_impacts_out_of_range_are_refused()
    {
        ShippedContent.CopyTo(_directory);
        string movement = Path.Combine(_directory, AresContent.ArcMovementFile);
        string text = File.ReadAllText(movement);
        File.WriteAllText(movement, text.Replace("\"recoverySpeed\": \"normal\"", "\"recoverySpeed\": \"ludicrous\"", StringComparison.Ordinal));
        Assert.Contains("recoverySpeed", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(movement, text.Replace("\"mass\": 123.3", "\"mass\": -1", StringComparison.Ordinal));
        Assert.Contains("mass", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(movement, text.Replace("\"thrusters\": [", "\"thrusters\": [[1, 2],", StringComparison.Ordinal));
        Assert.Contains("thruster", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(movement, text.Replace("\"hitAlertness\": 2", "\"hitAlertness\": 5", StringComparison.Ordinal));
        Assert.Contains("hitAlertness", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(movement, text.Replace("\"thrusterResponse\": 4", "\"thrusterResponse\": 0", StringComparison.Ordinal));
        Assert.Contains("responses", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(movement, text);

        string impacts = Path.Combine(_directory, AresContent.BulletImpactsFile);
        File.WriteAllText(impacts, File.ReadAllText(impacts).Replace("\"default\": \"verySmall\"", "\"default\": \"enormous\"", StringComparison.Ordinal));
        Assert.Contains("enormous", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
    }
}
