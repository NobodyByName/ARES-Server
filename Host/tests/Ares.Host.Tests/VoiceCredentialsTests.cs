using Ares.Common.Logging;
using Ares.Host.Services.Voice;
using Ares.Structs.Backend.Voice;

namespace Ares.Host.Tests;

public sealed class VoiceCredentialsTests
{
    private static readonly VoiceChatCredentialsRequest s_party = new(null, Party: true, Proximity: false, Squad: false);

    private readonly VoiceTickets _tickets = new(TimeProvider.System);
    private readonly JsonEventLog _log = new(TextWriter.Null);

    [Fact]
    public void Party_members_share_their_partys_room_and_players_outside_a_party_get_their_own()
    {
        string first = Issue(1, "party-a");
        string second = Issue(2, "party-a");
        string alone = Issue(3, null);

        Assert.Equal(("party-vc-party-a", "party-vc-party-a"), (first, second));
        Assert.Equal("party-vc-3", alone);
    }

    private string Issue(long userId, string? partyId) =>
        VoiceCredentials.Issue("ws://voice", _tickets, userId, partyId, s_party, _log).Party!.RoomId;
}
