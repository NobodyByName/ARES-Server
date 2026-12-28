using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Decoded string table reference for inventory stash slot metadata. Empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record InventoryAssetsRootBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Decoded container slot definition under <c>/Game/Pioneer/InventoryAssets/</c> root.
/// Unresolved import refs (<c>DefaultContainer</c>, <c>PersistenceDataAsset</c>) remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryAssetsRootBatch1ContainerSlotEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string AllowedContainerTagName,
    ImmutableArray<int> QueryTokenStream,
    string AutoDescription,
    bool HasDefaultContainer,
    string? DefaultContainerRef,
    string? PersistenceDataAssetRef,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Decoded <c>DA_Inventory_LoadoutFrameSlot</c> or <c>DA_Inventory_TreeRoot</c> entry.
/// Unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryAssetsRootBatch1RootStructureEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    ImmutableArray<string> SlotPropertyNames,
    string? PersistenceDataAssetRef,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Decoded persistence asset (<c>DA_Persistence_Inventory_*</c>) under <c>/Game/Pioneer/InventoryAssets/</c> root.
/// </summary>
public sealed record InventoryAssetsRootBatch1PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Decoded stash slot UI metadata export (<c>UIStashSlotMetaDataItem_0</c>) under <c>/Game/Pioneer/InventoryAssets/</c> root.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, and unresolved
/// <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryAssetsRootBatch1StashSlotUiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAssetRef,
    InventoryAssetsRootBatch1StringRef DisplayName,
    InventoryAssetsRootBatch1StringRef Description,
    InventoryAssetsRootBatch1StringRef EffectFormatText,
    string IconPath);

/// <summary>
/// Verified catalog of all 16 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/InventoryAssets/</c> root
/// (excluding subfolders such as <c>LoadoutFrames</c>, <c>ContentSlots</c>, <c>Stash</c>).
/// Covers all 18 exports (16 <c>complete</c>, 2 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <c>null</c>).
/// Zero guessed constants. Remaining unextracted count in <c>/Game/Pioneer/InventoryAssets/</c> root: <c>0</c>.
/// </summary>
public static class InventoryAssetsRootBatch1Catalog
{
    public const int PackageCount = 16;
    public const int ExportCount = 18;
    public const int CompleteExportCount = 16;
    public const int ErrorExportCount = 2;
    public const int RemainingUnextractedCount = 0;

    private static readonly ImmutableArray<int> s_sharedQueryTokenStream = ImmutableArray.Create(0, 1, 1, 1, 0);

    public static ImmutableArray<InventoryAssetsRootBatch1ContainerSlotEntry> ContainerSlots { get; } =
        ImmutableArray.Create<InventoryAssetsRootBatch1ContainerSlotEntry>(
            new(
                "DA_Inventory_ContainerSlot_Augment",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_ContainerSlot_Augment",
                123,
                "Inventory.Structure.AugmentContainer",
                s_sharedQueryTokenStream,
                " ANY( Inventory.Structure.AugmentContainer )",
                true,
                null,
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"),
                2),
            new(
                "DA_Inventory_ContainerSlot_BonusStash",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_ContainerSlot_BonusStash",
                135,
                "Inventory.Structure.StashContainer.Bonus",
                s_sharedQueryTokenStream,
                " ANY( Inventory.Structure.StashContainer.Bonus )",
                true,
                null,
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.26", "DialogueBucketParameter.Item.StashExpansion"),
                2),
            new(
                "DA_Inventory_ContainerSlot_ExpeditionStash",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_ContainerSlot_ExpeditionStash",
                130,
                "Inventory.Structure.StashContainer.Expedition",
                s_sharedQueryTokenStream,
                " ANY( Inventory.Structure.StashContainer.Expedition )",
                false,
                null,
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.7"),
                2),
            new(
                "DA_Inventory_ContainerSlot_SecretStash",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_ContainerSlot_SecretStash",
                136,
                "Inventory.Structure.StashContainer.Secret",
                s_sharedQueryTokenStream,
                " ANY( Inventory.Structure.StashContainer.Secret )",
                true,
                null,
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.1.26", "DialogueBucketParameter.Item.ExpeditionVault"),
                2),
            new(
                "DA_Inventory_ContainerSlot_Stash",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_ContainerSlot_Stash",
                121,
                "Inventory.Structure.StashContainer",
                s_sharedQueryTokenStream,
                " ANY( Inventory.Structure.StashContainer )",
                true,
                null,
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"),
                2));

