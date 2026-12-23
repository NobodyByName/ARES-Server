using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class MultiProbeTests
{
    [Fact]
    public void The_classes_have_replication_schemas()
    {
        Assert.True(GameReplication.Catalog.IsA(MultiProbeClasses.PointClass, ClassPaths.Actor));
        Assert.True(GameReplication.Catalog.IsA(MultiProbeClasses.CapsuleClass, ClassPaths.Actor));
        Assert.Equal(MultiProbeClasses.Pods, MultiProbeClasses.EnterComponents.Length);
        Assert.Equal(MultiProbeClasses.Pods, MultiProbeClasses.AbortComponents.Length);
        Assert.Equal(MultiProbeClasses.Pods, MultiProbeClasses.ReenterComponents.Length);
        Assert.Equal(MultiProbeClasses.Pods, MultiProbeClasses.DoorAnimations.Length);
    }

    [Theory]
    [InlineData(0, -10, DialogueLocation.North)]
    [InlineData(10, -10, DialogueLocation.NorthEast)]
    [InlineData(10, 0, DialogueLocation.East)]
    [InlineData(10, 10, DialogueLocation.SouthEast)]
    [InlineData(0, 10, DialogueLocation.South)]
    [InlineData(-10, 10, DialogueLocation.SouthWest)]
    [InlineData(-10, 0, DialogueLocation.West)]
    [InlineData(-10, -10, DialogueLocation.NorthWest)]
    [InlineData(-1, -10, DialogueLocation.North)]
    [InlineData(0, 0, DialogueLocation.None)]
    public void The_compass_points_north_along_minus_y(double x, double y, DialogueLocation expected)
    {
        Assert.Equal(expected, Compass.Direction(new Vector3D(100, 200, 0), new Vector3D(100 + x, 200 + y, 500)));
    }

    [Fact]
    public void An_interaction_ends_after_its_alignment_and_its_hold()
    {
        MultiProbeInteraction enter = new(StandardInteractionType.Hold, 5, 0.5, null, null);

        Assert.Equal(10.5, enter.HoldStartsAt(10));
        Assert.Equal(15.5, enter.EndsAt(10));
    }

    [Fact]
    public void A_downed_character_may_call_the_capsule_and_get_into_a_pod_but_not_out()
    {
        Assert.True(DownedInteractable.Allows(MultiProbeClasses.PointClass, MultiProbeClasses.SummonComponent));
        Assert.All(MultiProbeClasses.EnterComponents, component => Assert.True(DownedInteractable.Allows(MultiProbeClasses.CapsuleClass, component)));
        Assert.All(MultiProbeClasses.ReenterComponents, component => Assert.True(DownedInteractable.Allows(MultiProbeClasses.CapsuleClass, component)));
        Assert.All(MultiProbeClasses.AbortComponents, component => Assert.False(DownedInteractable.Allows(MultiProbeClasses.CapsuleClass, component)));
    }
}
