using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>From how far a player's press on an interaction counts.</summary>
/// <param name="Prompt">Where the interaction's prompt is, in world centimetres.</param>
/// <param name="Distance">The farthest the character's feet may be from it.</param>
internal readonly record struct PromptReach(Vector3D Prompt, double Distance)
{
    // The client itself starts an interaction only within the prompt distance and the leeway. The rest is for a prompt that is
    // not exactly where the server has it: the client may show it on the surface of its object, and a door's moves with the door.
    private const double Margin = 100;

    // How late a client may see the place of something that falls, and its press still counts.
    private const double SeenLateSeconds = 0.5;

    /// <summary>The reach of an interaction whose prompt shows within a distance.</summary>
    /// <param name="prompt">Where the prompt is.</param>
    /// <param name="promptDistance">The interaction's prompt distance.</param>
    /// <returns>The reach.</returns>
    public static PromptReach Of(Vector3D prompt, double promptDistance) =>
        new(prompt, promptDistance + InteractionMovementParameters.DistanceLeeway + Margin);

    /// <summary>
    /// The reach of something loose that a player takes. The client sees it where it was a moment ago while it falls or rolls, so
    /// the reach grows with its speed. It measures from the middle of its character and not from the feet, which counts for
    /// something on a shelf.
    /// </summary>
    /// <param name="location">Where it is.</param>
    /// <param name="velocity">Its velocity, in cm/s; zero when it rests.</param>
    /// <param name="promptDistance">The prompt distance of its interaction.</param>
    /// <returns>The reach.</returns>
    public static PromptReach OfLoose(Vector3D location, Vector3D velocity, double promptDistance) =>
        Of(location, promptDistance + PlayerStartCapsule.Group.HalfHeight + (Double3.From(velocity).Length() * SeenLateSeconds));

    /// <summary>
    /// Whether a player is too far away to keep a container open. The client measures from the middle of its character and not
    /// from the feet, which counts for a container overhead.
    /// </summary>
    /// <param name="player">The player who has it open.</param>
    /// <param name="prompt">Where its prompt is.</param>
    /// <param name="distance">The farthest the character's middle may be from it.</param>
    /// <returns>True when the container closes.</returns>
    public static bool Leaves(IPlayerChannelsContext player, Vector3D prompt, double distance) =>
        player.InputPosition is { } feet
        && (Double3.From(feet) + new Double3(0, 0, PlayerStartCapsule.Group.HalfHeight) - Double3.From(prompt)).Length() > distance;

    /// <summary>How far a character is from the prompt.</summary>
    /// <param name="feet">Where its feet are.</param>
    /// <returns>The distance.</returns>
    public double From(Vector3D feet) => (Double3.From(feet) - Double3.From(Prompt)).Length();
}
