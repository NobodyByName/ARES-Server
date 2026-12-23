using System.Collections;
using System.Reflection;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The connections copy a player's channels for every packet and drop the copy when the packet is invalid, so a
/// collection the copy shares with the original would let a dropped packet change the committed state.
/// </summary>
public sealed class PlayerChannelsCopyTests
{
    // Collections only ever replaced as a whole, never changed in place, so a copy may share them.
    private static readonly string[] s_replacedWhole =
    [
        "_bindings",
        "_keys",
        "_inputAckKeys",
        "_abilityKeys",
        "_abilityDefaults",
        "_healingEffectDefaults",
        "_statusEffectDefaults",
        "_electrifiedEffects",
        "_grabbedEffects",
        "_loadEffects",
        "_shieldEffects",
        "_animationKeys",
        "_emoteKeys",
    ];

    // The pawn frames' collections, all replaced as a whole.
    private static readonly string[] s_pawnFramesReplacedWhole = ["_blackboardKeys", "_blackboardState", "_itemObjects", "_itemObjectClasses", "_exportedItemClasses",
        "_finishEffects", "_exportedEffects", "_containersSent", "<ContainersShown>k__BackingField"];

    // The families of world actors on a connection.
    private static readonly string[] s_families = ["_doors", "_ladders", "_loot", "_pickups", "_arcs", "_extraction", "_hatches", "_probes", "_observed"];

    [Fact]
    public void A_copy_shares_no_collection_the_channels_change_in_place()
    {
        ScriptedPlayer session = new();
        Vector3D at = session.Member.Spawn.Location;
        session.Possess();
        session.Settle(30, 100, at);
        PlayerChannels channels = session.Channels;

        PlayerChannels copy = (PlayerChannels)channels.Copy();

        FieldInfo[] collections =
        [
            .. typeof(PlayerChannels).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => field.FieldType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(field.FieldType)),
        ];
        Assert.All(s_replacedWhole, name => Assert.Contains(collections, field => field.Name == name));
        Assert.True(collections.Length > s_replacedWhole.Length);
        string[] shared =
        [
            .. collections
                .Where(field => !s_replacedWhole.Contains(field.Name))
                .Where(field => field.GetValue(channels) is { } value && ReferenceEquals(value, field.GetValue(copy)))
                .Select(field => field.Name),
        ];
        Assert.Empty(shared);

        // The world's own collections (bounded logs, actor channel pools) must copy what they hold as well.
        string[] sharedInside =
        [
            .. collections
                .Where(field => field.FieldType.Assembly == typeof(PlayerChannels).Assembly)
                .SelectMany(field => SharedCollections(field.GetValue(channels), field.GetValue(copy)).Select(inner => $"{field.Name}.{inner}")),
        ];
        Assert.Contains(collections, field => field.FieldType.Assembly == typeof(PlayerChannels).Assembly);
        Assert.Empty(sharedInside);

        // Each family of world actors (doors, ladders, pickups, ...) is copied, with everything it holds.
        FieldInfo[] families =
        [
            .. typeof(PlayerChannels).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => field.FieldType.GetInterface("Ares.Raid.World.Players.IPlayerFamily") is not null),
        ];
        Assert.All(s_families, name => Assert.Contains(families, field => field.Name == name));
        Assert.All(families, field => Assert.False(ReferenceEquals(field.GetValue(channels), field.GetValue(copy)), field.Name));
        string[] sharedInFamilies =
        [
            .. families.SelectMany(field => SharedCollections(field.GetValue(channels), field.GetValue(copy)).Select(inner => $"{field.Name}.{inner}")),
            .. families.SelectMany(field => FieldsOf(field.GetValue(channels))
                .Where(inner => inner.FieldType.Assembly == typeof(PlayerChannels).Assembly)
                .SelectMany(inner => SharedCollections(inner.GetValue(field.GetValue(channels)), inner.GetValue(field.GetValue(copy)))
                    .Select(nested => $"{field.Name}.{inner.Name}.{nested}"))),
        ];
        Assert.Empty(sharedInFamilies);

        // The pawn frames are copied, with their character simulation.
        object? frames = Field(channels, "_frames");
        object? framesCopy = Field(copy, "_frames");
        Assert.NotNull(frames);
        Assert.False(ReferenceEquals(frames, framesCopy));
        Assert.All(s_pawnFramesReplacedWhole, name => Assert.Contains(FieldsOf(frames), field => field.Name == name));
        Assert.All(SharedCollections(frames, framesCopy), name => Assert.Contains(name, s_pawnFramesReplacedWhole));
        Assert.NotNull(Simulation(frames));
        Assert.False(ReferenceEquals(Simulation(frames), Simulation(framesCopy)));

        // The crafting, salvaging and repair calls a packet brings are copied: a dropped packet must not leave one behind.
        object? fieldWork = Field(channels, "_fieldWork");
        Assert.NotNull(fieldWork);
        Assert.False(ReferenceEquals(fieldWork, Field(copy, "_fieldWork")));
        Assert.Empty(SharedCollections(fieldWork, Field(copy, "_fieldWork")));

        // The departure is copied: a dropped packet must not start or advance the end of the round.
        object? departure = Field(channels, "_departure");
        Assert.NotNull(departure);
        Assert.False(ReferenceEquals(departure, Field(copy, "_departure")));
        Assert.Empty(SharedCollections(departure, Field(copy, "_departure")));
    }

    // A type with a Copy of its own changes in place, so a field the channels' Copy leaves out would be shared.
    [Fact]
    public void A_copy_has_its_own_of_every_part_with_a_copy_method()
    {
        PlayerChannels channels = new ScriptedPlayer().Channels;
        PlayerChannels copy = (PlayerChannels)channels.Copy();

        FieldInfo[] copyable =
        [
            .. typeof(PlayerChannels).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => field.FieldType.IsClass && field.FieldType.GetMethod(nameof(PlayerChannels.Copy), Type.EmptyTypes) is not null),
        ];

        Assert.Contains(copyable, field => field.Name == "_input");
        Assert.Contains(copyable, field => field.Name == "_effects");
        Assert.All(copyable, field => Assert.False(ReferenceEquals(field.GetValue(channels), field.GetValue(copy)), field.Name));
    }

    private static object? Field(object? owner, string name) =>
        owner?.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(owner);

    // The pawn frames' character simulation.
    private static object? Simulation(object? frames) => frames?.GetType().GetProperty("Movement")?.GetValue(frames);

    private static IEnumerable<string> SharedCollections(object? original, object? copy) =>
        original is null || copy is null
            ? []
            : FieldsOf(original)
                .Where(field => field.GetValue(original) is { } value && ReferenceEquals(value, field.GetValue(copy)))
                .Select(field => field.Name);

    // The collections an object holds in its fields (strings aside).
    private static IEnumerable<FieldInfo> FieldsOf(object? value) =>
        value is null
            ? []
            : value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => field.FieldType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(field.FieldType));
}
