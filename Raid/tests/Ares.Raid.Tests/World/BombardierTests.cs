using System.Numerics;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A Bombardier on a floor among scripted players, through the raid's ARCs.</summary>
public sealed class BombardierTests
{
    [Fact]
    public void It_stops_where_it_sees_a_player_and_lobs_one_shell_after_another_at_them()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(6000);
        yard.Fight();
        yard.Until(() => Shells(yard) == 1, 10);
        double stood = yard.Pose.Location.X;
        double first = yard.Now;
        yard.Until(() => Shells(yard) == 4, 15);

        // Half a second of wind-up and two seconds between shells.
        Assert.InRange((yard.Now - first) / 3, 2.4, 3.2);
        Assert.InRange(yard.Pose.Location.X - stood, -10, 60);

        // Each blast lands on the player, who stands still.
        yard.Run(8);
        Assert.NotEmpty(yard.Blasts);
        Assert.All(yard.Blasts, blast => Assert.Equal(WalkerYard.Target, blast.Player.Target));
    }

    [Fact]
    public void Its_head_turns_to_a_player_beside_it_before_it_fires()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(0, 5000);
        yard.Fight();
        yard.Until(() => Shells(yard) == 1, 10);

        // It leaves on the player's side, up and over.
        WorldMissile shell = yard.Arcs.Missiles[0];
        Assert.True(shell.Velocity.Y > 10 * Math.Abs(shell.Velocity.X));
        Assert.True(shell.Velocity.Z > 0);
        Assert.Equal(BombardierArc.HeadPartId, yard.Arcs.TurretAim(yard.Arc).Guns[0].PartId);
    }

    [Fact]
    public void It_fires_at_no_one_who_is_too_near()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(1200);
        yard.Fight();
        yard.Run(8);
        Assert.Equal(0, Shells(yard));
    }

    [Fact]
    public void It_pushes_a_player_near_it_away_after_a_warning()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(1200);
        yard.Fight();
        yard.Until(() => yard.States().Contains(new CapabilityStatePath([2, 21])), 5);
        double warned = yard.Now;
        yard.Until(() => yard.Blasts.Count > 0, 6);

        // Three seconds to get away, then one wave.
        Assert.InRange(yard.Now - warned, 2.9, 3.3);
        Assert.Equal(WalkerYard.Target, yard.Blasts[0].Player.Target);
        Assert.NotEqual(Push.None, yard.Blasts[0].Player.Push);
        yard.Run(2);
        Assert.Single(yard.Blasts);
        Assert.Equal(0, Shells(yard));
    }

    [Fact]
    public void Without_its_mortar_it_comes_near_enough_to_push()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(4000);
        Assert.NotNull(yard.Arcs.Break(yard.Arc, yard.Arcs.Health(yard.Arc)!.Model.Parts[BombardierMortar.PartId].Bone));
        yard.Fight();
        yard.Until(() => yard.Blasts.Count > 0, 30);
        Assert.NotEqual(Push.None, yard.Blasts[0].Player.Push);
    }

    [Fact]
    public void It_pushes_no_one_who_is_out_of_reach()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(3000);
        yard.Fight();
        yard.Run(8);
        Assert.DoesNotContain(new CapabilityStatePath([2, 21]), yard.States());
    }

    [Fact]
    public void It_walks_on_once_the_player_is_out_of_its_reach()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(6000);
        yard.Fight();
        yard.Until(() => Shells(yard) == 1, 10);
        yard.Players.Clear();
        yard.Player(15000);
        yard.Run(4);
        double from = yard.Pose.Location.X;
        yard.Run(5);
        Assert.InRange((yard.Pose.Location.X - from) / 5, 150, 240);
    }

    [Fact]
    public void It_goes_nearer_to_a_player_under_a_roof_no_shell_gets_under()
    {
        WalkerYard yard = new(Arcs.Bombardier, shutIn: false, (new Vector3D(108000, 100000, WalkerYard.FloorHeight + 300), new Vector3(5500, 5500, 10)));
        yard.Run(1);

        // Far from the edges: near one, a shell comes down close enough.
        yard.Player(8000);
        yard.Fight();
        double from = yard.Pose.Location.X;
        yard.Run(6);
        Assert.Equal(0, Shells(yard));
        Assert.True(yard.Pose.Location.X - from > 500);
    }

    [Fact]
    public void Its_broken_mortar_never_fires_again()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(6000);
        yard.Fight();
        yard.Until(() => Shells(yard) == 1, 10);
        Assert.NotNull(yard.Arcs.Break(yard.Arc, yard.Arcs.Health(yard.Arc)!.Model.Parts[BombardierMortar.PartId].Bone));
        yard.Run(0.1);
        int states = yard.States().Count(state => state.Equals(BombardierMortar.States.Windup));
        yard.Run(8);
        Assert.Equal(states, yard.States().Count(state => state.Equals(BombardierMortar.States.Windup)));
        Assert.False(yard.Arcs.IsWreck(yard.Arc));
    }

    private static int Shells(WalkerYard yard) => yard.States().Count(state => state == BombardierMortar.States.Shot);

    private static WalkerYard Yard() => new(Arcs.Bombardier, shutIn: false);
}
