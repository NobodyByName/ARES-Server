using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The character's interaction that pulls the Ticks off it (<c>GrabRemovalInteraction</c>, a
/// <c>UStandardInteractionComponent</c>): off until a Tick holds on, then usable by anyone in reach, the held raider
/// included. The button is held, and the character stands still meanwhile; its movement keys do not stop it.
/// </summary>
public static class GrabRemovalInteraction
{
    /// <summary>The component's name in the character class.</summary>
    public const string Name = "GrabRemovalInteraction";

    /// <summary>The class whose replication layout it is written with.</summary>
    public const string InteractionClass = ClassPaths.StandardInteractionComponent;

    /// <summary><c>HoldDuration</c>: seconds the button is held to pull off one Tick.</summary>
    public const double HoldSeconds = 1;

    /// <summary><c>PerGrabAttachedDurationMultiplier</c>: the share of <see cref="HoldSeconds"/> that every further Tick adds.</summary>
    public const double FurtherTickShare = 0.5;

    /// <summary>
    /// Seconds the button is held. That the first Tick takes the plain hold duration and only the others add to it is not
    /// certain: the game's client is told the time and does not work it out.
    /// </summary>
    /// <param name="ticks">How many Ticks hold on to the character, at least one.</param>
    /// <returns>The seconds.</returns>
    public static double HoldSecondsFor(int ticks) => HoldSeconds * (1 + (FurtherTickShare * (Math.Max(ticks, 1) - 1)));
}
