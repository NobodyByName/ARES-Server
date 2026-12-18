using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Structs.Tests.Game;

public sealed class GameplayTagCountDeltaTests
{
    private const int TagBits = 15;

    [Theory]
    [InlineData("01086c0300", 35, new int[0], new[] { 109 })]
    [InlineData("096c030000", 34, new[] { 109 }, new int[0])]
    [InlineData("81c40114a4142034013c007c009400a400cc00a401ac013c01bc01540174017c01100c03283904", 308,
        new[] { 56, 5250, 1026, 38, 7, 15, 18, 20, 25, 52, 53, 39, 55, 42, 46, 47 }, new[] { 97, 17298 })]
    public void A_change_codes_its_tags_by_network_index(string hex, long bits, int[] removed, int[] added)
    {
        GameplayTagCountDelta change = new([.. removed.Select(Tag)], [.. added.Select(Tag)]);
        BitWriter writer = new();
        change.Write(writer);

        Assert.Equal((hex, bits), (Convert.ToHexStringLower(writer.ToArray()), writer.Length));
        GameplayTagCountDelta read = GameplayTagCountDelta.Read(new BitReader(Convert.FromHexString(hex), bits), TagBits);
        Assert.Equal(change.Removed, read.Removed);
        Assert.Equal(change.Added, read.Added);
    }

    [Fact]
    public void Unknown_forms_are_refused()
    {
        Assert.Throws<InvalidPacketException>(() => GameplayTagCountDelta.Read(new BitReader([0x00], 8), TagBits));
        Assert.Throws<InvalidPacketException>(() => new GameplayTagCountDelta([.. Enumerable.Repeat(Tag(1), 128)], []).Write(new BitWriter()));
    }

    private static NetGameplayTag Tag(int index) => new((ushort)index, TagBits);
}
