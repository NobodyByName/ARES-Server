namespace Ares.Structs.Game.World;

/// <summary>
/// The interactions a downed character may use. An interaction's availability check refuses a downed interactor unless the
/// interaction's description tags hold <c>Ability.Interact.DBNOInteractable</c>; the script classes add that tag in their
/// constructors, which no asset of the game stores. Of the interactions the server drives, the doors' open/close and
/// unlock buttons, the extraction points' call buttons and descend switches and both interactions of the raider hatches carry
/// it, and the Blueprints of the MultiProbe points add it to their console and to the interactions that get a player into a
/// pod; door breaching, the repair of extraction points, getting out of a MultiProbe pod, ladders, zip lines, loot
/// containers, pickups and bodies do not.
/// </summary>
public static class DownedInteractable
{
    private static readonly Dictionary<string, HashSet<string>> s_components =
        new KeyValuePair<string, HashSet<string>>[]
        {
            new(DoorClasses.ActorClass, [.. DoorClasses.InteractionComponents, DoorClasses.UnlockInteractionComponent]),
            new(HatchClasses.ActorClass, [HatchClasses.UnlockComponent, HatchClasses.ExtractionComponent]),
            new(MultiProbeClasses.PointClass, [MultiProbeClasses.SummonComponent]),
            new(MultiProbeClasses.CapsuleClass, [.. MultiProbeClasses.EnterComponents, .. MultiProbeClasses.ReenterComponents]),
        }
        .Concat(ExtractionClasses.All.DistinctBy(type => type.ActorClass).Select(type => new KeyValuePair<string, HashSet<string>>(type.ActorClass,
            [.. type.Buttons.Where(button => button.Role != ExtractionButtonRole.Repair).Select(button => button.Component)])))
        .ToDictionary(StringComparer.Ordinal);

    /// <summary>Whether a downed character may use an interaction component.</summary>
    /// <param name="actorClass">Class whose replication layout the interaction's actor uses (for example <see cref="DoorClasses.ActorClass"/>).</param>
    /// <param name="component">Name of the interaction component on the actor.</param>
    /// <returns>True when the component carries the downed-interactable tag.</returns>
    public static bool Allows(string actorClass, string component)
    {
        ArgumentNullException.ThrowIfNull(actorClass);
        ArgumentNullException.ThrowIfNull(component);
        return s_components.TryGetValue(actorClass, out HashSet<string>? components) && components.Contains(component);
    }
}
