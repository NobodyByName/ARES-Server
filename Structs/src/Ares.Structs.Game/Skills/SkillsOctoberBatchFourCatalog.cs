using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// Verified cooked persistence properties for an extracted October <c>CharacterSkill</c> data asset
/// (<c>DA_Persistence_CharacterSkill*</c>) in batch 4.
/// </summary>
public sealed record SkillsOctoberBatchFourDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified October character skill persistence definitions (batch 4) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five assets decoded with <c>schemaStatus: complete</c>.
/// </summary>
public static class SkillsOctoberBatchFourCatalog
{
    /// <summary><c>DA_Persistence_CharacterSkillEncumberedSprinting</c>.</summary>
    public static SkillsOctoberBatchFourDefinition EncumberedSprinting { get; } = new(
        Name: "DA_Persistence_CharacterSkillEncumberedSprinting",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillEncumberedSprinting",
        IdentifierTag: "Online.Skills.EncumberedSprinting",
        AssetId: -2089305208);

    /// <summary><c>DA_Persistence_CharacterSkillExhaustedStateExitThreshold_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition ExhaustedStateExitThresholdOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillExhaustedStateExitThreshold_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillExhaustedStateExitThreshold_OctTree",
        IdentifierTag: "Online.Skills.OctTree.ExhaustedStateExitThreshold",
        AssetId: -483126474);

    /// <summary><c>DA_Persistence_CharacterSkillExpertScavenging</c>.</summary>
    public static SkillsOctoberBatchFourDefinition ExpertScavenging { get; } = new(
        Name: "DA_Persistence_CharacterSkillExpertScavenging",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillExpertScavenging",
        IdentifierTag: "Online.Skills.ExpertScavenging",
        AssetId: 1469815446);

    /// <summary><c>DA_Persistence_CharacterSkillFallDamage_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FallDamageOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillFallDamage_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFallDamage_OctTree",
        IdentifierTag: "Online.Skills.OctTree.FallDamage",
        AssetId: 1928027271);

    /// <summary><c>DA_Persistence_CharacterSkillFallHeightGrabIncrease</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FallHeightGrabIncrease { get; } = new(
        Name: "DA_Persistence_CharacterSkillFallHeightGrabIncrease",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFallHeightGrabIncrease",
        IdentifierTag: "Online.Skills.FallHeightGrabIncrease",
        AssetId: -1064341174);

    /// <summary><c>DA_Persistence_CharacterSkillFallRecoveryDuration</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FallRecoveryDuration { get; } = new(
        Name: "DA_Persistence_CharacterSkillFallRecoveryDuration",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFallRecoveryDuration",
        IdentifierTag: "Online.Skills.FallRecoveryDuration",
        AssetId: -2112598482);

    /// <summary><c>DA_Persistence_CharacterSkillFieldCraftFind_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FieldCraftFindOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillFieldCraftFind_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFieldCraftFind_OctTree",
        IdentifierTag: "Online.Skills.OctTree.FieldCraftFind",
        AssetId: -2125635263);

    /// <summary><c>DA_Persistence_CharacterSkillFieldRepair</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FieldRepair { get; } = new(
        Name: "DA_Persistence_CharacterSkillFieldRepair",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFieldRepair",
        IdentifierTag: "Online.Skills.FieldRepair",
        AssetId: -1121297113);

    /// <summary><c>DA_Persistence_CharacterSkillFirearmBash</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FirearmBash { get; } = new(
        Name: "DA_Persistence_CharacterSkillFirearmBash",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFirearmBash",
        IdentifierTag: "Online.Skills.FirearmBash",
        AssetId: 515215214);

    /// <summary><c>DA_Persistence_CharacterSkillFlowState</c>.</summary>
    public static SkillsOctoberBatchFourDefinition FlowState { get; } = new(
        Name: "DA_Persistence_CharacterSkillFlowState",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillFlowState",
        IdentifierTag: "Online.Skills.FlowState",
        AssetId: -317896732);

    /// <summary><c>DA_Persistence_CharacterSkillHealingStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition HealingStaminaRegenOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillHealingStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillHealingStaminaRegen_OctTree",
        IdentifierTag: "Online.Skills.OctTree.HealingStaminaRegen",
        AssetId: 1726091706);

    /// <summary><c>DA_Persistence_CharacterSkillHealthRegen_OctTree</c> (tag differs from asset name).</summary>
    public static SkillsOctoberBatchFourDefinition HealthRegenOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillHealthRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillHealthRegen_OctTree",
        IdentifierTag: "Online.Skills.OctTree.CriticalHealthRegen",
        AssetId: -1304868535);

    /// <summary><c>DA_Persistence_CharacterSkillJuggernaut</c>.</summary>
    public static SkillsOctoberBatchFourDefinition Juggernaut { get; } = new(
        Name: "DA_Persistence_CharacterSkillJuggernaut",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillJuggernaut",
        IdentifierTag: "Online.Skills.Juggernaut",
        AssetId: 1633226759);

    /// <summary><c>DA_Persistence_CharacterSkillLevelTwoBreach_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition LevelTwoBreachOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillLevelTwoBreach_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillLevelTwoBreach_OctTree",
        IdentifierTag: "Online.Skills.OctTree.LevelTwoBreach",
        AssetId: -2018163808);

    /// <summary><c>DA_Persistence_CharacterSkillLootRevealSpeed_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition LootRevealSpeedOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillLootRevealSpeed_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillLootRevealSpeed_OctTree",
        IdentifierTag: "Online.Skills.OctTree.LootRevealSpeed",
        AssetId: 2049586604);

    /// <summary><c>DA_Persistence_CharacterSkillMaxStamina_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition MaxStaminaOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillMaxStamina_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillMaxStamina_OctTree",
        IdentifierTag: "Online.Skills.OctTree.MaxStamina",
        AssetId: -2048145532);

    /// <summary><c>DA_Persistence_CharacterSkillMeleeDamageToDrones_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition MeleeDamageToDronesOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillMeleeDamageToDrones_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillMeleeDamageToDrones_OctTree",
        IdentifierTag: "Online.Skills.OctTree.MeleeDamageToDrones",
        AssetId: 1246063595);

    /// <summary><c>DA_Persistence_CharacterSkillMeleeStaminaCost_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition MeleeStaminaCostOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillMeleeStaminaCost_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillMeleeStaminaCost_OctTree",
        IdentifierTag: "Online.Skills.OctTree.MeleeStaminaCost",
        AssetId: -125505583);

    /// <summary><c>DA_Persistence_CharacterSkillMineDisarm_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition MineDisarmOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillMineDisarm_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillMineDisarm_OctTree",
        IdentifierTag: "Online.Skills.OctTree.MineDisarm",
        AssetId: 548030945);

    /// <summary><c>DA_Persistence_CharacterSkillNaturalAdrenalineShot</c>.</summary>
    public static SkillsOctoberBatchFourDefinition NaturalAdrenalineShot { get; } = new(
        Name: "DA_Persistence_CharacterSkillNaturalAdrenalineShot",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillNaturalAdrenalineShot",
        IdentifierTag: "Online.Skills.NaturalAdrenalineShot",
        AssetId: -301309810);

    /// <summary><c>DA_Persistence_CharacterSkillNinjaRoll</c>.</summary>
    public static SkillsOctoberBatchFourDefinition NinjaRoll { get; } = new(
        Name: "DA_Persistence_CharacterSkillNinjaRoll",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillNinjaRoll",
        IdentifierTag: "Online.Skills.NinjaRoll",
        AssetId: 1910098711);

    /// <summary><c>DA_Persistence_CharacterSkillOverencumberedStaminaRegen_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition OverencumberedStaminaRegenOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillOverencumberedStaminaRegen_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillOverencumberedStaminaRegen_OctTree",
        IdentifierTag: "Online.Skills.OctTree.OverencumberedStaminaRegen",
        AssetId: 669728748);

    /// <summary><c>DA_Persistence_CharacterSkillRecoveryRollHeight_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition RecoveryRollHeightOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillRecoveryRollHeight_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillRecoveryRollHeight_OctTree",
        IdentifierTag: "Online.Skills.OctTree.RecoveryRollHeight",
        AssetId: -463940172);

    /// <summary><c>DA_Persistence_CharacterSkillRecoveryRollWindow_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition RecoveryRollWindowOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillRecoveryRollWindow_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillRecoveryRollWindow_OctTree",
        IdentifierTag: "Online.Skills.OctTree.RecoveryRollWindow",
        AssetId: -555120594);

    /// <summary><c>DA_Persistence_CharacterSkillReducedDBNODamage_OctTree</c>.</summary>
    public static SkillsOctoberBatchFourDefinition ReducedDBNODamageOctTree { get; } = new(
        Name: "DA_Persistence_CharacterSkillReducedDBNODamage_OctTree",
        DataAssetPackage: "/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkillReducedDBNODamage_OctTree",
        IdentifierTag: "Online.Skills.OctTree.ReducedDBNODamage",
        AssetId: 1521617800);

    /// <summary>All twenty-five extracted October character skill persistence definitions in batch 4.</summary>
    public static ImmutableArray<SkillsOctoberBatchFourDefinition> All { get; } = [
        EncumberedSprinting,
        ExhaustedStateExitThresholdOctTree,
        ExpertScavenging,
        FallDamageOctTree,
        FallHeightGrabIncrease,
        FallRecoveryDuration,
        FieldCraftFindOctTree,
        FieldRepair,
        FirearmBash,
        FlowState,
        HealingStaminaRegenOctTree,
        HealthRegenOctTree,
        Juggernaut,
        LevelTwoBreachOctTree,
        LootRevealSpeedOctTree,
        MaxStaminaOctTree,
        MeleeDamageToDronesOctTree,
        MeleeStaminaCostOctTree,
        MineDisarmOctTree,
        NaturalAdrenalineShot,
        NinjaRoll,
        OverencumberedStaminaRegenOctTree,
        RecoveryRollHeightOctTree,
        RecoveryRollWindowOctTree,
        ReducedDBNODamageOctTree,
    ];
}
