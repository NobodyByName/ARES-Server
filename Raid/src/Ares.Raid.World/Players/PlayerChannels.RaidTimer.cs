using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The announcements of the time left in the raid and of the elevators about to shut down, each made as the time players
/// see passes it, and the list of the times the elevators shut down.
/// </summary>
public sealed partial class PlayerChannels
{
    // The exports the announcements need, once queued: their component and the shutdown warnings' sound.
    private ReliableKey[]? _announcementsKeys;

    // The time left when this client was last serviced, null before the first time: a client that gets here late is not
    // told of the times already passed.
    private double? _timeLeftSeen;
    private StageTimeAnnouncement? _announcement;
    private ElevatorShutdown? _shutdownWarning;

    private ReliableKey? _shutdownTimesKey;
    private bool _shutdownTimesSent;

    // Announces the time left and warns of an elevator's shutdown once the time left passes them, the latest one if it
    // passed several at once. Dead players are told nothing.
    private void ServiceTimeAnnouncements(ReliableSender sender, double now)
    {
        double timeLeft = _raid.Timer.DisplayedTimeLeft(now);
        if (_timeLeftSeen is { } seen)
        {
            _announcement = StageTimeAnnouncements.All.LastOrDefault(announcement => announcement.TimeLeft < seen && announcement.TimeLeft >= timeLeft) ?? _announcement;
            _shutdownWarning = _raid.Shutdowns.Warning(seen, timeLeft) ?? _shutdownWarning;
        }

        _timeLeftSeen = timeLeft;
        if (_member.Vitals.IsDead)
        {
            (_announcement, _shutdownWarning) = (null, null);
        }

        if (_announcement is null && _shutdownWarning is null)
        {
            return;
        }

        _announcementsKeys ??=
        [
            sender.Queue(Bunches.Exports(_raid.State.AnnouncementsExports(_player), [_player.Announcements])),
            .. _raid.ShutdownSound == 0 ? (ReliableKey[])[] : [sender.Queue(Bunches.Exports(_raid.Imports.Exports, [_raid.ShutdownSound]))],
        ];
        if (Array.Exists(_announcementsKeys, sender.Pending))
        {
            return;
        }

        if (_announcement is { } time)
        {
            sender.Queue(Bunches.Actor(ChannelLayout.Controller, _raid.State.StageTimeAnnounced(_player, time).Write));
        }

        if (_shutdownWarning is { } shutdown)
        {
            sender.Queue(Bunches.Actor(ChannelLayout.Controller, _raid.State.ShutdownWarned(_player, shutdown, _raid.ShutdownSound).Write));
        }

        (_announcement, _shutdownWarning) = (null, null);
    }

    // Gives the client the times the elevators shut down, once it knows the elevators.
    private void ServiceShutdownTimes(ReliableSender sender)
    {
        if (_shutdownTimesSent || _raid.Shutdowns.All.Count == 0 || !_elevators.Delivered(_raid))
        {
            return;
        }

        _shutdownTimesKey ??= sender.Queue(Bunches.Exports(_raid.State.ShutdownTimesExports(), [_raid.State.ShutdownInfo]));
        if (sender.Pending(_shutdownTimesKey.Value))
        {
            return;
        }

        sender.Queue(Bunches.Actor(ChannelLayout.GameState, _raid.State.ShutdownTimes(_raid.Shutdowns.All).Write));
        _shutdownTimesSent = true;
    }

    /// <summary>Sets the time left in the raid. It acts on the raid, not on the player.</summary>
    /// <param name="seconds">Seconds left, as players see them.</param>
    /// <returns>Whether the raid can have that much time left; nothing changes when it cannot.</returns>
    public bool SetTimeLeft(double seconds) => _raid.Timer.SetDisplayedTimeLeft(_raid.Clock(), seconds);

    /// <summary>Most seconds the raid can have left, as players see them.</summary>
    public double LongestTimeLeft => _raid.Timer.Length - _raid.Timer.GracePeriod;
}
