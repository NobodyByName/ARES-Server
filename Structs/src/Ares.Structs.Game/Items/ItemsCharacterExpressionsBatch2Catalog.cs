namespace Ares.Structs.Game.Items;

public sealed record CharacterExpressionQueryBatch2(
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string AutoDescription);

public sealed record CharacterExpressionPersistenceBatch2Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record CharacterExpressionWheelSlotBatch2Entry(
    string PackageName,
    string AssetPath,
    string? DefaultItemPath,
    CharacterExpressionQueryBatch2 AllowedItemsQuery,
    string? PersistenceDataAssetPath,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

public sealed record CharacterExpressionWheelBatch2Entry(
    string PackageName,
    string AssetPath,
    int EmoteSlotCount,
    IReadOnlyList<string>? EmoteSlotPaths,
    string? PersistenceDataAssetPath,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

public static class ItemsCharacterExpressionsBatch2Catalog
{
    public static CharacterExpressionPersistenceBatch2Entry PersistenceActionSlotAny { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_ActionSlot_Any",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_Any",
        IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.Any",
        AssetId: 2009997924);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceActionSlotEmoteConfirm { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_ActionSlot_Emote_Confirm",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_Emote_Confirm",
        IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.Emote.Confirm",
        AssetId: 1237598201);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceActionSlotEmoteDecline { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_ActionSlot_Emote_Decline",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_Emote_Decline",
        IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.Emote.Decline",
        AssetId: 1607388763);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceActionSlotEmoteDontShoot { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_ActionSlot_Emote_DontShoot",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_Emote_DontShoot",
        IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.Emote.DontShoot",
        AssetId: 297021661);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceActionSlotEmoteTeamUp { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_ActionSlot_Emote_TeamUp",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/WheelSlots/DA_Persistence_CharacterExpression_ActionSlot_Emote_TeamUp",
        IdentifierTag: "Online.Item.CharacterExpression.ActionSlot.Emote.TeamUp",
        AssetId: 217427223);

    public static CharacterExpressionWheelSlotBatch2Entry WheelSlot01 { get; } = new(
        PackageName: "DA_CharacterExpression_WheelSlot_01",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_CharacterExpression_WheelSlot_01",
        DefaultItemPath: null,
        AllowedItemsQuery: new(
            TagDictionary: ["CharacterExpression.WheelId.Wheel1", "CharacterExpression.ItemType.Wheel"],
            QueryTokenStream: [0, 1, 2, 2, 0, 1],
            AutoDescription: " ALL( CharacterExpression.WheelId.Wheel1,\n CharacterExpression.ItemType.Wheel )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Unique", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static CharacterExpressionWheelSlotBatch2Entry WheelSlot02 { get; } = new(
        PackageName: "DA_CharacterExpression_WheelSlot_02",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_CharacterExpression_WheelSlot_02",
        DefaultItemPath: null,
        AllowedItemsQuery: new(
            TagDictionary: ["CharacterExpression.ItemType.Wheel", "CharacterExpression.WheelId.Wheel2"],
            QueryTokenStream: [0, 1, 2, 2, 0, 1],
            AutoDescription: " ALL( CharacterExpression.ItemType.Wheel,\n CharacterExpression.WheelId.Wheel2 )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Unique", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static CharacterExpressionWheelBatch2Entry Wheel01 { get; } = new(
        PackageName: "DA_CharacterExpression_Wheel_01",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_CharacterExpression_Wheel_01",
        EmoteSlotCount: 8,
        EmoteSlotPaths: null,
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Unique", "Item.Flag.Persistent", "CharacterExpression.ItemType.Wheel", "CharacterExpression.WheelId.Wheel1", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static CharacterExpressionWheelBatch2Entry Wheel02 { get; } = new(
        PackageName: "DA_CharacterExpression_Wheel_02",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_CharacterExpression_Wheel_02",
        EmoteSlotCount: 8,
        EmoteSlotPaths: null,
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Unique", "Item.Flag.Persistent", "CharacterExpression.ItemType.Wheel", "CharacterExpression.WheelId.Wheel2", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceWheelSlot01 { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_WheelSlot_01",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_Persistence_CharacterExpression_WheelSlot_01",
        IdentifierTag: "Online.Item.CharacterExpression.Wheel.Slot.Slot01",
        AssetId: 2009955329);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceWheelSlot02 { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_WheelSlot_02",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_Persistence_CharacterExpression_WheelSlot_02",
        IdentifierTag: "Online.Item.CharacterExpression.Wheel.Slot.Slot02",
        AssetId: -1441122968);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceWheel01 { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_Wheel_01",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_Persistence_CharacterExpression_Wheel_01",
        IdentifierTag: "Online.Item.CharacterExpression.Wheel.Item.Item01",
        AssetId: 708753323);

    public static CharacterExpressionPersistenceBatch2Entry PersistenceWheel02 { get; } = new(
        PackageName: "DA_Persistence_CharacterExpression_Wheel_02",
        AssetPath: "/Game/Pioneer/Items/CharacterExpressions/Wheels/DA_Persistence_CharacterExpression_Wheel_02",
        IdentifierTag: "Online.Item.CharacterExpression.Wheel.Item.Item02",
        AssetId: 2915815);

    public static IReadOnlyList<CharacterExpressionPersistenceBatch2Entry> PersistenceEntries { get; } =
    [
        PersistenceActionSlotAny,
        PersistenceActionSlotEmoteConfirm,
        PersistenceActionSlotEmoteDecline,
        PersistenceActionSlotEmoteDontShoot,
        PersistenceActionSlotEmoteTeamUp,
        PersistenceWheelSlot01,
        PersistenceWheelSlot02,
        PersistenceWheel01,
        PersistenceWheel02,
    ];

    public static IReadOnlyList<CharacterExpressionWheelSlotBatch2Entry> WheelSlotEntries { get; } =
    [
        WheelSlot01,
        WheelSlot02,
    ];

    public static IReadOnlyList<CharacterExpressionWheelBatch2Entry> WheelEntries { get; } =
    [
        Wheel01,
        Wheel02,
    ];
}
