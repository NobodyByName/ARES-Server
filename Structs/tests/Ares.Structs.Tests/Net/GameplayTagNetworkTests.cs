using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Structs.Tests.Net;

public sealed class GameplayTagNetworkTests
{
    [Fact]
    public void The_list_holds_each_tag_and_parent_once_sorted_by_name()
    {
        IReadOnlyList<string> order = GameplayTagNetwork.Order(["Ability.Emote", "Animation.Emote.Upperbody", "ability.Block.Jump", "Ability.Emote"], []);

        Assert.Equal(["Ability", "ability.Block", "ability.Block.Jump", "Ability.Emote", "Animation", "Animation.Emote", "Animation.Emote.Upperbody"], order);
    }

    [Fact]
    public void Names_compare_like_engine_names()
    {
        // Case is ignored, so an underscore sorts before letters.
        Assert.Equal(["Tag.Jacket_morph", "Tag.JacketHood", "Tag.Vest_Off", "Tag.VestOn"],
            GameplayTagNetwork.Order(["Tag.VestOn", "Tag.Vest_Off", "Tag.JacketHood", "Tag.Jacket_morph"], []).Skip(1));

        // A trailing number without a leading zero is compared after the text before it.
        Assert.Equal(["Tag.Layout", "Tag.Layout_9", "Tag.Layout_10", "Tag.Layout.Grid", "Tag.Layout01", "Tag.Layout1", "Tag.Layout_09"],
            GameplayTagNetwork.Order(["Tag.Layout1", "Tag.Layout_10", "Tag.Layout_9", "Tag.Layout01", "Tag.Layout.Grid", "Tag.Layout", "Tag.Layout_09"], []).Skip(1));
        Assert.True(GameplayTagNetwork.CompareNames("Quest.Objective1_2", "Quest.Objective1.Done") < 0);
        Assert.Equal(0, GameplayTagNetwork.CompareNames("Status.Exhausted", "status.exhausted"));
    }

    [Fact]
    public void Empty_segments_make_no_tag()
    {
        Assert.Equal(["A", "A..B", "C"], GameplayTagNetwork.Order(["A..B", "C."], []));
    }

    [Fact]
    public void Commonly_replicated_tags_are_swapped_to_the_front()
    {
        IReadOnlyList<string> order = GameplayTagNetwork.Order(["A", "B", "C", "D"], ["c", "Missing", "A"]);

        Assert.Equal(["C", "A", "B", "D"], order);

        // Duplicate entries (including case variants) must not swap an already-placed tag back out.
        Assert.Equal(["C", "A", "B", "D"], GameplayTagNetwork.Order(["A", "B", "C", "D"], ["C", "c", "A"]));
    }

    [Fact]
    public void Index_bits_follow_the_tag_count()
    {
        Assert.Equal(15, GameplayTagNetIndex.BitsFor(19426));
        Assert.Equal(14, GameplayTagNetIndex.BitsFor(16383));
        Assert.Equal(15, GameplayTagNetIndex.BitsFor(16384));
        Assert.Equal(1, GameplayTagNetIndex.BitsFor(1));
        Assert.Equal(16, GameplayTagNetIndex.BitsFor(GameplayTagNetIndex.MaxTags));
        Assert.Throws<ArgumentOutOfRangeException>(() => GameplayTagNetIndex.BitsFor(0));
        Assert.Throws<ArgumentException>(() => GameplayTagNetwork.Order([], []));
    }

    [Fact]
    public void A_tag_round_trips_in_its_network_index_form()
    {
        BitWriter writer = new();
        new NetGameplayTag(109, 15).Write(writer);

        Assert.Equal((16L, "db00"), (writer.Length, Convert.ToHexStringLower(writer.ToArray())));
        Assert.Equal(new NetGameplayTag(109, 15), NetGameplayTag.Read(new BitReader(writer.ToArray(), writer.Length), 15));
    }
}
