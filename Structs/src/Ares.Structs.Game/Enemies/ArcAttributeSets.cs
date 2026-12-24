using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>The attribute sets ARCs' ability systems spawn.</summary>
public static class ArcAttributeSets
{
    /// <summary>Damage model attribute set of an ARC's first part set (a native class without replicated properties).</summary>
    public const string PartSet0 = "/Script/EmbarkConstructable.ConstructableDamageModelAttributeSet_PartSet0";

    /// <summary>Damage model attribute set of the parts that do not fit the first part set (a native class without replicated properties).</summary>
    public const string PartSet1 = "/Script/EmbarkConstructable.ConstructableDamageModelAttributeSet_PartSet1";

    /// <summary>Damage model attribute set of the parts that do not fit the first two part sets (a native class without replicated properties).</summary>
    public const string PartSet2 = "/Script/EmbarkConstructable.ConstructableDamageModelAttributeSet_PartSet2";

    /// <summary>The sets of an ARC whose parts fill three part sets, in the order they are created.</summary>
    public static IReadOnlyList<string> ThreePartSets { get; } =
    [
        PartSet0,
        PartSet1,
        PartSet2,
        ClassPaths.PioneerConstructableAttributeSet,
        ClassPaths.PioneerAttackerAttributeSet,
        ClassPaths.PioneerCharacterAttributeSet,
    ];

    /// <summary>The sets of an ARC whose parts fill two part sets, in the order they are created.</summary>
    public static IReadOnlyList<string> TwoPartSets { get; } =
    [
        PartSet0,
        PartSet1,
        ClassPaths.PioneerConstructableAttributeSet,
        ClassPaths.PioneerAttackerAttributeSet,
        ClassPaths.PioneerCharacterAttributeSet,
    ];

    /// <summary>The sets of an ARC whose parts fit one part set, in the order they are created.</summary>
    public static IReadOnlyList<string> OnePartSet { get; } =
    [
        PartSet0,
        ClassPaths.PioneerConstructableAttributeSet,
        ClassPaths.PioneerAttackerAttributeSet,
        ClassPaths.PioneerCharacterAttributeSet,
    ];
}
