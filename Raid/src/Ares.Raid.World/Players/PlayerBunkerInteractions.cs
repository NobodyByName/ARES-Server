using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>What a player's character does while they use a device of the Hidden Bunker.</summary>
internal static class PlayerBunkerInteractions
{
    // An interaction that holds the character in place can be started from this far, with the server's leeway.
    private const double Reach = InteractionMovementParameters.StationaryPromptDistance + InteractionMovementParameters.DistanceLeeway;

    /// <summary>Whether the player is near enough to a device to use it; a position not known yet counts as near.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="interaction">Where the device's interactions are, in world centimetres.</param>
    /// <returns>False when the player is out of reach.</returns>
    public static bool InReach(IPlayerChannelsContext player, Vector3D interaction) =>
        player.InputPosition is not { } position || (Double3.From(position) - Double3.From(interaction)).Length() <= Reach;

    /// <summary>
    /// Starts an interaction of the character from its press. A press runs to its end by itself; a hold goes on until the
    /// device's channels end it.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="request">The press.</param>
    /// <param name="interaction">The interaction.</param>
    /// <param name="now">Raid clock.</param>
    public static void Begin(IPlayerChannelsContext player, InteractionRequest request, BunkerInteraction interaction, double now)
    {
        double at = player.Raid.WorldSeconds(now);
        bool press = interaction.Type == StandardInteractionType.Press;
        player.Member.Weapons.InteractionBlocksReload(request.Frame);
        player.ShowInteraction(new PawnInteraction(request.Target, LastInteractionEvent.AlignmentStarted, at, at, interaction.HoldStartsAt(at), 0, Immobilizes: true),
            press ? interaction.EndsAt(at) : null,
            InteractNodeSource.Of(player.Raid.GameData.Data, interaction.AnimationContainer, null, 0, interaction.AlignmentSeconds, press ? 0 : interaction.HoldSeconds, restages: false));
        if (press)
        {
            player.ExtendFrameHold(now + interaction.EndsAt(0) + PlayerChannels.BreachEndingSeconds);
        }
    }

    /// <summary>Ends the character's interaction once it succeeded; a press has ended by itself.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="interaction">The interaction.</param>
    /// <param name="now">Raid clock.</param>
    public static void Succeed(IPlayerChannelsContext player, BunkerInteraction interaction, double now)
    {
        if (interaction.Type == StandardInteractionType.Press)
        {
            return;
        }

        player.HoldFrames(now + PlayerChannels.BreachEndingSeconds);
        player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
    }
}
