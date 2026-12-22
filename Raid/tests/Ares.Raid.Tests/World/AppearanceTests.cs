using Ares.Common.Game.Identity;
using Ares.Raid.Transport;
using Ares.Raid.World;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Control;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

public sealed class AppearanceTests
{
    private const string Skin = PropertyNames.SkinSelection;

    private static readonly DefaultAppearance s_defaults = CharacterDefaults.Appearance;

    [Fact]
    public void A_selection_of_any_length_is_sent_whole_with_one_handle_per_index()
    {
        PlayerAppearance look = Look(2000, 25);
        (WorldState state, WorldPlayer player) = World(look);

        StableSubobjectContent content = state.AppearanceContent(player, look);
        Dictionary<string, object?> values = Decode(content.Content);

        Assert.Equal(player.Appearance, content.Guid);
        Assert.Equal(s_defaults.RegistryHash, (ushort)values[$"{Skin}.{PropertyNames.RegistryHash}"]!);
        Assert.Equal(look.SkinIndices, ((object[])values[$"{Skin}.{PropertyNames.ChosenSkinNetIndices}"]!).Cast<ushort>());
        Assert.False((bool)values[PropertyNames.IsOnboardingCharacter]!);

        // Each further index adds one 8-bit element handle and its 16-bit value; past 127 the handles take 16 bits.
        Assert.Equal(24 * 9, Bits(25) - Bits(16));
        Assert.Equal((126 * 24) + 32, Bits(128) - Bits(1));
        return;

        long Bits(int count) => state.AppearanceContent(player, Look(0, count)).Content.PayloadBits;
    }

