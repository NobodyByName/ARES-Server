using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// Verified cooked properties for an extracted October skill-tree <c>CharacterSkillDataAsset</c> in batch 3.
/// Fields absent from an asset remain explicitly <c>null</c>.
/// </summary>
public sealed record SkillsOctoberBatch3SkillDefinition(
    string Name,
    string DataAssetPackage,
    string GameplayEffectPath,
    int? MaxLevel,
    int SkillCategory,
    int BelongsToSkillTreeVersion,
    string PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked properties for an extracted October skill-tree <c>PersistenceDataAsset</c> in batch 3.
/// </summary>
public sealed record SkillsOctoberBatch3PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified October character skill and persistence definitions (batch 3: 7 skills + 18 persistence assets)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent fields remain explicitly <c>null</c>.
/// </summary>
public static class SkillsOctoberBatch3Catalog
{
    /// <summary><c>DA_CharacterSkill_SuperFieldCrafting</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition SuperFieldCrafting { get; } = new(
        Name: "DA_CharacterSkill_SuperFieldCrafting",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_SuperFieldCrafting",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/October/GE_CharacterSkill_SuperFieldCrafting.GE_CharacterSkill_SuperFieldCrafting_C",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillSuperFieldCrafting.DA_Persistence_CharacterSkillSuperFieldCrafting",
        Tags: ["Online.Release.2.0"],
        DevelopmentAvailability: 2);

    /// <summary><c>DA_CharacterSkill_TraversalStaminaCost_OctTree</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition TraversalStaminaCostOctTree { get; } = new(
        Name: "DA_CharacterSkill_TraversalStaminaCost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_TraversalStaminaCost_OctTree",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/GE_CharacterSkill_TraversalStaminaCost.GE_CharacterSkill_TraversalStaminaCost_C",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillTraversalStaminaCost_OctTree.DA_Persistence_CharacterSkillTraversalStaminaCost_OctTree",
        Tags: ["Online.Release.Base"],
        DevelopmentAvailability: 2);

    /// <summary><c>DA_CharacterSkill_UnlockFieldCraft_OctTree</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition UnlockFieldCraftOctTree { get; } = new(
        Name: "DA_CharacterSkill_UnlockFieldCraft_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_UnlockFieldCraft_OctTree",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/TT2/GE_CharacterSkill_UnlockFieldCraft.GE_CharacterSkill_UnlockFieldCraft_C",
        MaxLevel: null,
        SkillCategory: 2,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillUnlockFieldCraft_OctTree.DA_Persistence_CharacterSkillUnlockFieldCraft_OctTree",
        Tags: ["Online.Release.Base"],
        DevelopmentAvailability: 2);

    /// <summary><c>DA_CharacterSkill_VaultSpring_OctTree</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition VaultSpringOctTree { get; } = new(
        Name: "DA_CharacterSkill_VaultSpring_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_VaultSpring_OctTree",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/TT2/GE_CharacterSkill_VaultSpring.GE_CharacterSkill_VaultSpring_C",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillVaultSpring_OctTree.DA_Persistence_CharacterSkillVaultSpring_OctTree",
        Tags: ["Online.Release.Base"],
        DevelopmentAvailability: 2);

    /// <summary><c>DA_CharacterSkill_WalkingStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition WalkingStaminaRegenOctTree { get; } = new(
        Name: "DA_CharacterSkill_WalkingStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_WalkingStaminaRegen_OctTree",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/TT2/GE_CharacterSkill_WalkingStaminaRecharge.GE_CharacterSkill_WalkingStaminaRecharge_C",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillWalkingRegeneratesMoreStamina_OctTree.DA_Persistence_CharacterSkillWalkingRegeneratesMoreStamina_OctTree",
        Tags: ["Online.Release.Base"],
        DevelopmentAvailability: 2);

    /// <summary><c>DA_CharacterSkill_WallClimb</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition WallClimb { get; } = new(
        Name: "DA_CharacterSkill_WallClimb",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_WallClimb",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/October/GE_CharacterSkill_WallClimb.GE_CharacterSkill_WallClimb_C",
        MaxLevel: null,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillWallClimb.DA_Persistence_CharacterSkillWallClimb",
        Tags: ["Online.Release.2.0"],
        DevelopmentAvailability: 2);

    /// <summary><c>DA_CharacterSkill_WallLeapDistance_OctTree</c>.</summary>
    public static SkillsOctoberBatch3SkillDefinition WallLeapDistanceOctTree { get; } = new(
        Name: "DA_CharacterSkill_WallLeapDistance_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_CharacterSkill_WallLeapDistance_OctTree",
        GameplayEffectPath: "/Game/Pioneer/CharacterSkills/TT2/GE_CharacterSkill_WallLeapDistance.GE_CharacterSkill_WallLeapDistance_C",
        MaxLevel: 5,
        SkillCategory: 1,
        BelongsToSkillTreeVersion: 2,
        PersistenceDataAssetPath: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillWallLeapDistance_OctTree.DA_Persistence_CharacterSkillWallLeapDistance_OctTree",
        Tags: ["Online.Release.Base"],
        DevelopmentAvailability: 2);

    /// <summary>All 7 extracted <c>CharacterSkillDataAsset</c> entries in batch 3.</summary>
    public static ImmutableArray<SkillsOctoberBatch3SkillDefinition> AllSkills { get; } = [
        SuperFieldCrafting,
        TraversalStaminaCostOctTree,
        UnlockFieldCraftOctTree,
        VaultSpringOctTree,
        WalkingStaminaRegenOctTree,
        WallClimb,
        WallLeapDistanceOctTree,
    ];

    /// <summary><c>DA_Persistence_CharacterSkillArmorBreakFreeDodgeRoll_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceArmorBreakFreeDodgeRollOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillArmorBreakFreeDodgeRoll_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillArmorBreakFreeDodgeRoll_OctTree",
        IdentifierTag: "Online.Skills.OctTree.ArmorBreakFreeDodgeRoll",
        AssetId: -1103684401);

    /// <summary><c>DA_Persistence_CharacterSkillArmorSpeedCompensation_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceArmorSpeedCompensationOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillArmorSpeedCompensation_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillArmorSpeedCompensation_OctTree",
        IdentifierTag: "Online.Skills.OctTree.ArmorSpeedReduction",
        AssetId: -1912265899);

    /// <summary><c>DA_Persistence_CharacterSkillBonusFieldCraftRecipes_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceBonusFieldCraftRecipesOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillBonusFieldCraftRecipes_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillBonusFieldCraftRecipes_OctTree",
        IdentifierTag: "Online.Skills.OctTree.BonusFieldCraftRecipes",
        AssetId: 905837212);

    /// <summary><c>DA_Persistence_CharacterSkillBreachGift_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceBreachGiftOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillBreachGift_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillBreachGift_OctTree",
        IdentifierTag: "Online.Skills.OctTree.BreachGeneratesResources",
        AssetId: -114782801);

    /// <summary><c>DA_Persistence_CharacterSkillBreachSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceBreachSpeedOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillBreachSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillBreachSpeed_OctTree",
        IdentifierTag: "Online.Skills.OctTree.BreachSpeed",
        AssetId: -264583607);

    /// <summary><c>DA_Persistence_CharacterSkillBreachVolume_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceBreachVolumeOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillBreachVolume_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillBreachVolume_OctTree",
        IdentifierTag: "Online.Skills.OctTree.BreachVolume",
        AssetId: 1895741136);

    /// <summary><c>DA_Persistence_CharacterSkillCarryableVaulting</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceCarryableVaulting { get; } = new(
        Name: "DA_Persistence_CharacterSkillCarryableVaulting",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillCarryableVaulting",
        IdentifierTag: "Online.Skills.CarryableVaulting",
        AssetId: 1974512097);

    /// <summary><c>DA_Persistence_CharacterSkillCarryWeightIncrease_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceCarryWeightIncreaseOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillCarryWeightIncrease_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillCarryWeightIncrease_OctTree",
        IdentifierTag: "Online.Skills.OctTree.CarryWeightIncrease",
        AssetId: -854229429);

    /// <summary><c>DA_Persistence_CharacterSkillClimbSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceClimbSpeedOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillClimbSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillClimbSpeed_OctTree",
        IdentifierTag: "Online.Skills.OctTree.ClimbSpeed",
        AssetId: -953042403);

    /// <summary><c>DA_Persistence_CharacterSkillCrouchedStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceCrouchedStaminaRegenOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillCrouchedStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillCrouchedStaminaRegen_OctTree",
        IdentifierTag: "Online.Skills.OctTree.CrouchedStaminaRegen",
        AssetId: 798512401);

    /// <summary><c>DA_Persistence_CharacterSkillCrouchSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceCrouchSpeedOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillCrouchSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillCrouchSpeed_OctTree",
        IdentifierTag: "Online.Skills.OctTree.CrouchSpeed",
        AssetId: 1696484893);

    /// <summary><c>DA_Persistence_CharacterSkillDamageStaminaBoost_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceDamageStaminaBoostOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillDamageStaminaBoost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillDamageStaminaBoost_OctTree",
        IdentifierTag: "Online.Skills.OctTree.DamageStaminaBoost",
        AssetId: -906203108);

    /// <summary><c>DA_Persistence_CharacterSkillDBNOBleedRate_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceDbnoBleedRateOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillDBNOBleedRate_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillDBNOBleedRate_OctTree",
        IdentifierTag: "Online.Skills.OctTree.DBNOBleedRate",
        AssetId: 2045705921);

    /// <summary><c>DA_Persistence_CharacterSkillDBNOMovementSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceDbnoMovementSpeedOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillDBNOMovementSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillDBNOMovementSpeed_OctTree",
        IdentifierTag: "Online.Skills.OctTree.DBNOMovementSpeed",
        AssetId: -1411817579);

    /// <summary><c>DA_Persistence_CharacterSkillDisableExhaustedVault_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceDisableExhaustedVaultOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillDisableExhaustedVault_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillDisableExhaustedVault_OctTree",
        IdentifierTag: "Online.Skills.OctTree.DisableExhaustedVault",
        AssetId: -285853040);

    /// <summary><c>DA_Persistence_CharacterSkillDodgeRollStaminaCost_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceDodgeRollStaminaCostOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillDodgeRollStaminaCost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillDodgeRollStaminaCost_OctTree",
        IdentifierTag: "Online.Skills.OctTree.DodgeRollStaminaCost",
        AssetId: -288875348);

    /// <summary><c>DA_Persistence_CharacterSkillDoubleLootReveal_OctTree</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceDoubleLootRevealOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillDoubleLootReveal_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillDoubleLootReveal_OctTree",
        IdentifierTag: "Online.Skills.OctTree.DoubleLootReveal",
        AssetId: 1636480051);

    /// <summary><c>DA_Persistence_CharacterSkillEncumberedMoveSpeed</c>.</summary>
    public static SkillsOctoberBatch3PersistenceDefinition PersistenceEncumberedMoveSpeed { get; } = new(
        Name: "DA_Persistence_CharacterSkillEncumberedMoveSpeed",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillEncumberedMoveSpeed",
        IdentifierTag: "Online.Skills.EncumberedMoveSpeed",
        AssetId: 1818452723);

    /// <summary>All 18 extracted <c>PersistenceDataAsset</c> entries in batch 3.</summary>
    public static ImmutableArray<SkillsOctoberBatch3PersistenceDefinition> AllPersistence { get; } = [
        PersistenceArmorBreakFreeDodgeRollOctTree,
        PersistenceArmorSpeedCompensationOctTree,
        PersistenceBonusFieldCraftRecipesOctTree,
        PersistenceBreachGiftOctTree,
        PersistenceBreachSpeedOctTree,
        PersistenceBreachVolumeOctTree,
        PersistenceCarryableVaulting,
        PersistenceCarryWeightIncreaseOctTree,
        PersistenceClimbSpeedOctTree,
        PersistenceCrouchedStaminaRegenOctTree,
        PersistenceCrouchSpeedOctTree,
        PersistenceDamageStaminaBoostOctTree,
        PersistenceDbnoBleedRateOctTree,
        PersistenceDbnoMovementSpeedOctTree,
        PersistenceDisableExhaustedVaultOctTree,
        PersistenceDodgeRollStaminaCostOctTree,
        PersistenceDoubleLootRevealOctTree,
        PersistenceEncumberedMoveSpeed,
    ];
}