    public static ImmutableArray<InventoryAssetsRootBatch1RootStructureEntry> RootStructures { get; } =
        ImmutableArray.Create(
            new InventoryAssetsRootBatch1RootStructureEntry(
                "DA_Inventory_LoadoutFrameSlot",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_LoadoutFrameSlot",
                47,
                ImmutableArray.Create("DefaultFrame"),
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"),
                2),
            new InventoryAssetsRootBatch1RootStructureEntry(
                "DA_Inventory_TreeRoot",
                "/Game/Pioneer/InventoryAssets/DA_Inventory_TreeRoot",
                67,
                ImmutableArray.Create("StashSlot", "LoadoutFrameSlot", "AugmentSlot", "ExpeditionStashSlot", "BonusStashSlot", "SecretStashSlot"),
                null,
                ImmutableArray.Create("Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"),
                2));

    public static ImmutableArray<InventoryAssetsRootBatch1PersistenceEntry> PersistenceAssets { get; } =
        ImmutableArray.Create<InventoryAssetsRootBatch1PersistenceEntry>(
            new("DA_Persistence_Inventory_AugmentSlot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_AugmentSlot", 24, "Online.Item.Inventory.AugmentSlot", 129937576),
            new("DA_Persistence_Inventory_BonusStashSlot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_BonusStashSlot", 24, "Online.Item.Inventory.StashSlot.Bonus", 952446854),
            new("DA_Persistence_Inventory_ExpeditionStashSlot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_ExpeditionStashSlot", 24, "Online.Item.Inventory.StashSlot.Expedition", -205714511),
            new("DA_Persistence_Inventory_LoadoutFrameSlot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_LoadoutFrameSlot", 24, "Online.Item.Inventory.LoadoutFrameSlot", -1379879497),
            new("DA_Persistence_Inventory_SecretStashSlot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_SecretStashSlot", 24, "Online.Item.Inventory.StashSlot.Secret", -449948883),
            new("DA_Persistence_Inventory_StashSlot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_StashSlot", 24, "Online.Item.Inventory.StashSlot", -2121050171),
            new("DA_Persistence_Inventory_TreeRoot", "/Game/Pioneer/InventoryAssets/DA_Persistence_Inventory_TreeRoot", 24, "Online.Item.Inventory.TreeRoot", 1173010504));

    public static ImmutableArray<InventoryAssetsRootBatch1StashSlotUiMetaDataEntry> StashSlotUiMetaData { get; } =
        ImmutableArray.Create(
            new InventoryAssetsRootBatch1StashSlotUiMetaDataEntry(
                "DA_UIMetaData_StashSlot_Bonus",
                "/Game/Pioneer/InventoryAssets/DA_UIMetaData_StashSlot_Bonus",
                null,
                "UIStashSlotMetaDataItem_0",
                211,
                null,
                new("/Game/Pioneer/UI/Localization/ST_StashProgression.ST_StashProgression", "ID_STASHPROGRESSION_STASHEXPANSION_TITLE", null),
                new("/Game/Pioneer/UI/Localization/ST_StashProgression.ST_StashProgression", "ID_STASHPROGRESSION_STASHEXPANSION_DESCRIPTION", null),
                new("/Game/Pioneer/UI/Localization/ST_StashProgression.ST_StashProgression", "ID_STASHPROGRESSION_STASHEXPANSION_EFFECT", null),
                "/Game/Pioneer/UI/Assets/Icons/T_UI_ExpandStash.T_UI_ExpandStash"),
            new InventoryAssetsRootBatch1StashSlotUiMetaDataEntry(
                "DA_UIMetaData_StashSlot_Secret",
                "/Game/Pioneer/InventoryAssets/DA_UIMetaData_StashSlot_Secret",
                null,
                "UIStashSlotMetaDataItem_0",
                214,
                null,
                new("/Game/Pioneer/UI/Localization/ST_RaiderProjects.ST_RaiderProjects", "ID_RAIDER_PROJECTS_EXPEDITION_VAULT_TITLE", null),
                new("/Game/Pioneer/UI/Localization/ST_StashProgression.ST_StashProgression", "ID_STASHPROGRESSION_EXPEDITIONVAULT_DESCRIPTION", null),
                new("/Game/Pioneer/UI/Localization/ST_StashProgression.ST_StashProgression", "ID_STASHPROGRESSION_EFFECT_ADDEDSLOTS_ALT2", null),
                "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_ExpeditionVault.T_UI_Icon_ExpeditionVault"));
}
