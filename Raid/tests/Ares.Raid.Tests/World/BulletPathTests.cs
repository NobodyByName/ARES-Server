using System.Numerics;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

public sealed class BulletPathTests
{
    [Fact]
    public void Reaching_the_world_impact_marks_the_path_ended_and_hit_world_on_that_step()
    {
        ArcBulletImpact impact = new(new Vector3D(50, 0, 0), new Vector3(-1, 0, 0), new Vector3(1, 0, 0), 0.05);
        BulletPath path = new(new Vector3D(0, 0, 0), new Vector3(1000, 0, 0), 10000, 0, impact);

        bool flew = path.Fly(1.0, out (Vector3D From, Vector3D To) stretch);

        Assert.True(flew);
        Assert.Equal(new Vector3D(0, 0, 0), stretch.From);
        Assert.Equal(0.05, path.Seconds, 9);
        Assert.True(path.Ended);
        Assert.True(path.HitWorld);
    }

    [Fact]
    public void Flying_short_of_the_world_impact_stays_in_flight()
    {
        ArcBulletImpact impact = new(new Vector3D(500, 0, 0), new Vector3(-1, 0, 0), new Vector3(1, 0, 0), 0.5);
        BulletPath path = new(new Vector3D(0, 0, 0), new Vector3(1000, 0, 0), 10000, 0, impact);

        bool flew = path.Fly(0.1, out _);

        Assert.True(flew);
        Assert.Equal(0.1, path.Seconds, 9);
        Assert.False(path.Ended);
        Assert.False(path.HitWorld);
    }
}