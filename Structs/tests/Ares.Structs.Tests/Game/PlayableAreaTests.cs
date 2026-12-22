using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class PlayableAreaTests
{
    private const ulong Area = 21;

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void A_registration_names_every_area(int count)
    {
        RpcCodec codec = Codec(new Dictionary<ulong, string> { [Area] = ClassPaths.PlayableAreaLimiter });
        object?[] areas = [.. Enumerable.Repeat<object?>(Area, count)];

        (string function, Dictionary<string, object?> decoded) = codec.ReadCall(ClassPaths.PlayableAreaAgentComponent, Registration(codec, areas), RpcDirection.Client);

        Assert.Equal(FunctionNames.ClientRegisterToPlayableAreas, function);
        IReadOnlyDictionary<string, object> members = Assert.IsType<IReadOnlyDictionary<string, object>>(decoded[PropertyNames.InPlayableAreas], exactMatch: false);
        Assert.Equal(areas, Assert.IsType<IReadOnlyList<object?>>(members[PropertyNames.Array], exactMatch: false));
    }

    [Fact]
    public void A_registration_takes_only_mapped_playable_areas()
    {
        Assert.Throws<InvalidPacketException>(() => Registration(Codec([]), [Area]));
        Assert.Throws<InvalidPacketException>(() => Registration(Codec(new Dictionary<ulong, string> { [Area] = ClassPaths.Actor }), [Area]));
    }

    private static RpcCodec Codec(Dictionary<ulong, string> objects) => new(new ValueCodec(GameReplication.Catalog, [], objects));

    private static ActorContentBlock Registration(RpcCodec codec, object?[] areas) =>
        codec.Call(ClassPaths.PlayableAreaAgentComponent, FunctionNames.ClientRegisterToPlayableAreas,
            new Dictionary<string, object?> { [PropertyNames.InPlayableAreas] = new Dictionary<string, object?> { [PropertyNames.Array] = areas } }, RpcDirection.Client);
}
