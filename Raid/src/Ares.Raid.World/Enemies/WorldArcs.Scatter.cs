using System.Numerics;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies;

/// <summary>The grenades a mortar's shell bursts into (<see cref="ArcMortar.Scatter"/>).</summary>
public sealed partial class WorldArcs
{
    // Sets a shell's burst apart from its ARC's movement and weapons, which are drawn with the same seed.
    private const int ScatterSalt = 0x53434154;

    // Sets the bursts of one ARC's shells apart from each other.
    private const int ShellSalt = 7919;

    // The first grenade flies on as the shell did, the others evenly around it, each turned away by an angle of its own.
    private void Scatter(WorldMissile shell, ArcScatter scatter)
    {
        if (shell.EndedAt is not { } now || _builds[shell.Arc.Class].Profile.Shooting?.Grenades is not { } profile)
        {
            return;
        }

        Random random = new(unchecked((_motions[shell.Arc.Index].Seed ^ ScatterSalt) + (shell.Number * ShellSalt)));
        Vector3D last = shell.LastVelocity;
        double speed = ArcRoutes.Distance(last, default);
        Double3 ahead = speed > 0 ? new Double3(last.X / speed, last.Y / speed, last.Z / speed) : new Double3(0, 0, -1);
        Double3 side = ArcHoverMath.SafeNormal(new Double3(-ahead.Y, ahead.X, 0));
        if (side == default)
        {
            side = new Double3(1, 0, 0);
        }

        speed = Math.Max(speed, scatter.MinSpeed);

        // Off the surface it hit, if it hit one, so that the grenades do not start inside it.
        Vector3D normal = shell.HitNormal;
        double clear = profile.Radius + 1;
        Vector3D from = new(shell.Location.X + (normal.X * clear), shell.Location.Y + (normal.Y * clear), shell.Location.Z + (normal.Z * clear));
        double offset = normal == default ? scatter.StartOffset : 0;
        double first = random.NextDouble() * 360;
        for (int index = 0; index < scatter.Count; index++)
        {
            Double3 way = ahead;
            if (index > 0)
            {
                Double3 aside = ArcHoverMath.RotateAngleAxis(ahead, ArcHoverMath.Lerp(scatter.MinDegrees, scatter.MaxDegrees, random.NextDouble()), side);
                way = ArcHoverMath.RotateAngleAxis(aside, first + (360.0 * index / (scatter.Count - 1)), ahead);
            }

            Vector3D start = new(from.X + (way.X * offset), from.Y + (way.Y * offset), from.Z + (way.Z * offset));
            AddMissile(shell.Arc, shell.Weapon, start, new Vector3((float)(way.X * speed), (float)(way.Y * speed), (float)(way.Z * speed)), now,
                new ArcGrenadeFlight(scatter.Grenade, profile, start, new Vector3D(way.X * speed, way.Y * speed, way.Z * speed), Collision, new Random(random.Next())));
        }
    }
}
