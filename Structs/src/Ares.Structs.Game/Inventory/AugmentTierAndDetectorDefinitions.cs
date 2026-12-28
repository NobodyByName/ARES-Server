namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Integrated item configuration attached to an augment (<c>IntegratedItems</c> entry).
/// </summary>
/// <param name="InitialAmount">Initial charge count granted when equipped (<c>InitialAmount</c>).</param>
/// <param name="MaxAmount">Maximum charge count held (<c>MaxAmount</c>).</param>
/// <param name="RegenerationIntervalSeconds">Seconds between regenerated charges (<c>RegenerationInterval</c>).</param>
public sealed record AugmentIntegratedItemDefinition(
    int InitialAmount,
    int MaxAmount,
    double RegenerationIntervalSeconds);

/// <summary>
/// Decoded gameplay effect metadata referenced by an augment's attached character skill.
/// </summary>
/// <param name="SkillName">Data-asset name of the attached character skill.</param>
/// <param name="SkillCategory">Encoded <c>SkillCategory</c> value on the character skill asset.</param>
/// <param name="BelongsToSkillTreeVersion">Encoded <c>BelongsToSkillTreeVersion</c> value.</param>
/// <param name="SkillDevelopmentAvailability">Encoded <c>DevelopmentAvailability</c> value on the skill asset.</param>
/// <param name="SkillTags">Gameplay tags on the skill asset.</param>
/// <param name="EffectClass">Blueprint class path of the skill's gameplay effect.</param>
/// <param name="DurationPolicy">Decoded <c>DurationPolicy</c> of the gameplay effect.</param>
/// <param name="Period">Decoded <c>Period</c> of the gameplay effect.</param>
/// <param name="ExecutePeriodicOnApplication">Whether the effect executes periodically on application.</param>
/// <param name="AssetTags">Asset tags carried by the gameplay effect.</param>
/// <param name="GrantedTags">Tags granted by the gameplay effect.</param>
public sealed record AugmentSkillEffectDefinition(
    string SkillName,
    int SkillCategory,
    int BelongsToSkillTreeVersion,
    int SkillDevelopmentAvailability,
    IReadOnlyList<string> SkillTags,
    string EffectClass,
    string DurationPolicy,
    double Period,
    bool ExecutePeriodicOnApplication,
    IReadOnlyList<string> AssetTags,
    IReadOnlyList<string> GrantedTags);

/// <summary>
/// Extracted data-asset properties for a Free Loadout, T1, T2, or T3 raider augment.
/// Absent or undecoded properties remain explicitly <see langword="null"/>.
/// </summary>
public sealed record AugmentTierDefinition(
    string TechnicalName,
    string ItemClass,
    string DefaultPickupMesh,
    IReadOnlyList<string>? MaterialOverrides,
    double? MaxWeight,
    double Weight,
    int ItemCategory,
    int Purpose,
    bool CanDrop,
    string DialogueObjectTag,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability,
    AugmentSkillEffectDefinition? AttachedSkill,
    AugmentIntegratedItemDefinition? IntegratedItem);

