using System.Collections.Immutable;
using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.World;

/// <summary>
/// An object a map places whose interactions only players on a quest may use. A client offers them to everyone until the server
/// limits them (<see cref="InteractionAccess.AllowedById"/>); from then on only to a character whose interactor lists them.
/// </summary>
/// <param name="Cell">Package of the level it is in.</param>
/// <param name="Actor">Name of its actor.</param>
/// <param name="Interactions">Those interactions, by component name.</param>
public sealed record QuestObject(string Cell, string Actor, ImmutableArray<QuestInteraction> Interactions);

/// <summary>An interaction only players on a quest may use.</summary>
/// <param name="Component">Name of its component.</param>
/// <param name="Quests">Asset names of what a use counts as (<c>UInteractQuestDataAsset</c>), for the quests that ask for it.</param>
public sealed record QuestInteraction(string Component, ImmutableArray<string> Quests);

/// <summary>The component that ties a placed object's interactions to quests (<c>UInteractQuestComponent</c>), and its assets.</summary>
public static class InteractQuestMembers
{
    /// <summary>Script path of the component's class.</summary>
    public const string ClassPath = "/Script/Angelscript.InteractQuestComponent";

    /// <summary><c>UQuestComponentBase.Quests</c>: the assets a use counts as.</summary>
    public const string Quests = "Quests";

    /// <summary><c>UInteractQuestComponent.TargetInteractions</c>: the interactions it is about, each a struct with a <see cref="Selector"/>.</summary>
    public const string TargetInteractions = "TargetInteractions";

    /// <summary>The component selection in <see cref="TargetInteractions"/>, which names a component by <see cref="HuskClasses.SelectedComponent"/>.</summary>
    public const string Selector = "Selector";

    /// <summary>
    /// <c>UInteractQuestDataAsset.bLimitInteractionToQuestHavers</c>: whether only players on the quest may use the
    /// interactions. False when an asset does not store it: a use then only counts for the quest, as a search of a container does.
    /// </summary>
    public const string LimitsToQuestHavers = "bLimitInteractionToQuestHavers";

    /// <summary>The interaction of an object whose component stores no <see cref="TargetInteractions"/>: its class sets this one.</summary>
    public const string DefaultInteraction = "InteractionComponent";

    /// <summary>Script name of the component's events, which some placed objects store listeners of.</summary>
    public const string EventName = "FInteractQuestEventSignature";

    /// <summary>How those listeners are stored.</summary>
    public static StructSchema Event { get; } = StructSchema.NativeStruct(EventName[1..], NativeLayout.MulticastDelegate);
}
