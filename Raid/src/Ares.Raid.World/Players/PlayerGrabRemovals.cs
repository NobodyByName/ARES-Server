using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// Pulling ARCs off a character with the interact button: off the player's own or off another one in reach
/// (<see cref="GrabRemovalInteraction"/>). The client runs the hold itself while the raid times it; the character stands still
/// meanwhile, and neither its movement keys nor the bites stop it. Once the time is over all of them let go. An ARC that lets
/// go by itself, the held character going down and a stun or a push of the player end the hold before that.
/// </summary>
internal sealed class PlayerGrabRemovals : ITimedFamily
{
    // The press that waits for its start (the held player), and the hold (the held player and the interaction).
    private long? _press;
    private (long Held, ulong Interaction)? _hold;

    // The player's own character: the bunch that names its interaction, and what the client has of it.
    private ReliableKey? _naming;
    private GrabRemovalShown _shown = GrabRemovalShown.Disabled;

    /// <summary>How often this player pulled ARCs off someone.</summary>
    public int Completed { get; private set; }

    /// <summary>How often this player started to and stopped before they were off.</summary>
    public int Interrupted { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy() => (PlayerGrabRemovals)MemberwiseClone();

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => false;

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (HeldOf(player, request.Target) is not { } held)
        {
            return false;
        }

        if (repeated || _hold is not null || (request.Request & PendulumInput.PressRequest) == 0 || !MayPullOff(player, held))
        {
            return true;
        }

        _press = held.Id;
        // The hold immobilizes the character, which blocks reloading from the press.
        player.Member.Weapons.InteractionBlocksReload(request.Frame);
        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        HeldOf(player, target) is { } held && (_hold is { } hold ? hold.Held == held.Id : MayPullOff(player, held));

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => HeldOf(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold is not null;

    /// <inheritdoc />
    /// <remarks>
    /// The client was given the interaction with the links of another player's character, and that of its own one the first
    /// time an ARC held on to it.
    /// </remarks>
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => HeldOf(player, target) is not null;

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        ShowOwn(player, sender);
        if (_press is null && _hold is null)
        {
            return;
        }

        player.ExportInteractor(sender);
        if (_press is { } press)
        {
            _press = null;
            Start(player, press, now);
        }

        if (_hold is not { } hold)
        {
            return;
        }

        double world = player.Raid.WorldSeconds(now);
        RaidPlayer? held = player.Raid.Player(hold.Held);
        if (held?.Grabs.Removal is not { } removal || removal.By != player.Member.Id || !InReach(player, held))
        {
            _ = LetGo(player);
            if (player.InteractorExported)
            {
                Tell(player, sender, FunctionNames.ClientEndInteractionUnsuccessfullyImplementation, hold.Interaction);
            }
        }
        else if (player.InteractorExported && held.Grabs.CompleteRemoval(player.Member.Id, world))
        {
            _hold = null;
            Completed++;
            player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
            Tell(player, sender, FunctionNames.ClientEndInteractionSuccessfullyImplementation, hold.Interaction);
            player.ExtendFrameHold(now + PlayerChannels.BreachEndingSeconds);
        }
    }

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => LetGo(player);

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => _ = LetGo(player);

    // The client gets the name of its own character's interaction the first time an ARC holds on, and its state from then on.
    private void ShowOwn(IPlayerChannelsContext player, ReliableSender sender)
    {
        GrabRemovalShown wanted = GrabRemovalShown.Of(player.Member.Grabs);
        if (wanted == _shown || player.Phase != DeliveryPhase.Possessed)
        {
            return;
        }

        if (_naming is not { } naming)
        {
            (ObjectExports exports, ulong interaction) = player.Raid.State.GrabRemovalExports(player.Player);
            _naming = sender.Queue(Bunches.Exports(exports, [interaction]));
            return;
        }

        if (sender.Pending(naming))
        {
            return;
        }

        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, player.Raid.State.GrabRemovalContent(player.Player, wanted, _shown).Write));
        _shown = wanted;
    }

    private void Start(IPlayerChannelsContext player, long heldId, double now)
    {
        RaidWorld raid = player.Raid;
        double started = raid.WorldSeconds(now);
        if (raid.Player(heldId) is not { } held || raid.State.FindPlayer(heldId) is not { } actors || !MayPullOff(player, held)
            || !held.Grabs.StartRemoval(player.Member.Id, started))
        {
            return;
        }

        ulong interaction = raid.State.GrabRemovalOf(actors);
        _hold = (heldId, interaction);
        player.ShowInteraction(new PawnInteraction(interaction, LastInteractionEvent.AlignmentStarted, started, started, started, 0, Immobilizes: true), null);
    }

    // The hold stops; the ARCs hold on, if they still do.
    private InterruptionOutcome LetGo(IPlayerChannelsContext player)
    {
        _press = null;
        if (_hold is not { } hold)
        {
            return InterruptionOutcome.Nothing;
        }

        _hold = null;
        Interrupted++;
        player.Raid.Player(hold.Held)?.Grabs.StopRemoval(player.Member.Id);
        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        return InterruptionOutcome.Failed;
    }

    private static void Tell(IPlayerChannelsContext player, ReliableSender sender, string function, ulong interaction) =>
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn,
            player.Raid.State.InteractorCall(player.Player, function, interaction, GrabRemovalInteraction.InteractionClass).Write));

    // Whether the player may start to pull now: ARCs hold on, nobody else pulls, and the character is in reach.
    private static bool MayPullOff(IPlayerChannelsContext player, RaidPlayer held) =>
        player.Member.Vitals.Status == PlayerStateStatus.Alive && held.Grabs is { RemovalSeconds: not null, Removal: null } && InReach(player, held);

    // Whether the player is within the prompt distance (with the server's leeway) of the held character; a position not known
    // yet counts as in reach, like their own.
    private static bool InReach(IPlayerChannelsContext player, RaidPlayer held)
    {
        const double Reach = InteractionMovementParameters.StandardPromptDistance + InteractionMovementParameters.DistanceLeeway;
        return held.Id == player.Member.Id || player.InputPosition is not { } position || held.Motion?.Motion.Position is not { } there
            || Distance(position, there) <= Reach;
    }

    // The player whose character's interaction this is, when the client has that character.
    private static RaidPlayer? HeldOf(IPlayerChannelsContext player, ulong interaction)
    {
        RaidWorld raid = player.Raid;
        foreach (RaidPlayer other in raid.Players)
        {
            if (other.Grabs.EverHeld && raid.State.FindPlayer(other.Id) is { } actors && raid.State.GrabRemovalOf(actors) == interaction
                && (other.Id == player.Member.Id || player.Mapped(actors.Pawn)))
            {
                return other;
            }
        }

        return null;
    }

    private static double Distance(Vector3D a, Vector3D b) =>
        Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)) + ((a.Z - b.Z) * (a.Z - b.Z)));
}