    [Fact]
    public void A_missing_or_unusable_selection_falls_back_to_the_default_look()
    {
        (WorldState state, WorldPlayer player) = World(null);
        long defaultBits = state.AppearanceContent(player, null).Content.PayloadBits;
        PlayerAppearance foreign = Look(0, 25) with { RegistryHash = (ushort)(s_defaults.RegistryHash + 1) };
        PlayerAppearance outside = Look(0, 25) with { SkinIndices = [.. Look(0, 24).SkinIndices, (ushort)s_defaults.RegistryCount] };

        foreach (PlayerAppearance? look in (PlayerAppearance?[])[null, foreign, outside])
        {
            StableSubobjectContent content = state.AppearanceContent(player, look);
            Dictionary<string, object?> values = Decode(content.Content);
            Assert.Equal(s_defaults.RegistryHash, (ushort)values[$"{Skin}.{PropertyNames.RegistryHash}"]!);
            Assert.Equal(s_defaults.SlotSelections, ((object[])values[$"{Skin}.{PropertyNames.ChosenSkinNetIndices}"]!).Cast<ushort>());
            Assert.Equal(defaultBits, content.Content.PayloadBits);
        }

        PlayerAppearance defaults = new(42, s_defaults.RegistryHash, [DefaultAppearance.DefaultSelection, 0, (ushort)(s_defaults.RegistryCount - 1)]);
        Assert.Equal(defaults.SkinIndices,
            ((object[])Decode(state.AppearanceContent(player, defaults).Content)[$"{Skin}.{PropertyNames.ChosenSkinNetIndices}"]!).Cast<ushort>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Each_character_shows_its_own_players_appearance_whatever_the_join_order(bool hostStyled)
    {
        PlayerAppearance? hostLook = hostStyled ? Look(100, 25) : null;
        PlayerAppearance joinerLook = Look(400, 18, 43);
        ScriptedPlayer first = new(appearance: hostLook);
        ScriptedPlayer second = new(first, 43, appearance: joinerLook);
        first.Possess();
        second.Possess();
        (_, double at) = first.Settle(30, 101);
        (_, at) = second.Settle(30, at);
        for (int step = 0; step < 10; step++)
        {
            first.Service(at += 0.1);
            second.Service(at += 0.1);
        }

        Assert.True(Sent(first, first.Player, hostLook));
        Assert.True(Sent(first, second.Player, joinerLook));
        Assert.False(Sent(first, second.Player, hostLook));
        Assert.True(Sent(second, second.Player, joinerLook));
        Assert.True(Sent(second, first.Player, hostLook));
        Assert.False(Sent(second, first.Player, joinerLook));
    }

    [Fact]
    public void A_look_replaced_before_the_character_opens_is_the_one_it_opens_with()
    {
        PlayerAppearance look = Look(100, 25);
        PlayerAppearance changed = Look(300, 20);
        ScriptedPlayer player = new(appearance: look);
        Assert.True(player.Worlds.UpdateAppearance(player.Principal.MatchId, changed));
        player.Possess();
        (_, double at) = player.Settle(30, 101);
        for (int step = 0; step < 5; step++)
        {
            player.Service(at += 0.1);
        }

        Assert.True(Sent(player, player.Player, changed));
        Assert.False(Sent(player, player.Player, look));
        Assert.Equal(0, SkinSelections(player, player.Player, changed));
    }

    [Fact]
    public void A_look_replaced_after_the_character_opened_reaches_its_owner_and_the_players_who_see_it()
    {
        PlayerAppearance look = Look(100, 25);
        PlayerAppearance changed = Look(300, 20);
        ScriptedPlayer first = new(appearance: look);
        ScriptedPlayer second = new(first, 43);
        first.Possess();
        second.Possess();
        (_, double at) = first.Settle(30, 101);
        (_, at) = second.Settle(30, at);
        for (int step = 0; step < 10; step++)
        {
            first.Service(at += 0.1);
            second.Service(at += 0.1);
        }

        Assert.True(Sent(first, first.Player, look));
        Assert.True(Sent(second, first.Player, look));
        Assert.True(first.Worlds.UpdateAppearance(first.Principal.MatchId, changed));
        Assert.False(first.Worlds.UpdateAppearance(first.Principal.MatchId, changed with { UserId = 44 }));
        for (int step = 0; step < 5; step++)
        {
            first.Service(at += 0.1);
            second.Service(at += 0.1);
        }

        // One skin selection to each client that shows the character, and only the selection: the component's other
        // properties do not change.
        Assert.Equal(1, SkinSelections(first, first.Player, changed));
        Assert.Equal(1, SkinSelections(second, first.Player, changed));
        Assert.False(Sent(first, first.Player, changed));
        Assert.False(Sent(second, first.Player, changed));
        Dictionary<string, object?> values = Decode(first.Raid.State.SkinSelectionContent(first.Player, changed).Content);
        Assert.Equal(s_defaults.RegistryHash, (ushort)values[$"{Skin}.{PropertyNames.RegistryHash}"]!);
        Assert.Equal(changed.SkinIndices, ((object[])values[$"{Skin}.{PropertyNames.ChosenSkinNetIndices}"]!).Cast<ushort>());
        Assert.Equal([$"{Skin}.{PropertyNames.ChosenSkinNetIndices}", $"{Skin}.{PropertyNames.RegistryHash}"], values.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(changed, first.Member.Appearance);
    }

    private static PlayerAppearance Look(int first, int count, long user = 42) =>
        new(user, s_defaults.RegistryHash, [.. Enumerable.Range(first, count).Select(index => (ushort)index)]);

    private static (WorldState State, WorldPlayer Player) World(PlayerAppearance? look)
    {
        RaidWorlds worlds = new(TestGameData.Raid, () => 0, "Lighting.GreyMorning", () => 123456789);
        worlds.Prepare("match", [42], appearances: look is null ? null : [look]);
        WorldState state = worlds.Current!.State;
        return (state, state.PlayerFor(new SessionPrincipal(42, "match"), new UniqueNetId(5, "42", "", false, false), default));
    }

    private static Dictionary<string, object?> Decode(ActorContentBlock block) =>
        new PropertyCodec(new ValueCodec(GameReplication.Catalog, [], new Dictionary<ulong, string>()))
            .Decode(new PropertyLayout(GameReplication.Catalog, s_defaults.ComponentClass), block, swapActorRoles: false);

    // Whether the viewer's client got the shown player's character appearance with this look.
    private static bool Sent(ScriptedPlayer viewer, WorldPlayer shown, PlayerAppearance? look) =>
        Count(viewer, viewer.Raid.State.AppearanceContent(shown, look)) > 0;

    // How many skin selections with this look the viewer's client got for the shown player's character.
    private static int SkinSelections(ScriptedPlayer viewer, WorldPlayer shown, PlayerAppearance? look) =>
        Count(viewer, viewer.Raid.State.SkinSelectionContent(shown, look));

    private static int Count(ScriptedPlayer viewer, StableSubobjectContent content)
    {
        BitWriter writer = new();
        content.Write(writer);
        byte[] expected = writer.ToArray();
        return viewer.Sent.Count(bunch => !bunch.PackageExports && bunch.PayloadBits == writer.Length
            && bunch.Payload.AsSpan(0, expected.Length).SequenceEqual(expected));
    }
}
