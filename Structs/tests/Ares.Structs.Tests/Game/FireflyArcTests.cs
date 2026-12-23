using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class FireflyArcTests
{
    private const int TagBits = 15;

    [Fact]
    public void Its_name_finds_it_and_it_has_two_flame_patterns()
    {
        Assert.Same(FireflyArc.Class, Arcs.Find("firefly"));
        Assert.Equal([52, 100], Arcs.Firefly.Flamethrower!.Patterns.Select(pattern => pattern.Entry!.Levels[0]));
        Assert.Equal((6, 8), (Arcs.Firefly.Blackboard.TransformSlot, Arcs.Firefly.Blackboard.CombatRecordSlot));
    }

    [Fact]
    public void An_added_flame_cue_is_its_array_element_and_the_added_call()
    {
        SourcedGameplayCue cue = new(Tag(5065), [Tag(16172), Tag(16007), Tag(15994), Tag(16185), Tag(160)], new NetObjectReference(5707));
        ActorContentBlock block = ActiveGameplayCues.Added(cue, 5, 4, 3);
        Assert.Equal((513, "CA25C1020000000200000000000000010000000300000005264F0830000414597E0F7DF57C737E41012FB100F685C0C993040414597E0F7DF57C737E41012FB100"),
            (block.PayloadBits, Convert.ToHexString(block.Payload)));
    }

    [Fact]
    public void A_removed_flame_cue_is_its_id()
    {
        ActorContentBlock block = ActiveGameplayCues.Removed(6, 5, 3);
        Assert.Equal(184, block.PayloadBits);
        Assert.Equal("4A91400300008002000000010000000000000003000000", Convert.ToHexString(block.Payload));
    }

    private static NetGameplayTag Tag(ushort index) => new(index, TagBits);
}
