using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The map's lifts and moving platforms and their switches as one player sees them while the client has their level,
/// and the player's use of a switch. Mirrors <see cref="PlayerBridges"/> so it can be registered in
/// <see cref="PlayerFamilies"/> once raid channel allocation is wired up.
/// </summary>
internal sealed class PlayerLifts : ITimedFamily, IHeldDevices<int>
{
    private readonly LiftStates? _states;
    private readonly LiftCatalog? _catalog;
    private PlacedDeviceChannels<LiftState> _lifts;
    private PlacedDeviceChannels<LiftSwitchState> _switches;
    private DeviceHold<int> _hold = new();

    /// <summary>Creates the lifts of a connection that has none of them yet.</summary>
    /// <param name="lifts">The channels of the lifts; none in a raid without any.</param>
    /// <param name="switches">The channels of their switches.</param>
    /// <param name="states">The raid's lift state, or null in a raid without lifts.</param>
    /// <param name="catalog">How clients get the lifts and switches, or null on a map without lifts.</param>
    public PlayerLifts(ChannelRange lifts, ChannelRange switches, LiftStates? states = null, LiftCatalog? catalog = null)
    {
        _states = states;
        _catalog = catalog;
        _lifts = new PlacedDeviceChannels<LiftState>(lifts);
        _switches = new PlacedDeviceChannels<LiftSwitchState>(switches);
    }

    /// <summary>Lifts whose state this client has.</summary>
    public int Ready => _lifts.Ready;

    /// <summary>Switches whose state this client has.</summary>
    public int Switches => _switches.Ready;

    /// <summary>Switches this player pressed.</summary>
    public int Pressed { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerLifts copy = (PlayerLifts)MemberwiseClone();
        copy._lifts = _lifts.Copy();
        copy._switches = _switches.Copy();
        copy._hold = _hold.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _lifts.Failed(channel) || _switches.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (_states is null || _catalog?.Switches is not { } catalog || catalog.Find(request.Target) is not { } switchIndex)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && Usable(player, request.Target))
        {
            _hold.Start(player, this, switchIndex, request, now);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && !_hold.Running && _states is { } lifts && _catalog?.Switches is { } catalog
        && catalog.Find(target) is { } switchIndex && _switches.Has(switchIndex) && lifts.Switch(switchIndex).Interaction == CurrentInteractionState.Idle;

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target) =>
        _states is { } lifts && _catalog?.Switches is { } catalog && catalog.Find(target) is { } switchIndex
            ? PromptReach.Of(lifts.Devices.Switches[switchIndex].Switch.InteractionLocation, InteractionMovementParameters.StationaryPromptDistance)
            : null;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => _states is not null && _catalog?.Switches.Find(target) is not null;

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

    BunkerInteraction IHeldDevices<int>.Interaction(IPlayerChannelsContext player, int device) => _states!.Devices.Switches[device].Switch.Interaction;

    bool IHeldDevices<int>.TryHold(IPlayerChannelsContext player, int device, double world) => _states!.Hold(device, player.Member.Id, world);

    bool IHeldDevices<int>.Holds(IPlayerChannelsContext player, int device) => _states!.Switch(device).Hold?.Player == player.Member.Id;

    void IHeldDevices<int>.LetGo(IPlayerChannelsContext player) => _states!.Release(player.Member.Id);

    bool IHeldDevices<int>.Ended(IPlayerChannelsContext player, int device, uint frame)
    {
        if (!_states!.Switch(device).Engaged)
        {
            return false;
        }

        Pressed++;
        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (_states is not { } lifts || _catalog is not { } catalog)
        {
            return;
        }

        for (int lift = 0; lift < lifts.Devices.Lifts.Length; lift++)
        {
            int group = lifts.Devices.Lifts[lift].Group;
            _lifts.Service(sender, catalog, lift, lifts.Get(group), lifts.Present(group) && player.LevelVisible(catalog.Cell(lift)));
        }

        for (int switchIndex = 0; switchIndex < lifts.Devices.Switches.Length; switchIndex++)
        {
            _switches.Service(
                sender,
                catalog.Switches,
                switchIndex,
                lifts.Switch(switchIndex),
                lifts.Present(lifts.Devices.Switches[switchIndex].Group) && player.LevelVisible(catalog.Switches.Cell(switchIndex)));
        }
    }
}
