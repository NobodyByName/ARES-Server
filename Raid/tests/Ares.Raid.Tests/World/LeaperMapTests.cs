using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Leapers fight a player at their own spawners, on the ground of every map.</summary>
public sealed class LeaperMapTests
{
    private const double Step = 1.0 / 30;
    private const ulong Player = 0x5151;

    // How far from it the player stands, in centimetres, and how high eyes are above the ground.
    private const double Near = 1200;
    private const double Far = 2000;
    private const double Eyes = 150;

    // The ground is within this distance below the middle of one that stands and of a wreck, in centimetres.
    private const double StandingReach = 250;
    private const double WreckReach = 120;

    [Theory]
    [MemberData(nameof(ArcMapTests.Maps), MemberType = typeof(ArcMapTests))]
    public void It_notices_a_player_hurts_them_loses_a_leg_dies_and_lies_on_the_ground(string name)
    {
        RaidGameData game = new(RealGameData.Require(), RealGameData.Data.Map(name), ShippedContent.Value);
        ScriptedPlayer session = new(gameData: game, collision: MapCollisionLoader.Load(RealGameData.Directory, name, out string? problem) ?? throw new InvalidOperationException(problem));
        ArcSpawner[] spawners = [.. game.ArcSpawners.Where(spawner => spawner.EnemyTypes.Contains(Arcs.Leaper.EnemyType))];
        if (spawners.Length == 0)
        {
            Assert.Skip("No Leaper comes to this map");
        }

        Assert.Contains(Arcs.Leaper, game.ArcGround.Keys);
        List<string> wrong = [];
        int fought = 0;
        for (int index = 0; index < spawners.Length; index++)
        {
            if (Fight(session, game, spawners[index], index) is not { } result)
            {
                continue;
            }

            fought++;
            if (result.Length > 0)
            {
                wrong.Add($"{spawners[index].Label}: {result}");
            }
        }

        TestContext.Current.TestOutputHelper?.WriteLine($"{name}: {fought} of {spawners.Length} fought");
        Assert.True(wrong.Count == 0, string.Join('\n', wrong));
        Assert.True(fought >= (spawners.Length + 1) / 2, $"only {fought} of {spawners.Length} spawners have a place in sight for a player");
    }

    // What went wrong in a fight, empty when nothing did; null when no player can stand in its sight there.
    private static string? Fight(ScriptedPlayer session, RaidGameData game, ArcSpawner spawner, int seed)
    {
        CollisionWorld world = session.Raid.Collision!;
        List<ArcSensedPlayer> players = [];
        List<ArcBlastLanding> landed = [];
        WorldArcs arcs = new(session.Raid.State.Replication, session.Raid.Imports, game.ArcMovement, world, game.ArcDamage, 0, game.ArcAwareness)
        {
            Players = () => players,
            GroundData = new ArcGroundData(game.ArcGround, game.GroundPaths()) { Walkers = game.Data.ArcWalkers.ByClass },
            Shockwaves = new ArcShockwaveData(game.ArcShockwaves, game.Data.ArcExplosions.ByClass),
            Jumps = new ArcJumpingData(game.ArcJumps, game.Data.ArcJumps.ByClass),
            Blast = new ArcBlast(world, PlayerStartCapsule.Group),
            BlastLanded = landed.Add,
        };
        if (arcs.Spawn(Arcs.Leaper, spawner, game.Map.SplinePaths, game.ArcPopulation.MovementOf(Arcs.Leaper)!, world, seed) is not { } arc)
        {
            return "it has no place";
        }

        double now = 0;
        Until(() => false, 2);
        if (InSight(world, new GroundNavigation(game.GroundMeshes[Arcs.Leaper.GroundAgent!]), arcs.Pose(arc)) is not { } place)
        {
            return null;
        }

        players.Add(new ArcSensedPlayer(Player, place, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
        if (!Until(() => arcs.Perception(arc) is { Alertness: ArcAiState.Combat, Target: Player }, 30))
        {
            return $"it did not notice the player at {place}, from {arcs.Pose(arc).Location}";
        }

        if (!Until(() => landed.Count > 0, 60))
        {
            return $"it did not hurt the player at {place}, from {arcs.Pose(arc).Location}";
        }

        players.Clear();
        if (arcs.Break(arc, "LowerLeg_L_01") is null)
        {
            return "its leg did not break";
        }

        Until(() => false, 8);
        if (arcs.IsWreck(arc) || !OnGround(world, arcs.Pose(arc).Location, StandingReach))
        {
            return $"without a leg it is {(arcs.IsWreck(arc) ? "dead" : "off the ground")} at {arcs.Pose(arc).Location}";
        }

        if (!arcs.Kill(arc) || !Until(() => arcs.WreckAtRest(arc), 25))
        {
            return "its wreck does not come to rest";
        }

        return OnGround(world, arcs.Pose(arc).Location, WreckReach) ? "" : $"its wreck is off the ground at {arcs.Pose(arc).Location}";

        bool Until(Func<bool> done, double seconds)
        {
            for (double end = now + seconds; now < end;)
            {
                now += Step;
                arcs.Advance(now);
                if (done())
                {
                    return true;
                }
            }

            return false;
        }
    }

    // The nearest place on its ground that it sees, ahead of it or else to a side.
    private static Vector3D? InSight(CollisionWorld world, GroundNavigation paths, ArcPose pose)
    {
        Double3 from = Double3.From(pose.Location);
        foreach (double turn in (double[])[0, 30, -30, 60, -60, 90, -90])
        {
            (double sine, double cosine) = Math.SinCos(pose.Yaw + (turn * Math.PI / 180));
            for (double far = Near; far <= Far; far += 200)
            {
                if (paths.Nearest((from + new Double3(cosine * far, sine * far, 0)).ToVector3D(), 500) is not { } place || paths.Find(pose.Location, place).Count == 0
                    || world.Raycast(place with { Z = place.Z + Eyes }, -System.Numerics.Vector3.UnitZ, 2 * Eyes, GameCollisionChannels.PlayerPawn, CollisionComplexity.Simple)
                        is not { Distance: > 0 } ground)
                {
                    continue;
                }

                Double3 way = Double3.From(ground.Point) + (ArcHoverMath.Up * Eyes) - from;
                if (way.Length() >= Near * 0.8 && world.Raycast(pose.Location, way.Normalized().ToVector3(), way.Length(), GameCollisionChannels.AiVisibility, CollisionComplexity.Simple) is null)
                {
                    return ground.Point;
                }
            }
        }

        return null;
    }

    private static bool OnGround(CollisionWorld world, Vector3D at, double reach) =>
        world.Raycast(at, -System.Numerics.Vector3.UnitZ, reach, GameCollisionChannels.Minion, CollisionComplexity.Simple) is not null;
}
