using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from items characters batch 1.</summary>
public sealed record ItemsCharactersBatch1LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record extracted from items characters batch 1.</summary>
public sealed record ItemsCharactersBatch1PersistenceItem(string PackagePath, string AssetName, string ExportName, string? IdentifierTag, int? AssetId);

/// <summary>Character archetype or backpack attachment item record extracted from items characters batch 1.</summary>
public sealed record ItemsCharactersBatch1CharacterItem(string PackagePath, string AssetName, string ExportName, string? PersistenceDataAssetPath, ImmutableArray<string> Tags, int? DevelopmentAvailability);

/// <summary>UI metadata package and inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from items characters batch 1.</summary>
public sealed record ItemsCharactersBatch1UiMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, ItemsCharactersBatch1LocalizedString? ItemName, ImmutableArray<string> DisplayTags, string? IconPath, string? BigIconPath);

/// <summary>
/// Verbatim catalog of the 25 packages (32 exports: 25 complete, 7 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/Items/Characters/</c> in <c>next-batch-items-characters-1.json</c>.
/// </summary>
public static class ItemsCharactersBatchOneCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 persistence assets in batch 1.</summary>
    public static ImmutableArray<ItemsCharactersBatch1PersistenceItem> PersistenceItems { get; } = [
        new("/Game/Pioneer/Items/Characters/Skins/Archetype/DA_OI_Character_01_Persistence", "DA_OI_Character_01_Persistence", "DA_OI_Character_01_Persistence", "Online.Character", -1406551826),
        new("/Game/Pioneer/Items/Characters/Skins/Archetype/DA_OI_Scrappy_Rooster_Persistence", "DA_OI_Scrappy_Rooster_Persistence", "DA_OI_Scrappy_Rooster_Persistence", "Online.Character.Archetype.Scrappy_Rooster", -684951495),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Antenna/DA_OI_BackpackAttachment_Antenna_Persistence", "DA_OI_BackpackAttachment_Antenna_Persistence", "DA_OI_BackpackAttachment_Antenna_Persistence", "Online.Character.BackpackAttachment.Antenna", 190228872),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/AviatorMask_01_A/DA_Persistence_BackpackAttachment_AviatorMask_01_A", "DA_Persistence_BackpackAttachment_AviatorMask_01_A", "DA_Persistence_BackpackAttachment_AviatorMask_01_A", "Online.Character.BackpackAttachment.AviatorMask_01_A", 237749844),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BirdHouse_01_A/DA_Persistence_BackpackAttachment_BirdHouse_01_A", "DA_Persistence_BackpackAttachment_BirdHouse_01_A", "DA_Persistence_BackpackAttachment_BirdHouse_01_A", "Online.Character.BackpackAttachment.BirdHouse_01_A", -841372089),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BlanketRoll/DA_OI_BackpackAttachment_BlanketRoll_Persistence", "DA_OI_BackpackAttachment_BlanketRoll_Persistence", "DA_OI_BackpackAttachment_BlanketRoll_Persistence", "Online.Character.BackpackCharm.BlanketRoll", -40690569),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BoxingGloves_01_A/DA_Persistence_BackpackAttachment_BoxingGloves_01_A", "DA_Persistence_BackpackAttachment_BoxingGloves_01_A", "DA_Persistence_BackpackAttachment_BoxingGloves_01_A", "Online.Character.BackpackAttachment.BoxingGloves_01_A", -2015849295),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Briefcase_01_A/DA_Persistence_BackpackAttachment_Briefcase_01_A", "DA_Persistence_BackpackAttachment_Briefcase_01_A", "DA_Persistence_BackpackAttachment_Briefcase_01_A", "Online.Character.BackpackAttachment.Briefcase_01_A", 1931558879),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Bucket_01_A/DA_Persistence_BackpackAttachment_Bucket_01_A", "DA_Persistence_BackpackAttachment_Bucket_01_A", "DA_Persistence_BackpackAttachment_Bucket_01_A", "Online.Character.BackpackAttachment.Bucket_01_A", -1099728399),
    ];

    /// <summary>All 2 character archetype <c>DA_OI_*</c> items in batch 1.</summary>
    public static ImmutableArray<ItemsCharactersBatch1CharacterItem> ArchetypeItems { get; } = [
        new("/Game/Pioneer/Items/Characters/Skins/Archetype/DA_OI_Character_01", "DA_OI_Character_01", "DA_OI_Character_01", null, ["Character.ItemType.Archetype", "Character.Archetype.Character_01", "Online.Item.Character.CustomizationTreeRoot", "Online.Release.Base"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/Archetype/DA_OI_Scrappy_Rooster", "DA_OI_Scrappy_Rooster", "DA_OI_Scrappy_Rooster", null, ["Character.ItemType.Archetype", "Online.Item.Character.CustomizationTreeRoot", "Character.Archetype.Scrappy_Rooster", "Online.Release.Base"], 2),
    ];

    /// <summary>All 7 <c>DA_OI_BackpackAttachment_*</c> items in batch 1.</summary>
    public static ImmutableArray<ItemsCharactersBatch1CharacterItem> BackpackAttachmentItems { get; } = [
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Antenna/DA_OI_BackpackAttachment_Antenna", "DA_OI_BackpackAttachment_Antenna", "DA_OI_BackpackAttachment_Antenna", null, ["Character.ItemType.Skin", "Character.Archetype.Character_01", "Character.Slot.BackpackAttachment", "Item.Flag.Unique", "Character.Skin.Antenna", "Online.Release.Base"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/AviatorMask_01_A/DA_OI_BackpackAttachment_AviatorMask_01_A", "DA_OI_BackpackAttachment_AviatorMask_01_A", "DA_OI_BackpackAttachment_AviatorMask_01_A", null, ["Character.Archetype.Character_01", "Character.ItemType.Skin", "Character.Slot.BackpackAttachment", "Item.Flag.Unique", "Character.Skin.AviatorMask01A", "Online.Release.Base"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BirdHouse_01_A/DA_OI_BackpackAttachment_BirdHouse_01_A", "DA_OI_BackpackAttachment_BirdHouse_01_A", "DA_OI_BackpackAttachment_BirdHouse_01_A", null, ["Character.Archetype.Character_01", "Character.ItemType.Skin", "Character.Slot.BackpackAttachment", "Item.Flag.Unique", "Character.Skin.BirdHouse01A", "Online.Release.1.26"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BlanketRoll/DA_OI_BackpackAttachment_BlanketRoll", "DA_OI_BackpackAttachment_BlanketRoll", "DA_OI_BackpackAttachment_BlanketRoll", null, ["Character.ItemType.Skin", "Character.Archetype.Character_01", "Character.Skin.BlanketRoll", "Character.Slot.BackpackAttachment", "Online.Release.Base"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BoxingGloves_01_A/DA_OI_BackpackAttachment_BoxingGloves_01_A", "DA_OI_BackpackAttachment_BoxingGloves_01_A", "DA_OI_BackpackAttachment_BoxingGloves_01_A", null, ["Character.Archetype.Character_01", "Character.ItemType.Skin", "Character.Slot.BackpackAttachment", "Item.Flag.Unique", "Character.Skin.BoxingGloves01A", "Online.Release.Base"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Briefcase_01_A/DA_OI_BackpackAttachment_Briefcase_01_A", "DA_OI_BackpackAttachment_Briefcase_01_A", "DA_OI_BackpackAttachment_Briefcase_01_A", null, ["Character.Archetype.Character_01", "Character.ItemType.Skin", "Character.Slot.BackpackAttachment", "Item.Flag.Unique", "Character.Skin.Briefcase01A", "Online.Release.Base"], 2),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Bucket_01_A/DA_OI_BackpackAttachment_Bucket_01_A", "DA_OI_BackpackAttachment_Bucket_01_A", "DA_OI_BackpackAttachment_Bucket_01_A", null, ["Character.Archetype.Character_01", "Character.ItemType.Skin", "Character.Slot.BackpackAttachment", "Item.Flag.Unique", "Character.Skin.Bucket01A", "Online.Release.Base"], 2),
    ];

    /// <summary>All 7 <c>DA_UIMetaData_BackpackAttachment_*</c> packages in batch 1.</summary>
    public static ImmutableArray<ItemsCharactersBatch1UiMetaDataItem> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Antenna/DA_UIMetaData_BackpackAttachment_Antenna", "DA_UIMetaData_BackpackAttachment_Antenna", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/AviatorMask_01_A/DA_UIMetaData_BackpackAttachment_AviatorMask_01_A", "DA_UIMetaData_BackpackAttachment_AviatorMask_01_A", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BirdHouse_01_A/DA_UIMetaData_BackpackAttachment_BirdHouse_01_A", "DA_UIMetaData_BackpackAttachment_BirdHouse_01_A", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BlanketRoll/DA_UIMetaData_BackpackAttachment_BlanketRoll", "DA_UIMetaData_BackpackAttachment_BlanketRoll", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/BoxingGloves_01_A/DA_UIMetaData_BackpackAttachment_BoxingGloves_01_A", "DA_UIMetaData_BackpackAttachment_BoxingGloves_01_A", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Briefcase_01_A/DA_UIMetaData_BackpackAttachment_Briefcase_01_A", "DA_UIMetaData_BackpackAttachment_Briefcase_01_A", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
        new("/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Bucket_01_A/DA_UIMetaData_BackpackAttachment_Bucket_01_A", "DA_UIMetaData_BackpackAttachment_Bucket_01_A", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, "UICharacterVisualSkinMetaDataItem_0", null, null, [], null, null),
    ];
}
