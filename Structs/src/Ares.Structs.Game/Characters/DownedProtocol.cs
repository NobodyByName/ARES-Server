using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// What replicates of a raider going down, being revived and dying: the life state enum, the character's knockout, revive
/// and loot interactions (default components of the character class, named by their member names) and the class layouts
/// they replicate with.
/// </summary>
public static class DownedProtocol
{
    /// <summary>
    /// The life state enum (<c>EPlayerStateStatus</c>, see <see cref="PlayerStateStatus"/>) as replication needs it: five
    /// values, so three bits on the wire.
    /// </summary>
    public static EnumDefinition PlayerStateStatusEnum { get; } = new(EnumPaths.EPlayerStateStatus, 5, ["Alive", "DBNO", "Crabbed", "Dead", "Defeated"]);

    /// <summary>The character's knockout interaction (<c>KnockoutInteraction</c>, a <c>UKnockoutInteractionComponent</c>).</summary>
    public const string KnockoutInteraction = "KnockoutInteraction";

    /// <summary>The character's revive interaction (<c>ReviveInteraction</c>, a <c>UStandardInteractionComponent</c>).</summary>
    public const string ReviveInteraction = "ReviveInteraction";

    /// <summary>The character's loot interaction, usable once the character is dead (<c>LootInteraction</c>, a <c>ULootInteractionComponent</c>).</summary>
    public const string LootInteraction = "LootInteraction";

    /// <summary>
    /// The class whose replication layout the knockout and revive interactions are written with. The knockout's own class
    /// derives from it and declares no replicated member before the inherited ones, so the members written here keep their
    /// handles.
    /// </summary>
    public const string InteractionClass = ClassPaths.StandardInteractionComponent;

    /// <summary>The class of the loot interaction.</summary>
    public const string LootInteractionClass = ClassPaths.LootInteractionComponent;
}
