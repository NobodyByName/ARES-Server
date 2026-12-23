using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

/// <summary>What names a destroyed ARC's containers to clients: its debris service's variable and its search sounds.</summary>
public sealed class ArcWreckContainerTests
{
    [Theory]
    [InlineData(29, 1)]
    [InlineData(30, 30)]
    [InlineData(31, 20)]
    [InlineData(32, 10)]
    public void The_debris_service_names_the_containers_and_the_parts_that_are_gone(int descriptor, int capacity)
    {
        Assert.True(ArcDebrisContainers.Describes(descriptor));
        Assert.Equal(capacity, ArcDebrisContainers.Capacity(descriptor));
        ArcDebrisContainers full = new([.. Enumerable.Range(0, capacity)], [.. Enumerable.Range(0, capacity).Select(part => new ArcDebrisContainer(1215 + part, part))]);
        foreach (ArcDebrisContainers state in (ArcDebrisContainers[])[ArcDebrisContainers.Empty, new ArcDebrisContainers([], [new ArcDebrisContainer(1188, 3)]), new ArcDebrisContainers([3], [new ArcDebrisContainer(1188, 3)]), full])
        {
            byte[] value = PendulumCodec.Default.Value(descriptor, state.Values(descriptor));
            ArcDebrisContainers read = ArcDebrisContainers.FromValue(descriptor, value);
            Assert.Equal(state.RemovedParts, read.RemovedParts);
            Assert.Equal(state.Containers, read.Containers);
        }

        Assert.Throws<ArgumentException>(() => (full with { RemovedParts = [.. Enumerable.Range(0, capacity + 1)] }).Values(descriptor));
    }

    [Fact]
    public void Every_arc_has_the_debris_service_s_variable() =>
        Assert.All(Arcs.All, arc => Assert.Single(arc.Blackboard.InitialState, variable => ArcDebrisContainers.Describes(variable.DescriptorId)));

    [Theory]
    [InlineData(ItemContainerSoundState.Opening, "127a020000000000c0ff3cc51a0000", 117)]
    [InlineData(ItemContainerSoundState.None, "5259000000000000f89fa758030000", 114)]
    public void A_search_sound_is_a_call_with_its_volume_and_the_searched_part(ItemContainerSoundState sound, string payload, long bits)
    {
        ActorContentBlock block = ArcItemContainer.SoundBlock(sound, 13716, 0);
        Assert.Equal((payload, bits, false), (Convert.ToHexStringLower(block.Payload), block.PayloadBits, block.HasRepLayout));
        Assert.Equal((sound, ComponentOrStyle.Style(13716), ArcItemContainer.FullVolume), ArcItemContainer.ReadSoundBlock(block));
        Assert.Equal((sound, ComponentOrStyle.Style(15974, 3), 0.5), ArcItemContainer.ReadSoundBlock(ArcItemContainer.SoundBlock(sound, 15974, 3, 0.5)));
    }
}
