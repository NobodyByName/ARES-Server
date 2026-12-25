using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The other players' downed characters as one player finishes them: a press on a downed character's knockout
/// interaction (usable by anyone outside that character's squad) starts a hold of
/// <see cref="PlayerDownedDefaults.KnockoutHoldDuration"/>, which the client runs itself while the server times it. Other
/// players see the hold as the character's interaction (the knockout animation) and the downed character's knockout as
/// ongoing. Moving, taking damage, going out of reach or going down stops the hold, as does the downed character dying
/// or getting up otherwise; once it completes, the downed character dies, killed by this player, and its body can be
/// looted. The revive interaction is for squadmates; squads cannot revive yet, so a press on it is refused.
/// </summary>
internal sealed class PlayerKnockouts : ITimedFamily
{
    // The player's press on a downed character's knockout waiting for its start (the downed player and the input frame
    // of the press), and the knockout this player holds: the downed player, their knockout interaction, the newest input
    // frame checked for movement and the end of this player's hit log when the hold started.
    private (long Victim, uint Frame)? _press;
    private (long Victim, ulong Interaction, uint Checked, long Hits)? _hold;

    /// <summary>Knockouts this player completed.</summary>
    public int Completed { get; private set; }

    /// <summary>Knockouts this player started that stopped before completing.</summary>
    public int Interrupted { get; private set; }

    /// <summary>Presses on downed characters' knockout or revive interactions refused (squadmate, taken, out of reach, revive).</summary>
    public int Refused { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy() => (PlayerKnockouts)MemberwiseClone();

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => false;

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (DownedOf(player, request.Target) is not { } downed)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || _hold?.Victim == downed.Victim.Id)
        {
            return true;
        }

