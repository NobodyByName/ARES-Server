using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Movement;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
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

    /// <summary>The client knows where its character is while the leaf passes it: the server takes that over and neither holds nor throws it.</summary>
    [Fact]
    public void A_player_stays_where_the_client_has_them_and_walks_on_out_of_the_leaf()
    {
        const uint Start = 100;
        const uint Pressed = Start + 30;
        const uint Leaves = Start + 120;
        const uint Last = Start + 200;
        (CollisionWorld world, DoorStates states) = Doorway();
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0, world);

        List<CharacterState> ticks = ScriptedClient.Deliver(movement, Report, ScriptedClient.InOrder(Start + 3, Last), frame =>
        {
            double now = frame * PawnBlackboard.TickSeconds;
            Assert.True(frame != Pressed || states.Press(0, now));
            states.Advance(now);
        });

        Assert.False(states.IsOpen(0));
        Assert.All(ticks.Index(), tick =>
        {
            Vector3D reported = Report(Start + (uint)tick.Index + 2).Position;
            Assert.InRange(tick.Item.Position.X, reported.X - 6, reported.X + 6);
            Assert.InRange(tick.Item.Position.Y, -6, 6);
            Assert.InRange(tick.Item.Position.Z, -1, 6);
        });

        // Clear of the leaf nothing is left of it.
        Assert.InRange(ticks[^1].Position.X, 500, 540);
        Assert.InRange(movement.Reseeds, 1, (int)(Last - Pressed));
        return;

        // It stands in the doorway and then walks through the leaf at 200 cm/s, as fast as it walks with half the stick.
        static ScriptedFrame Report(uint frame) => frame <= Leaves
            ? new ScriptedFrame(default)
            : new ScriptedFrame(new Vector3D((frame - Leaves) * 200 * PawnBlackboard.TickSeconds, 0, 0), Forward: 60);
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
