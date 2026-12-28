using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked gameplay tag query extracted from a character expression slot asset.
/// </summary>
public sealed record CharacterExpressionBatchOneTagQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string AutoDescription);

/// <summary>
/// Verified cooked root item definition extracted from
/// <c>/Game/Pioneer/Items/CharacterExpressions/</c> in batch 1.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterExpressionBatchOneTreeRootDefinition(
    string PackagePath,
    string AssetName,
    string? CharacterExpressionWheelSlotAsset01,
    string? CharacterExpressionWheelSlotAsset02,
    string CharacterExpressionKnockoutAnimationSlotAsset,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked slot item definition (knockout animation slot or action slot) extracted from
/// <c>/Game/Pioneer/Items/CharacterExpressions/</c> in batch 1.
/// Unresolved import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterExpressionBatchOneSlotDefinition(
    string PackagePath,
    string AssetName,
    string SlotKind,
    string? DefaultItem,
    CharacterExpressionBatchOneTagQueryDefinition AllowedQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence data for a character expression asset extracted from
/// <c>/Game/Pioneer/Items/CharacterExpressions/</c> in batch 1.
/// </summary>
public sealed record CharacterExpressionBatchOnePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified character expression item definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 25 <c>complete</c> exports under
/// <c>/Game/Pioneer/Items/CharacterExpressions/</c> (1 root item, 1 knockout animation slot,
/// 13 action slots, and 10 persistence assets). Exact verbatim asset names—including the cooked
/// triple-<c>s</c> spelling <c>DA_CharacterExpresssion_KnockoutAnimationSlot_01</c> and
/// <c>DA_Persistence_CharacterExpresssion_KnockoutAnimationSlot_01</c>—are preserved. All unresolved
/// import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsCharacterExpressionsBatchOneCatalog
{
    /// <summary>The extracted <c>DA_CharacterExpression_TreeRootItem</c> definition in batch 1.</summary>
    public static ImmutableArray<CharacterExpressionBatchOneTreeRootDefinition> TreeRoots { get; } = [
        new CharacterExpressionBatchOneTreeRootDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/DA_CharacterExpression_TreeRootItem",
            AssetName: "DA_CharacterExpression_TreeRootItem",
            CharacterExpressionWheelSlotAsset01: null,
            CharacterExpressionWheelSlotAsset02: null,
            CharacterExpressionKnockoutAnimationSlotAsset: "/Game/Pioneer/Items/CharacterExpressions/KnockoutAnimationSlots/DA_CharacterExpresssion_KnockoutAnimationSlot_01.DA_CharacterExpresssion_KnockoutAnimationSlot_01",
            PersistenceDataAsset: null,
            Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 14 extracted character expression slot definitions (1 knockout animation slot and 13 action slots) in batch 1.</summary>
    public static ImmutableArray<CharacterExpressionBatchOneSlotDefinition> Slots { get; } = [
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/KnockoutAnimationSlots/DA_CharacterExpresssion_KnockoutAnimationSlot_01",
            AssetName: "DA_CharacterExpresssion_KnockoutAnimationSlot_01",
            SlotKind: "KnockoutAnimationSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.KnockoutAnimation"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.KnockoutAnimation )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.3.0", "CharacterExpression.ItemType.KnockoutAnimationSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_01",
            AssetName: "DA_CharacterExpression_ActionSlot_01",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_02",
            AssetName: "DA_CharacterExpression_ActionSlot_02",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_03",
            AssetName: "DA_CharacterExpression_ActionSlot_03",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_04",
            AssetName: "DA_CharacterExpression_ActionSlot_04",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_05",
            AssetName: "DA_CharacterExpression_ActionSlot_05",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_06",
            AssetName: "DA_CharacterExpression_ActionSlot_06",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_07",
            AssetName: "DA_CharacterExpression_ActionSlot_07",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_08",
            AssetName: "DA_CharacterExpression_ActionSlot_08",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["Online.Release.1.26", "CharacterExpression.ItemType.ActionSlot"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_Any",
            AssetName: "DA_CharacterExpression_ActionSlot_Any",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action"],
                QueryTokenStream: [0, 1, 1, 1, 0],
                AutoDescription: " ANY( CharacterExpression.ItemType.Action )"),
            PersistenceDataAsset: null,
            Tags: ["CharacterExpression.ItemType.ActionSlot", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_Emote_Confirm",
            AssetName: "DA_CharacterExpression_ActionSlot_Emote_Confirm",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.Confirm"],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( CharacterExpression.ItemType.Action.Emote,\n CharacterExpression.SlotEarmark.Emote.Confirm )"),
            PersistenceDataAsset: null,
            Tags: ["CharacterExpression.ItemType.ActionSlot", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_Emote_Decline",
            AssetName: "DA_CharacterExpression_ActionSlot_Emote_Decline",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.Decline"],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( CharacterExpression.ItemType.Action.Emote,\n CharacterExpression.SlotEarmark.Emote.Decline )"),
            PersistenceDataAsset: null,
            Tags: ["CharacterExpression.ItemType.ActionSlot", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_Emote_DontShoot",
            AssetName: "DA_CharacterExpression_ActionSlot_Emote_DontShoot",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.DontShoot"],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( CharacterExpression.ItemType.Action.Emote,\n CharacterExpression.SlotEarmark.Emote.DontShoot )"),
            PersistenceDataAsset: null,
            Tags: ["CharacterExpression.ItemType.ActionSlot", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new CharacterExpressionBatchOneSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_CharacterExpression_ActionSlot_Emote_TeamUp",
            AssetName: "DA_CharacterExpression_ActionSlot_Emote_TeamUp",
            SlotKind: "ActionSlot",
            DefaultItem: null,
            AllowedQuery: new CharacterExpressionBatchOneTagQueryDefinition(
                TagDictionary: ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.TeamUp"],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( CharacterExpression.ItemType.Action.Emote,\n CharacterExpression.SlotEarmark.Emote.TeamUp )"),
            PersistenceDataAsset: null,
            Tags: ["CharacterExpression.ItemType.ActionSlot", "Online.Release.Base"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 10 extracted <c>DA_Persistence_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<CharacterExpressionBatchOnePersistenceDefinition> PersistenceAssets { get; } = [
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/DA_Persistence_CharacterExpression_TreeRootItem",
            AssetName: "DA_Persistence_CharacterExpression_TreeRootItem",
            IdentifierTag: "Online.Item.CharacterExpression.TreeRoot",
            AssetId: -1061882909),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/KnockoutAnimationSlots/DA_Persistence_CharacterExpresssion_KnockoutAnimationSlot_01",
            AssetName: "DA_Persistence_CharacterExpresssion_KnockoutAnimationSlot_01",
            IdentifierTag: "Online.Item.CharacterExpression.KnockoutAnimationSlot.01",
            AssetId: -1827762508),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_01",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_01",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.01",
            AssetId: 1604244329),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_02",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_02",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.02",
            AssetId: -1461982949),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_03",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_03",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.03",
            AssetId: -1132144391),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_04",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_04",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.04",
            AssetId: -470741017),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_05",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_05",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.05",
            AssetId: -242292194),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_06",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_06",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.06",
            AssetId: -984895585),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_07",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_07",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.07",
            AssetId: -745251425),
        new CharacterExpressionBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_08",
            AssetName: "DA_Persistence_CharacterExpression_ActionSlot_08",
            IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.08",
            AssetId: 355732461),
    ];
}
