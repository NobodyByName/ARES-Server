using System.Text.Json;
using Ares.Structs.Backend.Identity;
using Ares.Structs.Backend.Profiles;
using Ares.Structs.Backend.Social;

namespace Ares.Host.Services.Social;

/// <summary>A party member's account, as the member's own requests present it.</summary>
/// <param name="UserId">The member's tenancy user id.</param>
/// <param name="Profile">The member's current profile.</param>
/// <param name="Notifications">The member's notification stream.</param>
public sealed record PartyIdentity(long UserId, EmbarkProfile Profile, NotificationStream Notifications);

/// <summary>Who is in a party, who leads it and who is ready for matchmaking.</summary>
/// <param name="PartyId">The party.</param>
/// <param name="Leader">The leader's tenancy user id.</param>
/// <param name="Members">The members, leader first.</param>
public sealed record PartyRoster(string PartyId, long Leader, IReadOnlyList<PartyRosterMember> Members);

/// <summary>One member of a <see cref="PartyRoster"/>.</summary>
/// <param name="UserId">The member's tenancy user id.</param>
/// <param name="Ready">Whether the member is ready for matchmaking.</param>
public sealed record PartyRosterMember(long UserId, bool Ready);

/// <summary>
/// One party in the <see cref="PartyDirectory"/>; guarded by the directory's lock. Each view is built for one viewer:
/// another member's platform session values are never part of it.
/// </summary>
internal sealed class PartyRecord(string id)
{
    private const string JoinSecret = "ares-host-only";

    public string Id { get; } = id;

    /// <summary>The members, leader first.</summary>
    public List<PartyMemberState> Members { get; } = [];

    public long Leader => Members[0].UserId;

    /// <summary>Pending invites: invited player to inviting member.</summary>
    public Dictionary<long, long> Invites { get; } = [];

    public Dictionary<string, JsonElement> Attributes { get; } = new(StringComparer.Ordinal);

    public string Privacy { get; set; } = PartyPrivacies.InviteOnly;

    public string InvitePermission { get; set; } = InvitePermissions.AnyMember;

    public PartyMemberState? Member(long userId) => Members.Find(member => member.UserId == userId);

    public PartyRoster Roster() => new(Id, Leader, [.. Members.Select(member => new PartyRosterMember(member.UserId, member.Ready))]);

    /// <summary>The party as <paramref name="viewer"/> sees it.</summary>
    public Party Snapshot(long viewer)
    {
        return new Party(
            Id,
            Leader,
            [.. Members.Select(member => new PartyMember(member.Profile))],
            Readiness(),
            MembersData(viewer),
            new Dictionary<string, JsonElement>(Attributes),
            JoinSecret,
            Privacy,
            InvitePermission);
    }

    /// <summary>The party, readiness and member data as <paramref name="viewer"/> sees them.</summary>
    public PartyStateResponse State(long viewer, int maxPartySize) => new(Snapshot(viewer), Readiness(), MembersData(viewer), maxPartySize);

    /// <summary>The party's arrangement as <paramref name="viewer"/> sees it.</summary>
    public PartyArrangeNotification Arrange(long viewer)
    {
        PartyMemberState leader = Members[0];
        return new PartyArrangeNotification(Id, Leader, [.. Members.Select(member => member.UserId)],
            [.. Members.Select(member => new PartyArrangeMemberData(ExternalProviders.SteamName, member.SessionFor(viewer), member.CrossplayEnabled, member.Profile,
                member.Language))],
            leader.Profile, Snapshot(viewer));
    }

    /// <summary>Queues <paramref name="payload"/> for every member.</summary>
    public void NotifyAll(PartyOutbox outbox, NotificationPayload payload) => NotifyAll(outbox, _ => payload);

    /// <summary>Queues the payload built for each member.</summary>
    public void NotifyAll(PartyOutbox outbox, Func<PartyMemberState, NotificationPayload> payload)
    {
        foreach (PartyMemberState member in Members)
        {
            outbox.Add(member.Notifications, payload(member));
        }
    }

    private PartyMemberReadiness[] Readiness() =>
        [.. Members.Where(member => member.ReadinessReported).Select(member => new PartyMemberReadiness(member.UserId, member.Ready))];

    private PartyMemberData[] MembersData(long viewer) =>
        [.. Members.Select(member => new PartyMemberData(member.UserId, member.Ready, member.CrossplayEnabled, ExternalProviders.SteamName, member.SessionFor(viewer),
            member.Language))];
}

/// <summary>One member's settings in a <see cref="PartyRecord"/>.</summary>
internal sealed class PartyMemberState(PartyIdentity identity)
{
    public long UserId { get; } = identity.UserId;

    public EmbarkProfile Profile { get; private set; } = identity.Profile;

    public NotificationStream Notifications { get; private set; } = identity.Notifications;

    public bool CrossplayEnabled { get; set; } = true;

    /// <summary>The member's own platform session id; only the member sees it.</summary>
    public string PlatformSessionId { get; set; } = "";

    public string Language { get; set; } = "en";

    public bool Ready { get; set; }

    /// <summary>Readiness is listed only after it was first set.</summary>
    public bool ReadinessReported { get; set; }

    /// <summary>The short profile other players see.</summary>
    public ShortProfile ShortProfile =>
        new(Profile.AccountId, Profile.TenancyUserId, Profile.DisplayName, Profile.ThirdPartyUserId, Profile.ThirdPartyLastSeenAccountName);

    /// <summary>The platform session id <paramref name="viewer"/> may see: the member's own, or none.</summary>
    public string SessionFor(long viewer) => viewer == UserId ? PlatformSessionId : "";

    /// <summary>Refreshes the profile and stream from the member's own request.</summary>
    public void Refresh(PartyIdentity identity)
    {
        Profile = identity.Profile;
        Notifications = identity.Notifications;
    }
}

/// <summary>A player joined or left a party.</summary>
/// <param name="Player">The player who joined or left.</param>
/// <param name="Members">The members of the party after the change.</param>
public sealed record PartyChange(long Player, IReadOnlyList<long> Members);

/// <summary>Notifications and membership changes decided under the directory lock and published after it is released.</summary>
internal sealed class PartyOutbox
{
    private readonly List<(NotificationStream Stream, NotificationPayload Payload)> _pending = [];
    private readonly List<PartyChange> _changes = [];

    public void Add(NotificationStream stream, NotificationPayload payload) => _pending.Add((stream, payload));

    public void Changed(long player, PartyRecord party) => _changes.Add(new PartyChange(player, [.. party.Members.Select(member => member.UserId)]));

    public void Publish(Action<PartyChange>? changed)
    {
        foreach ((NotificationStream stream, NotificationPayload payload) in _pending)
        {
            stream.Publish(payload);
        }

        foreach (PartyChange change in _changes)
        {
            changed?.Invoke(change);
        }
    }
}
