using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The map's generators as one player sees them while the client has their level, and the player's use of one: they put the
/// object they carry into its drop box, or use its switch.
/// </summary>
internal sealed class PlayerPowerGenerators : ITimedFamily, IHeldDevices<(int Generator, GeneratorUse Use)>
{
    private PlacedDeviceChannels<PowerGeneratorState> _generators;
    private DeviceHold<(int Generator, GeneratorUse Use)> _hold = new();

    /// <summary>Creates the generators of a connection that has none of them yet.</summary>
    /// <param name="channels">The channels of the generators; none in a raid without any.</param>
    public PlayerPowerGenerators(ChannelRange channels) => _generators = new PlacedDeviceChannels<PowerGeneratorState>(channels);

    /// <summary>Generators whose state this client has.</summary>
    public int Ready => _generators.Ready;

    /// <summary>Drop boxes this player filled.</summary>
    public int Filled { get; private set; }

    /// <summary>Generators this player turned on.</summary>
    public int Started { get; private set; }

    /// <summary>Uses of a drop box refused because the player carried nothing it takes.</summary>
    public int EmptyHands { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerPowerGenerators copy = (PlayerPowerGenerators)MemberwiseClone();
        copy._generators = _generators.Copy();
        copy._hold = _hold.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _generators.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (player.Raid is not { Generators: not null, GeneratorCatalog: { } catalog } raid || catalog.Find(request.Target) is not { } found)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || !Usable(player, request.Target))
        {
            return true;
        }

        if (found.Use == GeneratorUse.Box && !raid.CarriesFor(player.Member.Id, found.Generator))
        {
            EmptyHands++;
        }
        else
        {
            _hold.Start(player, this, found, request, now);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && !_hold.Running && player.Raid is { Generators: { } generators, GeneratorCatalog: { } catalog }
        && catalog.Find(target) is { } found && _generators.Has(found.Generator) && generators.Get(found.Generator) is { Hold: null } state
        && state.Interaction(found.Use) == CurrentInteractionState.Idle;

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target) =>
        player.Raid is { Generators: { } generators, GeneratorCatalog: { } catalog } && catalog.Find(target) is { } found
            ? PromptReach.Of(generators.Design(found.Generator).Location(found.Use), InteractionMovementParameters.StationaryPromptDistance)
            : null;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => player.Raid is { Generators: not null, GeneratorCatalog: { } catalog } && catalog.Find(target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold.Running;

    /// <inheritdoc />
    public void FollowInput(IPlayerChannelsContext player, double now) => _hold.Follow(player, this, now);

    /// <inheritdoc />
    /// <remarks>A player who is stopped at the drop box keeps the object, as far as what stopped them lets them.</remarks>
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => _hold.LetGo(player, this);

    BunkerInteraction IHeldDevices<(int Generator, GeneratorUse Use)>.Interaction(IPlayerChannelsContext player, (int Generator, GeneratorUse Use) device) =>
        player.Raid.Generators!.Design(device.Generator).Interaction(device.Use);

    bool IHeldDevices<(int Generator, GeneratorUse Use)>.TryHold(IPlayerChannelsContext player, (int Generator, GeneratorUse Use) device, double world) =>
        player.Raid.Generators!.Hold(device.Generator, device.Use, player.Member.Id, world);

    bool IHeldDevices<(int Generator, GeneratorUse Use)>.Holds(IPlayerChannelsContext player, (int Generator, GeneratorUse Use) device) =>
        player.Raid.Generators!.Get(device.Generator).Hold?.Player == player.Member.Id;

    void IHeldDevices<(int Generator, GeneratorUse Use)>.LetGo(IPlayerChannelsContext player, (int Generator, GeneratorUse Use) device) =>
        player.Raid.Generators!.Release(player.Member.Id);

    // A drop box stays empty when the player held nothing for it any more.
    bool IHeldDevices<(int Generator, GeneratorUse Use)>.Ended(IPlayerChannelsContext player, (int Generator, GeneratorUse Use) device, uint frame)
    {
        if (player.Raid.Generators!.Get(device.Generator).Interaction(device.Use) != CurrentInteractionState.SuccessDisabled)
        {
            return false;
        }

        if (device.Use == GeneratorUse.Box)
        {
            Filled++;
        }
        else
        {
            Started++;
        }

        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Generators: { } generators, GeneratorCatalog: { } catalog })
        {
            return;
        }

        for (int generator = 0; generator < generators.Count; generator++)
        {
            _generators.Service(sender, catalog, generator, generators.Get(generator), generators.Present(generator) && player.LevelVisible(catalog.Cell(generator)));
        }
    }
}
