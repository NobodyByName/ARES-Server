using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Movement;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;
using static Ares.Raid.Tests.World.Collision.SyntheticMaps;

namespace Ares.Raid.Tests.World.Collision;

/// <summary>What stands in a doorway as its leaf comes back into it: a shutter 10 cm thick, across X at the origin, on level ground.</summary>
public sealed class DoorwayTests
{
    private const string Cell = "/Game/Cell";

    private static readonly PlacementFlags s_solid = PlacementFlags.BlocksPawn | CollisionChannelMask.Of(GameCollisionChannels.Minion);

    /// <summary>
    /// A player stands in the doorway and walks on once the leaf is there. The client knows where its character is: the server
    /// takes that over while the leaf is in the character, and moves it as through an open door.
    /// </summary>
    [Fact]
    public void A_player_stays_where_the_client_has_them_and_walks_on_out_of_the_leaf()
    {
        const uint Start = 100;
        const uint Pressed = Start + 30;
        const uint Leaves = Start + 120;
        const uint Last = Start + 200;

        // Farther than this from its middle the character is clear of the leaf.
        const double Clear = 45;
        (List<CharacterState> free, IReadOnlyCollection<uint> alone, _) = Walk(false, _ => default, double.PositiveInfinity);
        Assert.Empty(alone);
        Assert.InRange(free[^1].Position.X, 300, 540);

        (List<CharacterState> ticks, IReadOnlyCollection<uint> corrected, uint? blocks) = Walk(true, Place, PlayerMovement.PositionTolerance);

        // The leaf is in the way from the middle of the two seconds it takes, long before the player walks.
        Assert.InRange(Assert.NotNull(blocks), Pressed + 30, Pressed + 31);
        Assert.NotEmpty(corrected);
        Assert.All(corrected, frame => Assert.True(frame >= Leaves && Place(frame + 1).X < Clear));
        Assert.Equal(free.Count, ticks.Count);
        Assert.All(ticks.Zip(free), tick =>
        {
            Assert.InRange(ArcRoutes.Distance(tick.First.Position, tick.Second.Position), 0, PlayerMovement.PositionTolerance);
            Assert.InRange(ArcRoutes.Distance(tick.First.Velocity, tick.Second.Velocity), 0, 30);
        });
        return;

        // Where the client has its character: a frame reports the place after the tick before it.
        Vector3D Place(uint frame) => frame >= Start + 2 ? free[(int)(frame - Start - 2)].Position : default;

        (List<CharacterState> Ticks, IReadOnlyCollection<uint> Corrected, uint? Blocks) Walk(bool closes, Func<uint, Vector3D> place, double tolerance)
        {
            (CollisionWorld world, DoorStates states) = Doorway();
            PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0, world, tolerance);
            HashSet<uint> corrections = [];
            uint? shut = null;
            List<CharacterState> walked = ScriptedClient.Deliver(movement, frame => new ScriptedFrame(place(frame), Forward: frame > Leaves ? (sbyte)60 : (sbyte)0),
                ScriptedClient.InOrder(Start + 3, Last), frame =>
                {
                    Note();
                    double now = frame * PawnBlackboard.TickSeconds;
                    Assert.True(!closes || frame != Pressed || states.Press(0, now));
                    states.Advance(now);
                    shut ??= states.IsOpen(0) ? null : frame;
                });
            Note();
            return (walked, corrections, shut);

            void Note()
            {
                if (movement.LastReseed is { } last)
                {
                    corrections.Add(last.Frame);
                }
            }
        }
    }

    /// <summary>A Fireball that rests in the doorway is not thrown out by the leaf, and rolls on out of it when it next wants to.</summary>
    [Fact]
    public void A_ball_rolls_on_out_of_the_leaf()
    {
        const double Seconds = 20;
        const double Step = 1.0 / 30;
        const double Clear = 100;
        const double MostPerTick = 60;
        (CollisionWorld world, DoorStates states) = Doorway();
        WorldArcs arcs = new ArcYard { Collision = world }.Build();
        WorldArc ball = arcs.Spawn(Arcs.Fireball, new Vector3D(0, 0, 40), default)!;
        Assert.True(states.Press(0, 0));
        Vector3D before = arcs.Pose(ball).Location;
        double farthest = 0;
        for (double now = Step; now < Seconds; now += Step)
        {
            bool open = states.IsOpen(0);
            states.Advance(now);
            arcs.Advance(now);
            Vector3D after = arcs.Pose(ball).Location;
            if (open && !states.IsOpen(0))
            {
                Assert.InRange(before.X, -10, 10);
            }

            Assert.InRange(ArcRoutes.Distance(before, after), 0, MostPerTick);
            before = after;
            farthest = Math.Max(farthest, Math.Abs(after.X));
        }

        Assert.False(states.IsOpen(0));
        Assert.InRange(farthest, Clear, double.MaxValue);
        Assert.False(arcs.IsWreck(ball) || arcs.All[ball.Index].Destroyed);
    }

    // A doorway whose door starts open and takes two seconds to close.
    private static (CollisionWorld World, DoorStates States) Doorway()
    {
        MapCollisionBuilder builder = Builder();
        int cell = builder.AddCell(Cell, []);
        builder.AddPlacement(builder.AddBody(Body("ground", boxes: [Box(new Vector3(5000, 5000, 50))])), cell, At(0, 0, -50), s_solid);
        builder.AddPlacement(builder.AddBody(Body("shutter", boxes: [Box(new Vector3(5, 300, 200))])), cell, At(0, 0, 200), s_solid);
        builder.MakeDoorPart("Shutter", DoorPartKind.ClosedLeaf);
        MapCollision map = builder.Build();
        DoorPlacement[] doors = [new(Cell, "Shutter") { StartAsOpened = true }];
        DoorStates states = new(doors, []);
        return (new CollisionWorld(map) { Doors = new DoorCollision(map, doors, states) }, states);
    }
}
