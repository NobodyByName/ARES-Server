using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The switches and relays of the map's power circuits as one player sees them while the client has their level, and the
/// player's use of a switch, which takes the items it asks for.
/// </summary>
internal sealed class PlayerPowerCircuits : ITimedFamily, IHeldDevices<int>
{
    private PlacedDeviceChannels<PowerDevice> _devices;
    private DeviceHold<int> _hold = new();

    /// <summary>Creates the devices of a connection that has none of them yet.</summary>
    /// <param name="channels">The channels of the devices; none in a raid without power circuits.</param>
    public PlayerPowerCircuits(ChannelRange channels) => _devices = new PlacedDeviceChannels<PowerDevice>(channels);

    /// <summary>Switches and relays whose state this client has.</summary>
    public int Ready => _devices.Ready;

    /// <summary>Switches this player turned on.</summary>
    public int Engaged { get; private set; }

    /// <summary>Uses of a switch refused because the player lacked an item it asks for.</summary>
    public int MissingItems { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerPowerCircuits copy = (PlayerPowerCircuits)MemberwiseClone();
        copy._devices = _devices.Copy();
        copy._hold = _hold.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _devices.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (player.Raid is not { Circuits: not null, CircuitCatalog: { } catalog } || catalog.Find(request.Target) is not { } device)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || !Usable(player, request.Target))
        {
            return true;
        }

        if (UnlockKeys.Carried(player.Member.Inventory, catalog.Keys(device)))
        {
            _hold.Start(player, this, device, request, now);
        }
        else
        {
            MissingItems++;
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && !_hold.Running && player.Raid is { Circuits: { } circuits, CircuitCatalog: { } catalog }
        && catalog.Find(target) is { } device && _devices.Has(device) && circuits.Get(device).Interaction == CurrentInteractionState.Idle;

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target) =>
        player.Raid is { Circuits: { } circuits, CircuitCatalog: { } catalog } && catalog.Find(target) is { } device
            ? PromptReach.Of(circuits.Switch(device).InteractionLocation, InteractionMovementParameters.StationaryPromptDistance)
            : null;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => player.Raid is { Circuits: not null, CircuitCatalog: { } catalog } && catalog.Find(target) is not null;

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

    BunkerInteraction IHeldDevices<int>.Interaction(IPlayerChannelsContext player, int device) => player.Raid.Circuits!.Switch(device).Interaction;

    bool IHeldDevices<int>.TryHold(IPlayerChannelsContext player, int device, double world) => player.Raid.Circuits!.Hold(device, player.Member.Id, world);

    bool IHeldDevices<int>.Holds(IPlayerChannelsContext player, int device) => player.Raid.Circuits!.Get(device).Hold?.Player == player.Member.Id;

    void IHeldDevices<int>.LetGo(IPlayerChannelsContext player, int device) => player.Raid.Circuits!.Release(player.Member.Id);

    // A switch that turned on has taken its items: the client learns it with the next pawn frame.
    bool IHeldDevices<int>.Ended(IPlayerChannelsContext player, int device, uint frame)
    {
        if (!player.Raid.Circuits!.Get(device).Engaged)
        {
            return false;
        }

        Engaged++;
        player.InventoryChangedAt(frame);
        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Circuits: { } circuits, CircuitCatalog: { } catalog })
        {
            return;
        }

        for (int device = 0; device < circuits.Count; device++)
        {
            _devices.Service(sender, catalog, device, circuits.Get(device), circuits.Present(device) && player.LevelVisible(catalog.Cell(device)));
        }
    }
}