/// <summary>
/// Extracted data-asset and Blueprint properties for <c>MetalDetector_01</c>.
/// Absent or undecoded properties remain explicitly <see langword="null"/>.
/// </summary>
public sealed record MetalDetectorDefinition(
    string TechnicalName,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    string DialogueObjectTag,
    double UnequipTime,
    double UnequipTimeToItems,
    double EquipTime,
    double DurabilityConsumedOnUse,
    double DurabilityConsumedPerSecondWhileUsed,
    string ContextActionName,
    string ContextActionKey,
    int OnUseEffectPositionSource,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of extracted Free Loadout, T1, T2, and T3 augment definitions and <c>MetalDetector_01</c>
/// sourced from <c>next-batch-augments-t1-t2.json</c>.
/// </summary>
public static class AugmentTierAndDetectorDefinitions
{
    public static IReadOnlyList<AugmentTierDefinition> Augments { get; } =
    [
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Looting_FreeLoadout",
            ItemClass: "/Game/Pioneer/Items/Augment/Looting/Looting_FreeLoadout/BP_Item_Augment_Looting_FreeLoadout.BP_Item_Augment_Looting_FreeLoadout_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_Free_01/SM_Augment_Pickup_Free_01_A.SM_Augment_Pickup_Free_01_A",
            MaterialOverrides: null,
            MaxWeight: 35,
            Weight: 1,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: null,
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Looting_T1",
            ItemClass: "/Game/Pioneer/Items/Augment/Looting/Looting_T1/BP_Item_Augment_Looting_T1.BP_Item_Augment_Looting_T1_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_02/SM_Augment_Pickup_02_A.SM_Augment_Pickup_02_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_02/MI_Augment_Pickup_02_Empty_A.MI_Augment_Pickup_02_Empty_A",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_Empty_01_A.MI_Augment_Raider_Pickup_Decal_Empty_01_A",
            ],
            MaxWeight: null,
            Weight: 1,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: null,
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Looting_T2",
            ItemClass: "/Game/Pioneer/Items/Augment/Looting/Looting_T2/BP_Item_Augment_Looting_T2.BP_Item_Augment_Looting_T2_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_02/SM_Augment_Pickup_02_A.SM_Augment_Pickup_02_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_02/MI_Augment_Pickup_02_C.MI_Augment_Pickup_02_C",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_AntiTick_01_A.MI_Augment_Raider_Pickup_Decal_AntiTick_01_A",
            ],
            MaxWeight: 60,
            Weight: 2,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: new AugmentSkillEffectDefinition(
                SkillName: "DA_CharacterSkill_AntiTickField",
                SkillCategory: 3,
                BelongsToSkillTreeVersion: 0,
                SkillDevelopmentAvailability: 2,
                SkillTags: ["Online.Release.Base"],
                EffectClass: "/Game/Pioneer/Items/Augment/Looting/Looting_T2/GE_CharacterSkill_AntiTickField.GE_CharacterSkill_AntiTickField_C",
                DurationPolicy: "Infinite",
                Period: 0,
                ExecutePeriodicOnApplication: true,
                AssetTags: ["CharacterSkillEffect"],
                GrantedTags: ["CharacterSkillEffect.AutomaticTickDetach"]),
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Combat_T1",
            ItemClass: "/Game/Pioneer/Items/Augment/Combat/Combat_T1/BP_Item_Augment_Combat_T1.BP_Item_Augment_Combat_T1_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_01/SM_Augment_Pickup_01_A.SM_Augment_Pickup_01_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_01/MI_Augment_Pickup_01_Empty_A.MI_Augment_Pickup_01_Empty_A",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_Empty_01_A.MI_Augment_Raider_Pickup_Decal_Empty_01_A",
            ],
            MaxWeight: 45,
            Weight: 2,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: null,
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Combat_T2",
            ItemClass: "/Game/Pioneer/Items/Augment/Combat/Combat_T2/BP_Item_Augment_Combat_T2.BP_Item_Augment_Combat_T2_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_01/SM_Augment_Pickup_01_A.SM_Augment_Pickup_01_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_01/MI_Augment_Pickup_01_C.MI_Augment_Pickup_01_C",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_Health_01_A.MI_Augment_Raider_Pickup_Decal_Health_01_A",
            ],
            MaxWeight: 55,
            Weight: 3,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: null,
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Utility_T1",
            ItemClass: "/Game/Pioneer/Items/Augment/Utility/Utility_T1/BP_Item_Augment_Utility_T1.BP_Item_Augment_Utility_T1_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/SM_Augment_Pickup_03_A.SM_Augment_Pickup_03_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/MI_Augment_Pickup_03_Empty_A.MI_Augment_Pickup_03_Empty_A",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_Empty_01_A.MI_Augment_Raider_Pickup_Decal_Empty_01_A",
            ],
            MaxWeight: 40,
            Weight: 2,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: null,
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Utility_T2",
            ItemClass: "/Game/Pioneer/Items/Augment/Utility/Utility_T2/BP_Item_Augment_Utility_T2.BP_Item_Augment_Utility_T2_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/SM_Augment_Pickup_03_A.SM_Augment_Pickup_03_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/MI_Augment_Pickup_03_C.MI_Augment_Pickup_03_C",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_Smoke_01_A.MI_Augment_Raider_Pickup_Decal_Smoke_01_A",
            ],
            MaxWeight: 45,
            Weight: 2,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: null,
            IntegratedItem: null),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Looting_T3_Cautious",
            ItemClass: "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/BP_Item_Augment_Looting_T3_Cautious.BP_Item_Augment_Looting_T3_Cautious_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_02/SM_Augment_Pickup_02_A.SM_Augment_Pickup_02_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_02/MI_Augment_Pickup_02_D.MI_Augment_Pickup_02_D",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_ADDS_01_A.MI_Augment_Raider_Pickup_Decal_ADDS_01_A",
            ],
            MaxWeight: 70,
            Weight: 3,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: new AugmentSkillEffectDefinition(
                SkillName: "DA_CharacterSkill_EmergencyADDS",
                SkillCategory: 3,
                BelongsToSkillTreeVersion: 0,
                SkillDevelopmentAvailability: 2,
                SkillTags: ["Online.Release.Base"],
                EffectClass: "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/GE_CharacterSkill_EmergencyADDS.GE_CharacterSkill_EmergencyADDS_C",
                DurationPolicy: "Infinite",
                Period: 0,
                ExecutePeriodicOnApplication: true,
                AssetTags: ["CharacterSkillEffect"],
                GrantedTags: ["CharacterSkillEffect.ArmorBreakAdrenalineShot"]),
            IntegratedItem: new AugmentIntegratedItemDefinition(
                InitialAmount: 1,
                MaxAmount: 1,
                RegenerationIntervalSeconds: 0)),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Utility_T3_Defensive",
            ItemClass: "/Game/Pioneer/Items/Augment/Utility/Utility_T3_Defensive/BP_Item_Augment_Utility_T3_Defensive.BP_Item_Augment_Utility_T3_Defensive_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/SM_Augment_Pickup_03_A.SM_Augment_Pickup_03_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/MI_Augment_Pickup_03_D.MI_Augment_Pickup_03_D",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_MobileRepair_01_A.MI_Augment_Raider_Pickup_Decal_MobileRepair_01_A",
            ],
            MaxWeight: 60,
            Weight: 5,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: new AugmentSkillEffectDefinition(
                SkillName: "DA_CharacterSkill_MobileRepair",
                SkillCategory: 3,
                BelongsToSkillTreeVersion: 0,
                SkillDevelopmentAvailability: 2,
                SkillTags: ["Online.Release.Base"],
                EffectClass: "/Game/Pioneer/Items/Augment/Utility/Utility_T3_Defensive/GE_CharacterSkill_MobileRepair.GE_CharacterSkill_MobileRepair_C",
                DurationPolicy: "Infinite",
                Period: 0,
                ExecutePeriodicOnApplication: true,
                AssetTags: ["CharacterSkillEffect"],
                GrantedTags: ["CharacterSkillEffect.MobileRepair"]),
            IntegratedItem: new AugmentIntegratedItemDefinition(
                InitialAmount: 0,
                MaxAmount: 1,
                RegenerationIntervalSeconds: 120)),
        new AugmentTierDefinition(
            TechnicalName: "DA_Item_Augment_Utility_T3_Healing",
            ItemClass: "/Game/Pioneer/Items/Augment/Utility/Utility_T3_Healing/BP_Item_Augment_Utility_T3_Healing.BP_Item_Augment_Utility_T3_Healing_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/SM_Augment_Pickup_03_A.SM_Augment_Pickup_03_A",
            MaterialOverrides:
            [
                "/Game/Pioneer/Items/Augment/Shared/Augment_Pickup_03/MI_Augment_Pickup_03_D.MI_Augment_Pickup_03_D",
                "/Game/Pioneer/Items/Augment/Shared/Decals/MI_Augment_Raider_Pickup_Decal_Revival_01_A.MI_Augment_Raider_Pickup_Decal_Revival_01_A",
            ],
            MaxWeight: 55,
            Weight: 4,
            ItemCategory: 21,
            Purpose: 10,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Augment",
            InventoryItemTypeTags: ["Inventory.ItemType.Augment"],
            Tags: ["Online.Release.Base"],
            DevelopmentAvailability: 2,
            AttachedSkill: new AugmentSkillEffectDefinition(
                SkillName: "DA_CharacterSkill_RevivalTopUp",
                SkillCategory: 3,
                BelongsToSkillTreeVersion: 0,
                SkillDevelopmentAvailability: 2,
                SkillTags: ["Online.Release.Base"],
                EffectClass: "/Game/Pioneer/Items/Augment/Utility/Utility_T3_Healing/GE_CharacterSkill_RevivalTopUp.GE_CharacterSkill_RevivalTopUp_C",
                DurationPolicy: "Infinite",
                Period: 0,
                ExecutePeriodicOnApplication: true,
                AssetTags: ["CharacterSkillEffect"],
                GrantedTags: ["CharacterSkillEffect.RevivalTopUp"]),
            IntegratedItem: null),
    ];

    public static MetalDetectorDefinition MetalDetector01 { get; } = new MetalDetectorDefinition(
        TechnicalName: "DA_Item_MetalDetector_01",
        ItemClass: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Gadget_MetalDetector_01.BP_Gadget_MetalDetector_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Actor_MetalDetector_01.BP_Actor_MetalDetector_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/SM_MetalDetector_01_A.SM_MetalDetector_01_A",
        Weight: 1,
        ItemCategory: 9,
        Purpose: 1,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DockmastersDetector",
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        EquipTime: 0.35,
        DurabilityConsumedOnUse: 0.005,
        DurabilityConsumedPerSecondWhileUsed: 0.0025,
        ContextActionName: "Fire",
        ContextActionKey: "ID_INGAMEINTERACTIONS_USE",
        OnUseEffectPositionSource: 5,
        DropTags: ["Item.Drop.Type.Equipment.Gadget"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        Tags: ["Online.Release.1.26"],
        DevelopmentAvailability: 2);
}