        if (request.Target == downed.Interactions.Knockout && _hold is null && MayKnockOut(player, downed.Victim))
        {
            _press = (downed.Victim.Id, request.Frame);
            // The hold immobilizes the character, which blocks reloading from the press.
            player.Member.Weapons.InteractionBlocksReload(request.Frame);
        }
        else
        {
            Refused++;
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        DownedOf(player, target) is { } downed && target == downed.Interactions.Knockout
        && (_hold?.Victim == downed.Victim.Id || (_hold is null && MayKnockOut(player, downed.Victim)));

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => DownedOf(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold is not null;

    /// <inheritdoc />
    /// <remarks>
    /// The client was given the knockout interaction of its own character or of another player's character it has, once that
    /// character went down.
    /// </remarks>
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target)
    {
        RaidWorld raid = player.Raid;
        foreach (RaidPlayer other in raid.Players)
        {
            if (other.Vitals.Status != PlayerStateStatus.Alive && raid.State.FindPlayer(other.Id) is { } actors
                && (other.Id == player.Member.Id || player.Mapped(actors.Pawn)) && raid.State.DownedInteractionsOf(actors).Knockout == target)
            {
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (_press is null && _hold is null)
        {
            return;
        }

        player.ExportInteractor(sender);
        if (_press is { } press)
        {
            _press = null;
            Start(player, press.Victim, press.Frame, now);
        }

        if (_hold is not { } hold)
        {
            return;
        }

        RaidWorld raid = player.Raid;
        RaidPlayer? victim = raid.Player(hold.Victim);
        if (victim?.Vitals.Knockout is not { } knockout || knockout.Attacker != player.Member.Id)
        {
            // The downed character died or got up otherwise, or left the raid.
            Stop(player, sender, victim, true);
        }
        else if (player.Member.Hits.End > hold.Hits || player.Member.Vitals.Status != PlayerStateStatus.Alive || !InReach(player, victim))
        {
            Stop(player, sender, victim, true);
        }
        else if (player.MovedSince(hold.Checked))
        {
            // Movement input stops the hold on the client's side already.
            Stop(player, sender, victim, false);
        }
        else if (raid.WorldSeconds(now) >= knockout.CompletesAt && player.InteractorExported)
        {
            Complete(player, sender, victim, hold.Interaction, now);
        }
        else
        {
            _hold = hold with { Checked = Math.Max(hold.Checked, player.InputFrame ?? hold.Checked) };
        }
    }

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => LetGo(player);

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => LetGo(player);

    // The knockout the player holds stops, and the downed character stays downed.
    private InterruptionOutcome LetGo(IPlayerChannelsContext player)
    {
        _press = null;
        if (_hold is not { } hold)
        {
            return InterruptionOutcome.Nothing;
        }

        _hold = null;
        Interrupted++;
        player.Raid.Player(hold.Victim)?.Vitals.InterruptKnockout(player.Member.Id);
        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        return InterruptionOutcome.Failed;
    }

    // Starts the knockout pressed when the downed character may still be knocked out by this player: the character shows
    // it ongoing, and other players see this player's knockout animation, lined up with the downed character.
    private void Start(IPlayerChannelsContext player, long victimId, uint frame, double now)
    {
        RaidWorld raid = player.Raid;
        if (raid.Player(victimId) is not { } victim || raid.State.FindPlayer(victimId) is not { } actors || !MayKnockOut(player, victim)
            || !victim.Vitals.StartKnockout(player.Member.Id))
        {
            Refused++;
            return;
        }

        ulong interaction = raid.State.DownedInteractionsOf(actors).Knockout;
        _hold = (victimId, interaction, frame, player.Member.Hits.End);
        double started = raid.WorldSeconds(now);
        PawnMotion? lying = victim.Motion?.Motion;
        InteractNodeSource? node = InteractNodeSource.Of(raid.GameData.Data, raid.GameData.Data.Names.KnockoutAnimation.Path, lying?.Position, lying?.Yaw ?? 0, 0,
            PlayerDownedDefaults.KnockoutHoldDuration, restages: false);
        player.ShowInteraction(new PawnInteraction(interaction, LastInteractionEvent.AlignmentStarted, started, started, started, 0, Immobilizes: true), null, node);
    }

    // The hold stops before completing: the downed character stays downed and its knockout is idle again; when the server
    // stopped it, the client is told its interaction ended unsuccessfully.
    private void Stop(IPlayerChannelsContext player, ReliableSender sender, RaidPlayer? victim, bool tellClient)
    {
        ulong interaction = _hold!.Value.Interaction;
        _hold = null;
        Interrupted++;
        victim?.Vitals.InterruptKnockout(player.Member.Id);
        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        if (tellClient && player.InteractorExported)
        {
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, player.Raid.State.InteractorCall(player.Player,
                FunctionNames.ClientEndInteractionUnsuccessfullyImplementation, interaction, DownedProtocol.InteractionClass).Write));
        }
    }

    // The hold completed: the downed character dies, killed by this player; this player's interaction ends successfully and
    // no pawn frame goes out until its ending has played.
    private void Complete(IPlayerChannelsContext player, ReliableSender sender, RaidPlayer victim, ulong interaction, double now)
    {
        _hold = null;
        if (!victim.Vitals.CompleteKnockout(player.Member.Id))
        {
            Interrupted++;
            player.ShownInteractionEvent(LastInteractionEvent.Failed);
            return;
        }

        Completed++;
        player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, player.Raid.State.InteractorCall(player.Player,
            FunctionNames.ClientEndInteractionSuccessfullyImplementation, interaction, DownedProtocol.InteractionClass).Write));
        player.ExtendFrameHold(now + PlayerChannels.BreachEndingSeconds);
    }

    // Whether this player may knock out a downed character now: it is downed with nobody else knocking it out, it is not
    // in this player's squad (the knockout's access is for players outside the squad), the raid is not a ceasefire, and
    // this player is within reach.
    private static bool MayKnockOut(IPlayerChannelsContext player, RaidPlayer victim) =>
        !player.Raid.Ceasefire && victim.Vitals is { IsDbno: true, Knockout: null } && player.Raid.State.FindPlayer(victim.Id) is { } actors
        && actors.Squad != player.Player.Squad && InReach(player, victim);

    // Whether this player is within the knockout's prompt distance (with the server's leeway) of the downed character; a
    // position not known yet counts as within reach.
    private static bool InReach(IPlayerChannelsContext player, RaidPlayer victim)
    {
        if (player.InputPosition is not { } position || victim.Motion?.Motion.Position is not { } lying)
        {
            return true;
        }

        const double Reach = InteractionMovementParameters.StandardPromptDistance + InteractionMovementParameters.DistanceLeeway;
        return Distance(position, lying) <= Reach;
    }

    // The downed player whose knockout or revive interaction this is, with their interactions, when the client has their
    // character: another player's character that is downed, shown on this connection.
    private static (RaidPlayer Victim, DownedInteractions Interactions)? DownedOf(IPlayerChannelsContext player, ulong interaction)
    {
        RaidWorld raid = player.Raid;
        foreach (RaidPlayer other in raid.Players)
        {
            if (other.Id == player.Member.Id || !other.Vitals.IsDbno || raid.State.FindPlayer(other.Id) is not { } actors || !player.Mapped(actors.Pawn))
            {
                continue;
            }

            DownedInteractions interactions = raid.State.DownedInteractionsOf(actors);
            if (interactions.Knockout == interaction || interactions.Revive == interaction)
            {
                return (other, interactions);
            }
        }

        return null;
    }

    private static double Distance(Vector3D a, Vector3D b) =>
        Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)) + ((a.Z - b.Z) * (a.Z - b.Z)));
}
