using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked export from <c>/Game/Pioneer/Items/Salvage/</c> batch 32 (<c>next-batch-items-salvage-32.json</c>).
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty strings, absent fields, and unresolved import refs remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatchThirtyTwoExportDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassPath,
    long SerialSize,
    string? PropertyError,
    string? IdentifierTagName,
    int? AssetId,
    int? QualityLevel,
    string? PropertiesJson);

/// <summary>
/// Catalog of the final 10 unextracted <c>/Game/Pioneer/Items/Salvage/</c> packages (15 exports: 10 decoded, 5 undecoded; 0 remaining of 1,130)
/// sourced from <c>next-batch-items-salvage-32.json</c>.
/// </summary>
public static class ItemsSalvageBatchThirtyTwoCatalog
{
    /// <summary>Total package count represented in this batch.</summary>
    public const int PackageCount = 10;

    /// <summary>All 15 exports across the 10 extracted <c>/Game/Pioneer/Items/Salvage/</c> packages.</summary>
    public static ImmutableArray<ItemsSalvageBatchThirtyTwoExportDefinition> Exports { get; } =
    [
        new(
            "/Game/Pioneer/Items/Salvage/VoltageConverter/DA_Persistence_Salvage_VoltageConverter",
            0,
            "DA_Persistence_Salvage_VoltageConverter",
            "/Script/Angelscript.PersistenceDataAsset",
            24L,
            null,
            "Online.Item.Salvage.VoltageConverter",
            1552920566,
            null,
            "{\"Identifier\":{\"TagName\":\"Online.Item.Salvage.VoltageConverter\"},\"AssetId\":1552920566}"),
        new(
            "/Game/Pioneer/Items/Salvage/VoltageConverter/DA_UIMetaData_Salvage_VoltageConverter",
            0,
            "UIGameplayItemMetaDataItem_0",
            "/Script/Angelscript.UIGameplayItemMetaDataItem",
            163L,
            null,
            null,
            null,
            3,
            "{\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Items/Salvage/VoltageConverter/DA_Persistence_Salvage_VoltageConverter.DA_Persistence_Salvage_VoltageConverter\"},\"ItemName\":\"\",\"Description\":\"\",\"QualityLevel\":3,\"DisplayTags\":[\"UI.ItemClassification.Theme.Electrical\",\"UI.ItemClassification.Category.CraftingMaterial.Topside\"],\"Icon\":\"/Game/Pioneer/Items/Salvage/VoltageConverter/T_UI_Icon_Salvage_VoltageConverter.T_UI_Icon_Salvage_VoltageConverter\",\"BigIcon\":\"/Game/Pioneer/Items/Salvage/VoltageConverter/T_UI_Icon_Salvage_VoltageConverter.T_UI_Icon_Salvage_VoltageConverter\"}"),
        new(
            "/Game/Pioneer/Items/Salvage/VoltageConverter/DA_UIMetaData_Salvage_VoltageConverter",
            1,
            "DA_UIMetaData_Salvage_VoltageConverter",
            "/Script/EmbarkUI.UIMetaDataAsset",
            14L,
            "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            null,
            null,
            null),
        new(
            "/Game/Pioneer/Items/Salvage/WaterFilter/DA_Persistence_Salvage_WaterFilter",
            0,
            "DA_Persistence_Salvage_WaterFilter",
            "/Script/Angelscript.PersistenceDataAsset",
            24L,
            null,
            "Online.Item.Salvage.WaterFilter",
            1393527984,
            null,
            "{\"Identifier\":{\"TagName\":\"Online.Item.Salvage.WaterFilter\"},\"AssetId\":1393527984}"),
        new(
            "/Game/Pioneer/Items/Salvage/WaterFilter/DA_UIMetaData_Salvage_WaterFilter",
            0,
            "UIGameplayItemMetaDataItem_0",
            "/Script/Angelscript.UIGameplayItemMetaDataItem",
            164L,
            null,
            null,
            null,
            3,
            "{\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Items/Salvage/WaterFilter/DA_Persistence_Salvage_WaterFilter.DA_Persistence_Salvage_WaterFilter\"},\"ItemName\":\"\",\"Description\":\"\",\"QualityLevel\":3,\"DisplayTags\":[\"UI.ItemClassification.Category.CraftingMaterial.Recyclable\",\"UI.ItemClassification.Theme.Industrial\"],\"Icon\":\"/Game/Pioneer/Items/Salvage/WaterFilter/T_UI_Icon_Salvage_WaterFilter.T_UI_Icon_Salvage_WaterFilter\",\"BigIcon\":\"/Game/Pioneer/Items/Salvage/WaterFilter/T_UI_Icon_Salvage_WaterFilter.T_UI_Icon_Salvage_WaterFilter\"}"),
        new(
            "/Game/Pioneer/Items/Salvage/WaterFilter/DA_UIMetaData_Salvage_WaterFilter",
            1,
            "DA_UIMetaData_Salvage_WaterFilter",
            "/Script/EmbarkUI.UIMetaDataAsset",
            14L,
            "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            null,
            null,
            null),
        new(
            "/Game/Pioneer/Items/Salvage/WaterPump/DA_Persistence_Salvage_WaterPump",
            0,
            "DA_Persistence_Salvage_WaterPump",
            "/Script/Angelscript.PersistenceDataAsset",
            24L,
            null,
            "Online.Item.Salvage.WaterPump",
            -1637094497,
            null,
            "{\"Identifier\":{\"TagName\":\"Online.Item.Salvage.WaterPump\"},\"AssetId\":-1637094497}"),
        new(
            "/Game/Pioneer/Items/Salvage/WaterPump/DA_UIMetaData_Salvage_WaterPump",
            0,
            "UIGameplayItemMetaDataItem_0",
            "/Script/Angelscript.UIGameplayItemMetaDataItem",
            170L,
            null,
            null,
            null,
            3,
            "{\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Items/Salvage/WaterPump/DA_Persistence_Salvage_WaterPump.DA_Persistence_Salvage_WaterPump\"},\"ItemName\":\"\",\"Description\":\"\",\"QualityLevel\":3,\"DisplayTags\":[\"UI.ItemClassification.Category.CraftingMaterial.Recyclable\",\"UI.ItemClassification.Theme.Mechanical\",\"UI.ItemClassification.Theme.Industrial\"],\"Icon\":\"/Game/Pioneer/Items/Salvage/WaterPump/T_UI_Icon_Salvage_WaterPump.T_UI_Icon_Salvage_WaterPump\",\"BigIcon\":\"/Game/Pioneer/Items/Salvage/WaterPump/T_UI_Icon_Salvage_WaterPump.T_UI_Icon_Salvage_WaterPump\"}"),
        new(
            "/Game/Pioneer/Items/Salvage/WaterPump/DA_UIMetaData_Salvage_WaterPump",
            1,
            "DA_UIMetaData_Salvage_WaterPump",
            "/Script/EmbarkUI.UIMetaDataAsset",
            14L,
            "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            null,
            null,
            null),
        new(
            "/Game/Pioneer/Items/Salvage/Wires/DA_Persistence_Salvage_Wires",
            0,
            "DA_Persistence_Salvage_Wires",
            "/Script/Angelscript.PersistenceDataAsset",
            24L,
            null,
            "Online.Item.Salvage.Wires",
            -633851525,
            null,
            "{\"Identifier\":{\"TagName\":\"Online.Item.Salvage.Wires\"},\"AssetId\":-633851525}"),
        new(
            "/Game/Pioneer/Items/Salvage/Wires/DA_UIMetaData_Salvage_Wires",
            0,
            "UIGameplayItemMetaDataItem_0",
            "/Script/Angelscript.UIGameplayItemMetaDataItem",
            194L,
            null,
            null,
            null,
            2,
            "{\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Items/Salvage/Wires/DA_Persistence_Salvage_Wires.DA_Persistence_Salvage_Wires\"},\"ItemName\":\"\",\"Description\":\"\",\"QualityLevel\":2,\"DisplayTags\":[\"UI.ItemClassification.Category.CraftingMaterial.Topside\",\"UI.ItemClassification.Theme.Electrical\",\"UI.ItemClassification.Theme.Technological\"],\"Icon\":\"/Game/Pioneer/Items/Salvage/Wires/T_UI_Icon_Salvage_Wires.T_UI_Icon_Salvage_Wires\",\"BigIcon\":\"/Game/Pioneer/Items/Salvage/Wires/T_UI_Icon_Salvage_Wires.T_UI_Icon_Salvage_Wires\"}"),
        new(
            "/Game/Pioneer/Items/Salvage/Wires/DA_UIMetaData_Salvage_Wires",
            1,
            "DA_UIMetaData_Salvage_Wires",
            "/Script/EmbarkUI.UIMetaDataAsset",
            14L,
            "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            null,
            null,
            null),
        new(
            "/Game/Pioneer/Items/Salvage/WovenCloth/DA_Persistence_Salvage_WovenCloth",
            0,
            "DA_Persistence_Salvage_WovenCloth",
            "/Script/Angelscript.PersistenceDataAsset",
            24L,
            null,
            "Online.Item.Salvage.WovenCloth",
            -799395426,
            null,
            "{\"Identifier\":{\"TagName\":\"Online.Item.Salvage.WovenCloth\"},\"AssetId\":-799395426}"),
        new(
            "/Game/Pioneer/Items/Salvage/WovenCloth/DA_UIMetaData_Salvage_WovenCloth",
            0,
            "UIGameplayItemMetaDataItem_0",
            "/Script/Angelscript.UIGameplayItemMetaDataItem",
            179L,
            null,
            null,
            null,
            2,
            "{\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Items/Salvage/WovenCloth/DA_Persistence_Salvage_WovenCloth.DA_Persistence_Salvage_WovenCloth\"},\"ItemName\":\"\",\"Description\":\"\",\"QualityLevel\":2,\"DisplayTags\":[\"UI.ItemClassification.Category.CraftingMaterial.Refined\",\"UI.ItemClassification.Theme.Medical\",\"UI.ItemClassification.Theme.Commercial\"],\"Icon\":\"/Game/Pioneer/Items/Salvage/WovenCloth/T_UI_Icon_Salvage_WovenCloth.T_UI_Icon_Salvage_WovenCloth\",\"BigIcon\":\"/Game/Pioneer/Items/Salvage/WovenCloth/T_UI_Icon_Salvage_WovenCloth.T_UI_Icon_Salvage_WovenCloth\"}"),
        new(
            "/Game/Pioneer/Items/Salvage/WovenCloth/DA_UIMetaData_Salvage_WovenCloth",
            1,
            "DA_UIMetaData_Salvage_WovenCloth",
            "/Script/EmbarkUI.UIMetaDataAsset",
            14L,
            "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            null,
            null,
            null)];
}
