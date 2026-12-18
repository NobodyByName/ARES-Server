using Ares.Host.Services.Identity;
using Ares.Structs.Backend.Social;

namespace Ares.Host.Services.Social;

/// <summary>
/// One player's view of the <see cref="PartyDirectory"/>. Each request holds the player's own gate around the directory
/// call, so party changes and the player's matchmaking transitions do not interleave; other players' actions change the
/// party under the directory lock alone.
/// </summary>
public sealed class PartyService(BackendGate gate, ProfileFactory profiles, NotificationStream notifications, PartyDirectory parties)
{
    /// <summary>The party leader. Caller holds the gate and checked that the player has a party.</summary>
    internal long LeaderLocked => parties.RosterOf(profiles.UserId)!.Leader;

    /// <summary>The player's party: its members, leader and readiness; null when the player has none.</summary>
    public PartyRoster? Roster => parties.RosterOf(profiles.UserId);

    /// <summary><c>POST /v1/shared/social/party/v2/create</c>.</summary>
    public async Task<ServiceReply> CreateAsync(CreatePartyRequest request)
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.Create(Self(), request);
    }

    /// <summary><c>GET /v1/shared/social/party/get</c>.</summary>
    public async Task<ServiceReply> GetAsync()
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return ServiceReply.Ok(parties.Get(Self()));
    }

    /// <summary><c>PATCH /v1/shared/social/party/v2/update-party-attributes</c>.</summary>
    public async Task<ServiceReply> UpdateAttributesAsync(UpdatePartyAttributesRequest request)
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.UpdateAttributes(Self(), request);
    }

    /// <summary><c>POST /v1/shared/social/party/v2/update-party-member-data</c>.</summary>
    public async Task<ServiceReply> UpdateMemberAsync(UpdatePartyMemberDataRequest request)
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.UpdateMember(Self(), request);
    }

    /// <summary><c>POST /v1/shared/social/party/update-party-data</c>.</summary>
    public async Task<ServiceReply> UpdatePartyDataAsync(UpdatePartyDataRequest request)
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.UpdatePartyData(Self(), request);
    }

    /// <summary><c>POST /v1/shared/social/party/set-ready-for-matchmaking</c>.</summary>
    public async Task<ServiceReply> SetReadyAsync(SetReadyForMatchmakingRequest request)
    {
        if (request.IsReady is not { } ready)
        {
            return ServiceReply.Error(400, "invalid_local_readiness");
        }

        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return SetReadyLocked(ready);
    }

    /// <summary><c>POST /v1/pioneer/inventory/party</c>.</summary>
    public async Task<ServiceReply> PublishInventoryChangedAsync()
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.PublishInventoryChanged(Self());
    }

    /// <summary>Sets readiness and notifies the party. Caller holds the gate.</summary>
    internal ServiceReply SetReadyLocked(bool ready) => parties.SetReady(Self(), ready);

    /// <summary>
    /// <c>POST /v1/shared/social/party/invite</c>. <paramref name="social"/> refuses unknown players and players either
    /// side blocks, and finds the invited player's stream.
    /// </summary>
    public async Task<ServiceReply> InviteAsync(InviteToPartyRequest request, SocialService social)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(social);
        if (SocialService.ParseId(request.TargetTenancyUserId) is not { } invitee)
        {
            return ServiceReply.Error(400, "invalid_local_player_id");
        }

        if (social.InviteRefusal(profiles.UserId, invitee) is { } refused)
        {
            return refused;
        }

        NotificationStream? inviteeNotifications = social.ConnectedNotifications(invitee);
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.Invite(Self(), invitee, inviteeNotifications);
    }

    /// <summary><c>POST /v1/shared/social/party/v2/join</c>.</summary>
    public async Task<ServiceReply> JoinAsync(JoinPartyRequest request)
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.Join(Self(), request);
    }

    /// <summary><c>POST /v1/shared/social/party/leave</c>.</summary>
    public async Task<ServiceReply> LeaveAsync()
    {
        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return ServiceReply.Ok(parties.Leave(Self()));
    }

    /// <summary><c>POST /v1/shared/social/party/kick</c>.</summary>
    public async Task<ServiceReply> KickAsync(KickFromPartyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (SocialService.ParseId(request.TargetTenancyUserId) is not { } kicked)
        {
            return ServiceReply.Error(400, "invalid_local_player_id");
        }

        using BackendGate.Releaser held = await gate.EnterAsync().ConfigureAwait(false);
        return parties.Kick(Self(), kicked);
    }

    private PartyIdentity Self() => new(profiles.UserId, profiles.Create(), notifications);
}
