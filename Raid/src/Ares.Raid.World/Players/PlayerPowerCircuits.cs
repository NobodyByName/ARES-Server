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
internal sealed class PlayerPowerCircuits : ITimedFamily
{
    private PlacedDeviceChannels<PowerDevice> _devices;
    private (int Device, uint Frame)? _hold;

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
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _devices.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        RaidWorld raid = player.Raid;
        if (raid.Circuits is not { } circuits || raid.CircuitCatalog?.Find(request.Target) is not { } device)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || !Usable(player, request.Target))
        {
            return true;
        }

        if (!UnlockKeys.Carried(player.Member.Inventory, raid.CircuitCatalog.Keys(device)))
        {
            MissingItems++;
            return true;
        }

        if (!circuits.Hold(device, player.Member.Id, raid.WorldSeconds(now)))
        {
            return true;
        }

        _hold = (device, request.Frame);
        PlayerBunkerInteractions.Begin(player, request, circuits.Switch(device).Interaction, now);
        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && _hold is null && player.Raid is { Circuits: { } circuits, CircuitCatalog: { } catalog }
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
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold is not null;

    /// <inheritdoc />
    /// <remarks>Also ends the player's use of a switch once it succeeded. An interaction without a hold runs to its end, whether they move or not.</remarks>
    public void FollowInput(IPlayerChannelsContext player, double now)
    {
        if (_hold is not { } hold || player.Raid.Circuits is not { } circuits)
        {
            return;
        }

        BunkerInteraction interaction = circuits.Switch(hold.Device).Interaction;
        if (circuits.Get(hold.Device).Hold?.Player != player.Member.Id)
        {
            End(player, circuits, hold);
            if (circuits.Get(hold.Device).Engaged)
            {
                PlayerBunkerInteractions.Succeed(player, interaction, now);
            }
            else
            {
                player.ShownInteractionEvent(LastInteractionEvent.Failed);
            }
        }
        else if (interaction.HoldSeconds > 0 && player.MovedSince(hold.Frame))
        {
            LetGo(player);
        }
        else
        {
            _hold = hold with { Frame = Math.Max(hold.Frame, player.InputFrame ?? hold.Frame) };
        }
    }

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => LetGo(player);

    // The player lets go of the switch. It is usable again, unless it had just turned on: then the interaction ends as such.
    private InterruptionOutcome LetGo(IPlayerChannelsContext player)
    {
        if (_hold is not { } hold || player.Raid.Circuits is not { } circuits)
        {
            return InterruptionOutcome.Nothing;
        }

        circuits.Release(player.Member.Id);
        End(player, circuits, hold);
        bool stopped = !circuits.Get(hold.Device).Engaged;
        player.ShownInteractionEvent(stopped ? LastInteractionEvent.Failed : LastInteractionEvent.Succeeded);
        return stopped ? InterruptionOutcome.Failed : InterruptionOutcome.Nothing;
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

    // A switch that turned on has taken its items: the client learns it with the next pawn frame.
    private void End(IPlayerChannelsContext player, PowerCircuitStates circuits, (int Device, uint Frame) hold)
    {
        _hold = null;
        if (!circuits.Get(hold.Device).Engaged)
        {
            return;
        }

        Engaged++;
        player.InventoryChangedAt(hold.Frame);
    }
}
