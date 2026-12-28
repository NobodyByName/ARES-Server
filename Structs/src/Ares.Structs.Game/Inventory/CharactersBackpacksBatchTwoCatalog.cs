using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked material override entry from <c>next-batch-characters-backpacks-2.json</c>.
/// Unresolved import target paths remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch2MaterialOverrideDefinition(
    string SlotName,
    int ImportValue,
    bool IsNull,
    string? ResolvedPath);

/// <summary>
/// Verified cooked properties for a backpack attachment (<c>DA_VP_*</c>) data asset extracted from
/// <c>next-batch-characters-backpacks-2.json</c>. Unresolved object-reference import target paths
/// and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch2Definition(
    string Name,
    string DataAssetPackage,
    int StaticMeshImport,
    string? StaticMeshPath,
    ImmutableArray<CharactersBackpacksBatch2MaterialOverrideDefinition>? MaterialOverrides);

/// <summary>
/// Characters backpacks batch 2 (25 packages / 25 complete exports: all <c>DA_VP_*</c> attachments)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import targets and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchTwoCatalog
{
    /// <summary><c>DA_VP_BackpackAttachment_GasCanister_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentGasCanister01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_GasCanister_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/GasCanister/DA_VP_BackpackAttachment_GasCanister_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_GasCanister_02_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentGasCanister02A { get; } = new(
        Name: "DA_VP_BackpackAttachment_GasCanister_02_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/GasCanister_02/DA_VP_BackpackAttachment_GasCanister_02_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_GasolineCan_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentGasolineCan01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_GasolineCan_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/GasolineCan_01/DA_VP_BackpackAttachment_GasolineCan_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_GaugeBox_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentGaugeBox01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_GaugeBox_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/GaugeBox/DA_VP_BackpackAttachment_GaugeBox_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Globe_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentGlobe01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Globe_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Globe_01/DA_VP_BackpackAttachment_Globe_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_GrainSack_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentGrainSack01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_GrainSack_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/GrainSack/DA_VP_BackpackAttachment_GrainSack_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_Hookah_Hookah</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentHookahHookah { get; } = new(
        Name: "DA_VP_Hookah_Hookah",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Hookah/DA_VP_Hookah_Hookah",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch2MaterialOverrideDefinition(SlotName: "None", ImportValue: 0, IsNull: true, ResolvedPath: null)]);

    /// <summary><c>DA_VP_BackpackAttachment_HoseBundle</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentHoseBundle { get; } = new(
        Name: "DA_VP_BackpackAttachment_HoseBundle",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/HoseBunde_01/DA_VP_BackpackAttachment_HoseBundle",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_HydraulicPump_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentHydraulicPump01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_HydraulicPump_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/HydraulicPump_01/DA_VP_BackpackAttachment_HydraulicPump_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_InfraredTransmitter_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentInfraredTransmitter01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_InfraredTransmitter_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/InfraredTransmitter_01/DA_VP_BackpackAttachment_InfraredTransmitter_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Keyboard_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentKeyboard01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Keyboard_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Keyboard_01/DA_VP_BackpackAttachment_Keyboard_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_LithiumPack_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentLithiumPack01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_LithiumPack_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/LithiumPack_01/DA_VP_BackpackAttachment_LithiumPack_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Mailbox_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentMailbox01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Mailbox_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Mailbox_01/DA_VP_BackpackAttachment_Mailbox_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Maps_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentMaps01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Maps_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Maps_01/DA_VP_BackpackAttachment_Maps_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_Mine_Mine</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentMineMine { get; } = new(
        Name: "DA_VP_Mine_Mine",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Mine/DA_VP_Mine_Mine",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch2MaterialOverrideDefinition(SlotName: "None", ImportValue: 0, IsNull: true, ResolvedPath: null)]);

    /// <summary><c>DA_VP_BackpackAttachment_NomadJug_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentNomadJug01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_NomadJug_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/NomadJug_01/DA_VP_BackpackAttachment_NomadJug_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_OxygenRespirator_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentOxygenRespirator01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_OxygenRespirator_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/OxygenRespirator_01/DA_VP_BackpackAttachment_OxygenRespirator_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Panettone_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentPanettone01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Panettone_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Panettone_01/DA_VP_BackpackAttachment_Panettone_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_PicnicBasket_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentPicnicBasket01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_PicnicBasket_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/PicnicBasket_01/DA_VP_BackpackAttachment_PicnicBasket_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_PocketExtinguisher_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentPocketExtinguisher01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_PocketExtinguisher_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/PocketExtinguisher_01/DA_VP_BackpackAttachment_PocketExtinguisher_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Radiopack_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentRadiopack01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Radiopack_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Radiopack/DA_VP_BackpackAttachment_Radiopack_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_Radiopack_02_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentRadiopack02A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Radiopack_02_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Radiopack/DA_VP_BackpackAttachment_Radiopack_02_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_RecordPlayer_01</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentRecordPlayer01 { get; } = new(
        Name: "DA_VP_BackpackAttachment_RecordPlayer_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/RecordPlayer_01/DA_VP_BackpackAttachment_RecordPlayer_01",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_RenegadeCenser_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentRenegadeCenser01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_RenegadeCenser_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/RenegadeCenser_01/DA_VP_BackpackAttachment_RenegadeCenser_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary><c>DA_VP_BackpackAttachment_SampleBox_01_A</c>.</summary>
    public static CharactersBackpacksBatch2Definition AttachmentSampleBox01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_SampleBox_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/SampleBox/DA_VP_BackpackAttachment_SampleBox_01_A",
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null);

    /// <summary>All 25 extracted backpack attachment definitions in batch 2.</summary>
    public static ImmutableArray<CharactersBackpacksBatch2Definition> All { get; } =
    [
        AttachmentGasCanister01A,
        AttachmentGasCanister02A,
        AttachmentGasolineCan01A,
        AttachmentGaugeBox01A,
        AttachmentGlobe01A,
        AttachmentGrainSack01A,
        AttachmentHookahHookah,
        AttachmentHoseBundle,
        AttachmentHydraulicPump01A,
        AttachmentInfraredTransmitter01A,
        AttachmentKeyboard01A,
        AttachmentLithiumPack01A,
        AttachmentMailbox01A,
        AttachmentMaps01A,
        AttachmentMineMine,
        AttachmentNomadJug01A,
        AttachmentOxygenRespirator01A,
        AttachmentPanettone01A,
        AttachmentPicnicBasket01A,
        AttachmentPocketExtinguisher01A,
        AttachmentRadiopack01A,
        AttachmentRadiopack02A,
        AttachmentRecordPlayer01,
        AttachmentRenegadeCenser01A,
        AttachmentSampleBox01A
    ];
}
