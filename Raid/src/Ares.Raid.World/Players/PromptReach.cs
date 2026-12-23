using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Players;

/// <summary>From how far a player's press on an interaction counts.</summary>
/// <param name="Prompt">Where the interaction's prompt is, in world centimetres.</param>
/// <param name="Distance">The farthest the character's feet may be from it.</param>
internal readonly record struct PromptReach(Vector3D Prompt, double Distance)
{
    // The client itself starts an interaction only within the prompt distance and the leeway. The rest is for a prompt that is
    // not exactly where the server has it: the client may show it on the surface of its object, and a door's moves with the door.
    private const double Margin = 100;

    /// <summary>The reach of an interaction whose prompt shows within a distance.</summary>
    /// <param name="prompt">Where the prompt is.</param>
    /// <param name="promptDistance">The interaction's prompt distance.</param>
    /// <returns>The reach.</returns>
    public static PromptReach Of(Vector3D prompt, double promptDistance) =>
        new(prompt, promptDistance + InteractionMovementParameters.DistanceLeeway + Margin);

    /// <summary>How far a character is from the prompt.</summary>
    /// <param name="feet">Where its feet are.</param>
    /// <returns>The distance.</returns>
    public double From(Vector3D feet) => (Double3.From(feet) - Double3.From(Prompt)).Length();
}
