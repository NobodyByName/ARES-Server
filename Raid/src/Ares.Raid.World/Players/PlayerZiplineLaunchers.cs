using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The map's zipline launchers as one player sees them while the client has their level, with the lines they shot out, and the
/// player's use of both: they activate a launcher, or ride its line. The client rides a line it presses on its own.
/// </summary>
internal sealed class PlayerZiplineLaunchers : ITimedFamily, IHeldDevices<int>
{
    private PlacedDeviceChannels<ZiplineLauncherState> _launchers;
    private SpawnedActorChannels<ZiplineLauncherState> _lines;
    private DeviceHold<int> _hold = new();

    /// <summary>Creates the launchers of a connection that has none of them yet.</summary>
    /// <param name="launchers">The channels of the launchers; none in a raid without any.</param>
    /// <param name="lines">The channels of their lines, as many.</param>
    public PlayerZiplineLaunchers(ChannelRange launchers, ChannelRange lines)
    {
        _launchers = new PlacedDeviceChannels<ZiplineLauncherState>(launchers);
        _lines = new SpawnedActorChannels<ZiplineLauncherState>(lines);
    }

    /// <summary>Launchers whose state this client has.</summary>
    public int Ready => _launchers.Ready;

    /// <summary>Lines this client has.</summary>
    public int Lines => _lines.Ready;

    /// <summary>Launchers this player activated.</summary>
    public int Activated { get; private set; }

    /// <summary>Attach presses on lines this client has.</summary>
    public int Attaches { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerZiplineLaunchers copy = (PlayerZiplineLaunchers)MemberwiseClone();
        copy._launchers = _launchers.Copy();
        copy._lines = _lines.Copy();
        copy._hold = _hold.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _launchers.Failed(channel) || _lines.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (player.Raid is not { Launchers: not null, LauncherCatalog: { } catalog })
        {
            return false;
        }

        bool pressed = !repeated && (request.Request & PendulumInput.PressRequest) != 0;
        if (catalog.Find(request.Target) is { } launcher)
        {
            if (pressed && Usable(player, request.Target))
            {
                _hold.Start(player, this, launcher, request, now);
            }

            return true;
        }

        if (catalog.Lines.Find(request.Target) is not { } line)
        {
            return false;
        }

        if (!pressed || !_lines.Has(line))
        {
            return true;
        }

        Attaches++;
        player.RideZipline(request.Frame, catalog.Lines.Line(line));
        return true;
    }

    /// <inheritdoc />
    /// <remarks>Only a launcher's own interaction, as with the lines the map places.</remarks>
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && !_hold.Running && player.Raid is { Launchers: { } launchers, LauncherCatalog: { } catalog }
        && catalog.Find(target) is { } launcher && _launchers.Has(launcher) && launchers.Get(launcher).Interaction == CurrentInteractionState.Idle;

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target) =>
        player.Raid is { Launchers: { } launchers, LauncherCatalog: { } catalog } && catalog.Find(target) is { } launcher
            ? PromptReach.Of(launchers.Design(launcher).Interaction, InteractionMovementParameters.StationaryPromptDistance)
            : null;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) =>
        player.Raid is { Launchers: not null, LauncherCatalog: { } catalog } && (catalog.Find(target) ?? catalog.Lines.Find(target)) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold.Running;

    /// <inheritdoc />
    public void FollowInput(IPlayerChannelsContext player, double now) => _hold.Follow(player, this, now);

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => _hold.LetGo(player, this);

    BunkerInteraction IHeldDevices<int>.Interaction(IPlayerChannelsContext player, int device) => player.Raid.Launchers!.Design(device).Activation;

    bool IHeldDevices<int>.TryHold(IPlayerChannelsContext player, int device, double world) => player.Raid.Launchers!.Hold(device, player.Member.Id, world);

    bool IHeldDevices<int>.Holds(IPlayerChannelsContext player, int device) => player.Raid.Launchers!.Get(device).Hold?.Player == player.Member.Id;

    void IHeldDevices<int>.LetGo(IPlayerChannelsContext player) => player.Raid.Launchers!.Release(player.Member.Id);

    bool IHeldDevices<int>.Ended(IPlayerChannelsContext player, int device, uint frame)
    {
        if (!player.Raid.Launchers!.Get(device).Activated)
        {
            return false;
        }

        Activated++;
        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Launchers: { } launchers, LauncherCatalog: { } catalog })
        {
            return;
        }

        for (int launcher = 0; launcher < launchers.Count; launcher++)
        {
            ZiplineLauncherState state = launchers.Get(launcher);
            _launchers.Service(sender, catalog, launcher, state, launchers.Present(launcher) && player.LevelVisible(catalog.Cell(launcher)));

            // The line hangs on its launcher, so a client that loses the launcher with its level loses the line too.
            _lines.Service(sender, catalog.Lines, launcher, state.Deployed && _launchers.Has(launcher) ? state : null);
        }
    }
}
