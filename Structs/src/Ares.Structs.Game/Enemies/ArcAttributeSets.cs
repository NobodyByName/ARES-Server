using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>The attribute sets ARCs' ability systems spawn.</summary>
public static class ArcAttributeSets
{
    /// <summary>Damage model attribute set of an ARC's first part set (a native class without replicated properties).</summary>
    public const string PartSet0 = "/Script/EmbarkConstructable.ConstructableDamageModelAttributeSet_PartSet0";

    /// <summary>The sets of an ARC whose parts fit one part set, in the order they are created.</summary>
    public static IReadOnlyList<string> OnePartSet { get; } =
    [
        PartSet0,
        ClassPaths.PioneerConstructableAttributeSet,
        ClassPaths.PioneerAttackerAttributeSet,
        ClassPaths.PioneerCharacterAttributeSet,
    ];
}
