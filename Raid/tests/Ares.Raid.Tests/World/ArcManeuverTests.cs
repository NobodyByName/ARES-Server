using System.Numerics;
using Ares.Raid.World;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>How walking ARCs move about near their target: to where they see it, past it and back.</summary>
public sealed class ArcManeuverTests
{
    private const double Step = 1.0 / 30;

    [Theory]
    [InlineData("bully")]
    [InlineData("bastion")]
    public void It_goes_around_a_wall_to_where_it_sees_its_target_and_fires(string name)
    {
        ArcClass type = Arcs.All.Single(arc => arc.Name == name);
        Vector3D place = WalkerYard.Place;
        WalkerYard yard = new(type, shutIn: false, WalkerYard.NeverCharges, (place with { X = place.X + 700 }, new Vector3(50, 700, 1000)));
        yard.Run(1);
        yard.Player(1400);
        yard.Fight();
        yard.Until(() => yard.Bullets.Count > 0 || yard.Blasts.Count > 0, 60);
    }

    [Fact]
    public void It_stands_still_once_it_sees_its_target()
    {
        Vector3D place = WalkerYard.Place;
        WalkerYard yard = new(Arcs.Bastion, shutIn: false, null, (place with { X = place.X + 700 }, new Vector3(50, 700, 1000)));
        yard.Run(1);
        yard.Player(1400);
        yard.Fight();
        yard.Until(() => yard.Bullets.Count > 0, 60);
        yard.Run(15);
        Vector3D stood = yard.Pose.Location;
        yard.Run(10);
        Assert.InRange(ArcRoutes.Distance(stood, yard.Pose.Location), 0, 100);
    }

    [Fact]
    public void A_bully_runs_past_its_target_and_uses_both_its_weapons()
    {
        WalkerYard yard = new(Arcs.Bully, shutIn: false, WalkerYard.NeverCharges);
        yard.Run(1);
        yard.Player(1500);
        yard.Fight();
        double farthest = 0;
        yard.Until(() =>
        {
            farthest = Math.Max(farthest, yard.Distance(1500));
            return false;
        }, 40, required: false);
        Assert.InRange(farthest, 2500, 4800);
        Assert.InRange(yard.States().Count(state => state == Arcs.Bully.Shotgun!.States.Active), 2, 20);
        Assert.InRange(yard.States().Count(state => state == BullyLauncher.States.Shot), 2, 10);
    }

    // Outside a building of Pendola Pass, out of sight of a player who stands inside.
    [Theory]
    [InlineData("bully", 9001, 23364)]
    [InlineData("bully", 8631, 21712)]
    [InlineData("bastion", 9001, 23364)]
    public void Among_buildings_it_finds_a_place_from_which_it_sees_a_player_inside(string name, double x, double y)
    {
        const ulong Player = 0x5151;
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        ScriptedPlayer session = new(gameData: game, collision: RealMaps.Collision(GameNames.Maps.PendolaPass));
        CollisionWorld world = session.Raid.Collision!;
        ArcSensedPlayer player = new(Player, new Vector3D(7476, 22332, -13815), default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive };
        WorldArcs arcs = new ArcYard { Game = game, Collision = world, Ways = game.GroundPaths(), Players = () => [player] }.Build(session);
        WorldArc arc = arcs.Spawn(Arcs.All.Single(type => type.Name == name), new Vector3D(x, y, -13600), default)!;
        (double seen, double farthest) = (0, 0);
        for (int frame = 1; frame <= 60 * 30; frame++)
        {
            // They shoot at it every five seconds, so it goes on fighting.
            if (frame % 150 == 1)
            {
                arcs.Provoke(arc, Player, player.Location, frame * Step);
            }

            arcs.Advance(frame * Step);
            seen += arcs.Perception(arc).TargetVisible ? Step : 0;
            farthest = Math.Max(farthest, ArcRoutes.Distance(arcs.Pose(arc).Location, player.Location));
        }

        Assert.InRange(seen, 10, 60);
        Assert.InRange(farthest, 0, 6000);
    }
}
