using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The power cores of the raid's Frigate and their relay as one player sees them, while their client has the ship's level, and
/// the player's breach of a shield: they hold it until its shell turns aside (<see cref="DeviceHold{TDevice}"/>). Devices are
/// shields, by index. How the shields look, the client learns from the round's own actor (<see cref="PlayerFrigate"/>).
/// </summary>
/// <param name="channels">The channels of the cores and the relay; none in a raid without the ship.</param>
internal sealed class PlayerFrigateCores(ChannelRange channels) : ITimedFamily, IHeldDevices<int>
{
    private PlacedDeviceChannels<FrigatePowerView> _devices = new(channels);
    private DeviceHold<int> _hold = new();

    /// <summary>Cores and relays this client has.</summary>
    public int Ready => _devices.Ready;

    /// <summary>Shields this player breached.</summary>
    public int Breached { get; private set; }

    /// <summary>Breaches this player broke off, or that something else ended.</summary>
    public int Cancelled => _hold.Cancelled;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold.Running;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerFrigateCores copy = (PlayerFrigateCores)MemberwiseClone();
        copy._devices = _devices.Copy();
        copy._hold = _hold.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _devices.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } shield)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && !player.InteractionRunning && Usable(player, request.Target))
        {
            _hold.Start(player, this, shield, request, now);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && Find(player, target) is { } shield && _devices.Has(player.Raid.FrigateCatalog!.Owner(shield))
        && player.Raid.Frigate!.Devices is { } devices && (devices.Breachable(shield) || devices.Holds(shield, player.Member.Id));

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } shield && player.Raid.Frigate!.Devices!.Breaches[shield] is { } place
            ? PromptReach.Of(place, InteractionMovementParameters.StationaryPromptDistance)
            : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) =>
        Find(player, target) is { } shield && _devices.Has(player.Raid.FrigateCatalog!.Owner(shield));

    /// <inheritdoc />
    public void FollowInput(IPlayerChannelsContext player, double now) => _hold.Follow(player, this, now);

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => _hold.LetGo(player, this);

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => _hold.LetGo(player, this);

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Frigate: { EntersAt: not null, Devices: { } devices } frigate, FrigateCatalog: { } catalog })
        {
            return;
        }

        bool present = player.LevelVisible(frigate.LevelPackage);
        for (int device = 0; device < catalog.Count; device++)
        {
            _devices.Service(sender, catalog, device, catalog.View(devices, device), present, player.PlacedLevelNames);
        }
    }

    /// <inheritdoc />
    BunkerInteraction IHeldDevices<int>.Interaction(IPlayerChannelsContext player, int device)
    {
        BunkerInteraction interaction = player.Raid.Frigate!.Devices!.Design.Shields[device].Breach!.Interaction;
        return interaction with { HoldSeconds = SkilledCharacter.BreachSeconds(player.Member.Skills, interaction.HoldSeconds) };
    }

    /// <inheritdoc />
    bool IHeldDevices<int>.DrawsTool() => true;

    /// <inheritdoc />
    bool IHeldDevices<int>.TryHold(IPlayerChannelsContext player, int device, double world) =>
        player.Raid.Frigate!.Devices!.TryBreach(device, player.Member.Id, ((IHeldDevices<int>)this).Interaction(player, device).EndsAt(world));

    /// <inheritdoc />
    bool IHeldDevices<int>.Holds(IPlayerChannelsContext player, int device) => player.Raid.Frigate!.Devices!.Holds(device, player.Member.Id);

    /// <inheritdoc />
    void IHeldDevices<int>.LetGo(IPlayerChannelsContext player) => player.Raid.Frigate!.Devices!.Release(player.Member.Id);

    /// <inheritdoc />
    /// <remarks>A shield that was destroyed before its shell gave way ends the breach without success.</remarks>
    bool IHeldDevices<int>.Ended(IPlayerChannelsContext player, int device, uint frame)
    {
        if (!player.Raid.Frigate!.Devices!.Shield(device).Breached)
        {
            return false;
        }

        Breached++;
        return true;
    }

    private static int? Find(IPlayerChannelsContext player, ulong interaction) =>
        player.Raid is { Frigate.Devices: not null, FrigateCatalog: { } catalog } ? catalog.FindBreach(interaction) : null;
}
