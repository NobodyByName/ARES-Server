using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked material override entry from <c>next-batch-characters-backpacks-3.json</c>.
/// Unresolved import target paths remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch3MaterialOverrideDefinition(
    string SlotName,
    int ImportValue,
    bool IsNull,
    string? ResolvedPath);

/// <summary>
/// Verified cooked properties for a backpack attachment or charm (<c>DA_VP_*</c>) data asset
/// extracted from <c>next-batch-characters-backpacks-3.json</c>. Unresolved object-reference
/// import target paths and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch3Definition(
    string Name,
    string DataAssetPackage,
    bool IsCharm,
    int StaticMeshImport,
    string? StaticMeshPath,
    ImmutableArray<CharactersBackpacksBatch3MaterialOverrideDefinition>? MaterialOverrides);

/// <summary>
/// Characters backpacks batch 3 (25 packages / 25 complete exports: 14 attachments and 11 charms)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import targets and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchThreeCatalog
{
    /// <summary><c>DA_VP_BackpackAttachment_Scrolls_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentScrolls01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Scrolls_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Scrolls_01/DA_VP_BackpackAttachment_Scrolls_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_ShipBell_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentShipBell01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_ShipBell_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/ShipBell_01/DA_VP_BackpackAttachment_ShipBell_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Shoes_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentShoes01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Shoes_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Shoes/DA_VP_BackpackAttachment_Shoes_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_SnowRescueKit</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentSnowRescueKit { get; } = new(
        Name: "DA_VP_BackpackAttachment_SnowRescueKit",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/SnowRescueKit_01/DA_VP_BackpackAttachment_SnowRescueKit",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_SpaceShip_Ship</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentSpaceShipShip { get; } = new(
        Name: "DA_VP_SpaceShip_Ship",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/SpaceShip/DA_VP_SpaceShip_Ship",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch3MaterialOverrideDefinition(SlotName: "None", ImportValue: 0, IsNull: true, ResolvedPath: null)]);

    /// <summary><c>DA_VP_BackpackAttachment_SpacecraftModule_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentSpacecraftModule01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_SpacecraftModule_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/SpacecraftModule_01/DA_VP_BackpackAttachment_SpacecraftModule_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Spinning_Top_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentSpinningTop01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Spinning_Top_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Spinning_Top_01/DA_VP_BackpackAttachment_Spinning_Top_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_StrawRam_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentStrawRam01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_StrawRam_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/StrawRam_01/DA_VP_BackpackAttachment_StrawRam_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_TickTrophy_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentTickTrophy01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_TickTrophy_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/TickTrophy_01/DA_VP_BackpackAttachment_TickTrophy_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_ToolBag_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentToolBag01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_ToolBag_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/ToolBag_01/DA_VP_BackpackAttachment_ToolBag_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_TrainWhistle_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentTrainWhistle01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_TrainWhistle_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/TrainWhistle_01/DA_VP_BackpackAttachment_TrainWhistle_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Waterskin_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentWaterskin01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Waterskin_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Waterskin/DA_VP_BackpackAttachment_Waterskin_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_WeaponsCase</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentWeaponsCase { get; } = new(
        Name: "DA_VP_BackpackAttachment_WeaponsCase",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/WeaponsCase/DA_VP_BackpackAttachment_WeaponsCase",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_WickerBasket_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition AttachmentWickerBasket01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_WickerBasket_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/WickerBasket_01/DA_VP_BackpackAttachment_WickerBasket_01_A",
        IsCharm: false,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_Anchor_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmAnchor01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Anchor_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Anchor_01/DA_VP_BackpackCharm_Anchor_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_Anemometer_01</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmAnemometer01 { get; } = new(
        Name: "DA_VP_BackpackCharm_Anemometer_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Anemometer_01/DA_VP_BackpackCharm_Anemometer_01",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_AntlerTalisman_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmAntlerTalisman01A { get; } = new(
        Name: "DA_VP_BackpackCharm_AntlerTalisman_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/AntlerTalisman_01/DA_VP_BackpackCharm_AntlerTalisman_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_Banana_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBanana01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Banana_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Banana_01_A/DA_VP_BackpackCharm_Banana_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_Baseball_01</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBaseball01 { get; } = new(
        Name: "DA_VP_BackpackCharm_Baseball_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Baseball_01/DA_VP_BackpackCharm_Baseball_01",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_Binoculars_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBinoculars01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Binoculars_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Binoculars_01/DA_VP_BackpackCharm_Binoculars_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_BobbleHead_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBobbleHead01A { get; } = new(
        Name: "DA_VP_BackpackCharm_BobbleHead_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/BobbleHead_01/DA_VP_BackpackCharm_BobbleHead_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_BoltBuddies_01</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBoltBuddies01 { get; } = new(
        Name: "DA_VP_BackpackCharm_BoltBuddies_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/BoltBuddies_01/DA_VP_BackpackCharm_BoltBuddies_01",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_BoneSaw_01</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBoneSaw01 { get; } = new(
        Name: "DA_VP_BackpackCharm_BoneSaw_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/BoneSaw_01/DA_VP_BackpackCharm_BoneSaw_01",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_BrassTap_01</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBrassTap01 { get; } = new(
        Name: "DA_VP_BackpackCharm_BrassTap_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/BrassTap_01/DA_VP_BackpackCharm_BrassTap_01",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackCharm_BurgerPlushie_01_A</c>.</summary>
    public static CharactersBackpacksBatch3Definition CharmBurgerPlushie01A { get; } = new(
        Name: "DA_VP_BackpackCharm_BurgerPlushie_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/BurgerPlushie_01/DA_VP_BackpackCharm_BurgerPlushie_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary>All 25 extracted backpack attachment and charm definitions in batch 3.</summary>
    public static ImmutableArray<CharactersBackpacksBatch3Definition> All { get; } =
    [
        AttachmentScrolls01A,
        AttachmentShipBell01A,
        AttachmentShoes01A,
        AttachmentSnowRescueKit,
        AttachmentSpaceShipShip,
        AttachmentSpacecraftModule01A,
        AttachmentSpinningTop01A,
        AttachmentStrawRam01A,
        AttachmentTickTrophy01A,
        AttachmentToolBag01A,
        AttachmentTrainWhistle01A,
        AttachmentWaterskin01A,
        AttachmentWeaponsCase,
        AttachmentWickerBasket01A,
        CharmAnchor01A,
        CharmAnemometer01,
        CharmAntlerTalisman01A,
        CharmBanana01A,
        CharmBaseball01,
        CharmBinoculars01A,
        CharmBobbleHead01A,
        CharmBoltBuddies01,
        CharmBoneSaw01,
        CharmBrassTap01,
        CharmBurgerPlushie01A
    ];
}
