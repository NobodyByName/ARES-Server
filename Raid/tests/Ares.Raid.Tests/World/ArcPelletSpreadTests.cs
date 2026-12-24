using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>Which way the pellets of an ARC's shotgun go.</summary>
public sealed class ArcPelletSpreadTests
{
    private const double Range = 9000;
    private const ulong Target = 1;
    private const ulong Other = 2;

    private static readonly ArcPellets s_pellets = new(25, 0.4, 0.01, 10, 3, 1, -5, 0, 10, 1, 4, 1000, 1);
    private static readonly ArcTargetBody s_body = new(100, 35, 90);
    private static readonly Double3 s_muzzle = new(0, 0, 100);
    private static readonly Double3 s_forward = new(1, 0, 0);

    [Fact]
    public void They_fill_a_wide_ellipse_that_rises_to_where_the_gun_points()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            (double Yaw, double Pitch)[] ways = [.. Ways(seed).Select(way => (Degrees(Math.Atan2(way.Y, way.X)), Degrees(Math.Asin(way.Z))))];
            Assert.Equal(25, ways.Length);
            Assert.All(ways, way => Assert.InRange(way.Yaw, -30.5, 30.5));
            Assert.All(ways, way => Assert.InRange(way.Pitch, -15.5, 10.5));

            // To both sides, and no two the same way.
            Assert.InRange(ways.Count(way => way.Yaw > 0), 8, 17);
            Assert.Equal(25, ways.Distinct().Count());
            Assert.InRange(ways.Average(way => way.Pitch), -5, 0);
        }
    }

    [Theory]
    [InlineData(400, 4, 8)]
    [InlineData(1500, 2, 3)]
    [InlineData(2900, 2, 3)]
    public void A_few_of_them_hit_the_player_it_fires_at(double distance, int least, int most)
    {
        // Up close some of the others hit them by chance as well.
        for (int seed = 0; seed < 20; seed++)
        {
            Assert.InRange(Hits(Ways(seed, At(Target, distance, 0)), At(Target, distance, 0)), least, most);
        }
    }

    [Fact]
    public void Another_player_in_front_of_it_takes_fewer_and_one_at_its_side_none()
    {
        ArcSensedPlayer target = At(Target, 2900, 0);
        ArcSensedPlayer other = At(Other, 2900, 900);
        ArcSensedPlayer aside = At(Other, 0, 2900);
        for (int seed = 0; seed < 20; seed++)
        {
            Assert.InRange(Hits(Ways(seed, target, other), other), 1, 2);
            Assert.Equal(0, Hits(Ways(seed, target, aside), aside));
        }
    }

    [Fact]
    public void Nobody_is_hit_whom_it_does_not_point_at()
    {
        ArcSensedPlayer behind = At(Target, -1000, 0);
        Assert.Equal(0, Hits(Ways(1, behind), behind));
    }

    private static List<Double3> Ways(int seed, params ArcSensedPlayer[] players)
    {
        ArcPelletSpread spread = new(s_pellets, Range, s_body, new Random(seed));
        foreach (ArcSensedPlayer player in players)
        {
            spread.Add(player, s_muzzle, s_forward, player.Target == Target);
        }

        List<Double3> ways = [];
        while (!spread.Done)
        {
            ways.Add(spread.Next(s_muzzle, s_forward, players));
        }

        Assert.All(ways, way => Assert.Equal(1, way.Length(), 1e-6));
        return ways;
    }

    // How many fly through the middle of a player's body, which is a little smaller than the body.
    private static int Hits(List<Double3> ways, ArcSensedPlayer player)
    {
        Vector3D middle = player.Location with { Z = player.Location.Z + s_body.MiddleHeight };
        return ways.Count(way => ArcGunnery.CapsuleEntry(s_muzzle.ToVector3D(), (s_muzzle + (way * Range)).ToVector3D(), middle, s_body.Radius * 0.6, s_body.HalfHeight * 0.75) is not null);
    }

    private static ArcSensedPlayer At(ulong target, double ahead, double aside) =>
        new(target, new Vector3D(ahead, aside, 0), default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive };

    private static double Degrees(double radians) => radians * 180 / Math.PI;
}
