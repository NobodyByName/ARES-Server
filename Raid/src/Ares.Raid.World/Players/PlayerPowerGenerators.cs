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
internal sealed class PlayerPowerGenerators : ITimedFamily
{
    private PlacedDeviceChannels<PowerGeneratorState> _generators;
    private (int Generator, GeneratorUse Use, uint Frame)? _hold;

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
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _generators.Failed(channel);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        RaidWorld raid = player.Raid;
        if (raid.Generators is not { } generators || raid.GeneratorCatalog?.Find(request.Target) is not { } found)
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
            return true;
        }

        if (!generators.Hold(found.Generator, found.Use, player.Member.Id, raid.WorldSeconds(now)))
        {
            return true;
        }

        _hold = (found.Generator, found.Use, request.Frame);
        PlayerBunkerInteractions.Begin(player, request, generators.Design(found.Generator).Interaction(found.Use), now);
        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && _hold is null && player.Raid is { Generators: { } generators, GeneratorCatalog: { } catalog }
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
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold is not null;

    /// <inheritdoc />
    /// <remarks>Also ends the player's use once it succeeded. An interaction without a hold runs to its end, whether they move or not.</remarks>
    public void FollowInput(IPlayerChannelsContext player, double now)
    {
        if (_hold is not { } hold || player.Raid.Generators is not { } generators)
        {
            return;
        }

        BunkerInteraction interaction = generators.Design(hold.Generator).Interaction(hold.Use);
        if (generators.Get(hold.Generator).Hold?.Player != player.Member.Id)
        {
            if (End(generators, hold.Generator, hold.Use))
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
    /// <remarks>A player who is stopped at the drop box keeps the object, as far as what stopped them lets them.</remarks>
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => LetGo(player);

    // The player lets go of the box or the switch. It is usable again, unless their use had just succeeded: then it ends as such.
    private InterruptionOutcome LetGo(IPlayerChannelsContext player)
    {
        if (_hold is not { } hold || player.Raid.Generators is not { } generators)
        {
            return InterruptionOutcome.Nothing;
        }

        generators.Release(player.Member.Id);
        bool succeeded = End(generators, hold.Generator, hold.Use);
        player.ShownInteractionEvent(succeeded ? LastInteractionEvent.Succeeded : LastInteractionEvent.Failed);
        return succeeded ? InterruptionOutcome.Nothing : InterruptionOutcome.Failed;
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

    // Ends the player's use of a generator; whether it succeeded.
    private bool End(PowerGeneratorStates generators, int generator, GeneratorUse use)
    {
        _hold = null;
        if (generators.Get(generator).Interaction(use) != CurrentInteractionState.SuccessDisabled)
        {
            return false;
        }

        if (use == GeneratorUse.Box)
        {
            Filled++;
        }
        else
        {
            Started++;
        }

        return true;
    }
}
