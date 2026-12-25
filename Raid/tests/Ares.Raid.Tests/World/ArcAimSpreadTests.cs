using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

public sealed class ArcAimSpreadTests
{
    private const double WaspSpreadDegrees = 1.0;
    private const double AimHeight = 100;
    private const double TargetRadius = 35;
    private const double TargetHalfHeight = 90;
    private const double MuzzleSpeed = 12000;
    private const double GravityScale = 1.0;

    [Fact]
    public void Effective_spread_prevents_guaranteed_hits_at_combat_range_and_grows_for_moving_targets()
    {
        Vector3D start = new(0, 0, 600);
        Vector3D targetFeet = new(1500, 0, 100);
        Vector3D targetCentre = targetFeet with { Z = targetFeet.Z + AimHeight };
        Vector3D aimDir = ArcGunnery.Direction(start, targetCentre, default, MuzzleSpeed, GravityScale);
        const double Range = 2500;
        double standingSpread = ArcGunnery.EffectiveSpreadDegrees(WaspSpreadDegrees, 0, 0);
        double movingSpread = ArcGunnery.EffectiveSpreadDegrees(WaspSpreadDegrees, 450, 0);
        Assert.True(movingSpread > standingSpread);

        int standingHits = CountHits(standingSpread, 123);
        int movingHits = CountHits(movingSpread, 123);
        Assert.InRange(standingHits, 1, 99);
        Assert.InRange(movingHits, 0, standingHits);
        return;

        int CountHits(double halfAngleDegrees, int seed)
        {
            Random random = new(seed);
            int hits = 0;
            for (int i = 0; i < 100; i++)
            {
                Vector3D dir = ArcGunnery.Spread(aimDir, halfAngleDegrees, random);
                Vector3D end = new(start.X + (dir.X * Range), start.Y + (dir.Y * Range), start.Z + (dir.Z * Range));
                if (ArcGunnery.CapsuleEntry(start, end, targetCentre, TargetRadius, TargetHalfHeight) is not null)
                {
                    hits++;
                }
            }

            return hits;
        }
    }

    [Fact]
    public void Effective_spread_grows_across_a_burst_and_spread_is_deterministic_for_its_seed()
    {
        double first = ArcGunnery.EffectiveSpreadDegrees(WaspSpreadDegrees, 0, 0);
        double third = ArcGunnery.EffectiveSpreadDegrees(WaspSpreadDegrees, 0, 2);
        double capped = ArcGunnery.EffectiveSpreadDegrees(WaspSpreadDegrees, 0, 20);
        Assert.True(third > first);
        Assert.True(capped > third);
        Assert.Equal(capped, ArcGunnery.EffectiveSpreadDegrees(WaspSpreadDegrees, 0, 50));

        Vector3D axis = new(1, 0, 0);
        Assert.Equal(ArcGunnery.Spread(axis, third, new Random(7)), ArcGunnery.Spread(axis, third, new Random(7)));
    }
}
