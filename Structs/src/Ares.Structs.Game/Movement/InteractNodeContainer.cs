namespace Ares.Structs.Game.Movement;

/// <summary>What an interaction animation plays for (<c>EInteractionAnimationType</c>).</summary>
public enum InteractionAnimationType : byte
{
    /// <summary><c>Attachment</c>: the way into the interaction.</summary>
    Attachment = 0,

    /// <summary><c>Loop</c>: played while the interaction runs, again each time it ends.</summary>
    Loop = 1,

    /// <summary><c>PreExit</c>: played a set time before the interaction's hold ends.</summary>
    PreExit = 2,

    /// <summary><c>Detachment</c>: the way out of an interaction that failed.</summary>
    Detachment = 3,

    /// <summary><c>DetachmentSuccess</c>: the way out of an interaction that succeeded.</summary>
    DetachmentSuccess = 4,
}

/// <summary>A condition on where an interaction is from the character (<c>EInteractionValidationType</c>).</summary>
public enum InteractionValidation : byte
{
    /// <summary><c>SideRight</c>: the character is in front of the interaction's alignment (its forward axis).</summary>
    SideRight = 0,

    /// <summary><c>SideLeft</c>: the character is not in front of it.</summary>
    SideLeft = 1,

    /// <summary><c>Above</c>: the interaction is above the character's origin.</summary>
    Above = 2,

    /// <summary><c>AboveChest</c>: the interaction is more than 40 above the character's origin.</summary>
    AboveChest = 3,

    /// <summary><c>Below</c>: the interaction is not above the character's origin.</summary>
    Below = 4,

    /// <summary><c>BelowCharacterKneeHeight</c>: the interaction is below the character's feet plus 35.</summary>
    BelowCharacterKneeHeight = 5,

    /// <summary><c>AboveHead</c>: the interaction is more than 60 above the character's origin.</summary>
    AboveHead = 6,
}

/// <summary>An animation of an interaction animation container (<c>FInteractionAnimation</c>), as the interact node plays it.</summary>
/// <param name="Type">What it plays for.</param>
/// <param name="Validations">Conditions that must all hold for it to be chosen.</param>
/// <param name="TimeThreshold">Seconds the interaction must have lasted for it to be chosen.</param>
/// <param name="Sequence">Name of its animation sequence, or empty for none.</param>
/// <param name="Length">The sequence's play length in seconds, or null when the sequence does not store it where it is read from.</param>
/// <param name="ExitWindow">
/// Animation seconds from which a branch tag of the sequence lets the character leave the node (its first window raising
/// transient state 3), or null for none.
/// </param>
public sealed record InteractNodeAnimation(
    InteractionAnimationType Type,
    IReadOnlyList<InteractionValidation> Validations,
    float TimeThreshold,
    string Sequence,
    float? Length,
    float? ExitWindow);

/// <summary>
/// An interaction animation container the character graph's interact node supports (<c>FPendulumSupportedInteractionList</c>).
/// The node makes one clip node per animation of every container, in list order, so a clip's id is
/// the first clip of the graph's <see cref="CharacterGraphClips.Interact"/> run plus the number of animations before it.
/// </summary>
/// <param name="Path">Object path of the container.</param>
/// <param name="Alignment">How the character lines up; only an aligned container (not <see cref="InteractionAlignment.None"/>) enters the node.</param>
/// <param name="Animations">Its animations, in list order.</param>
public sealed record InteractNodeContainer(string Path, InteractionAlignment Alignment, IReadOnlyList<InteractNodeAnimation> Animations);
