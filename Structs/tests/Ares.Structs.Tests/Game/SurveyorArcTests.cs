using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class SurveyorArcTests
{
    private static readonly ArcBlackboard s_surveyor = SurveyorArc.Class.Blackboard;

    [Fact]
    public void Its_slots_hold_the_typed_variables()
    {
        Assert.Equal(Enumerable.Range(0, 8), s_surveyor.InitialState.Select(variable => variable.Slot));
        Assert.Equal(ArcDamageTable.LargeDescriptorId, Descriptor(s_surveyor.DamageSlot));
        Assert.Equal(ArcTurretAim.DescriptorId, Descriptor(s_surveyor.TurretAimSlot));
        Assert.Equal(ArcDebrisList.DescriptorId, Descriptor(s_surveyor.DebrisSlot));
        Assert.Equal(ArcAiState.DescriptorId, Descriptor(s_surveyor.AiStateSlot));
        Assert.Equal(ArcAnimations.DescriptorId, Descriptor(SurveyorArc.AnimationsSlot));
        Assert.Equal(ArcGroundTransform.DescriptorId, Descriptor(s_surveyor.TransformSlot));

        // Each variable starts where the one before it ends.
        Assert.All(s_surveyor.InitialState.Zip(s_surveyor.InitialState.Skip(1)), pair => Assert.Equal(pair.First.Position + pair.First.Size, pair.Second.Position));
        return;

        static int Descriptor(int slot) => Assert.Single(s_surveyor.InitialState, variable => variable.Slot == slot).DescriptorId;
    }

    [Fact]
    public void Its_three_sides_are_a_third_of_a_turn_apart()
    {
        IReadOnlyList<ArcSide> sides = SurveyorArc.Class.Animations!.Sides;
        Assert.Equal([SurveyorArc.FirstSideAnimation, SurveyorArc.SecondSideAnimation, SurveyorArc.ThirdSideAnimation], sides.Select(side => side.Animation));
        foreach ((ArcSide one, ArcSide other) in sides.Zip([.. sides.Skip(1), sides[0]]))
        {
            Assert.Equal(1, Dot(one.Up, one.Up), 5);
            Assert.Equal(-0.5, Dot(one.Up, other.Up), 5);
        }
    }

    [Fact]
    public void Its_armor_covers_the_ball_all_around()
    {
        // Two layers of six parts, three on each side of its middle, which hang from its underside when they are not turned.
        IReadOnlyList<ArcPiece> pieces = SurveyorArc.Class.Pieces;
        Assert.Equal(Enumerable.Range(1, 12), pieces.Select(piece => piece.PartId));
        foreach (ArcPiece[] half in pieces.Chunk(3))
        {
            Vector3D[] middles = [.. half.Select(piece => Turn(piece.Body!.Rotation, piece.Body.Center))];
            Assert.Equal(0, middles.Sum(middle => middle.X), 0);
            Assert.Equal(0, middles.Sum(middle => middle.Z), 0);
            Assert.Single(middles.Select(middle => Math.Sign(middle.Y)).Distinct());
        }

        Assert.Equal([-1, 1, -1, 1], pieces.Chunk(3).Select(half => Math.Sign(Turn(half[0].Body!.Rotation, half[0].Body!.Center).Y)));
        Assert.All(pieces, piece => Assert.False(piece.WithWreck));
    }

    private static double Dot(Vector3D a, Vector3D b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

    // A vector turned by a rotation.
    private static Vector3D Turn(Quaternion q, Vector3D v)
    {
        Vector3D t = new(2 * ((q.Y * v.Z) - (q.Z * v.Y)), 2 * ((q.Z * v.X) - (q.X * v.Z)), 2 * ((q.X * v.Y) - (q.Y * v.X)));
        return new Vector3D(
            v.X + (q.W * t.X) + ((q.Y * t.Z) - (q.Z * t.Y)),
            v.Y + (q.W * t.Y) + ((q.Z * t.X) - (q.X * t.Z)),
            v.Z + (q.W * t.Z) + ((q.X * t.Y) - (q.Y * t.X)));
    }
}
