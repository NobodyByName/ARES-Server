using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 3.</summary>
public sealed record UiMetaDataBatch3LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Errored outer UI metadata export left undecoded in UI metadata batch 3.</summary>
public sealed record UiMetaDataBatch3OuterErrorDefinition(string PackagePath, string AssetName, string SchemaStatus, string? Properties);

/// <summary>Promotion group metadata item from <c>DA_MetaData_PromotionGroups</c>.</summary>
public sealed record UiMetaDataBatch3PromotionGroupItem(string ExportName, UiMetaDataBatch3LocalizedString? DisplayName, int? Color, string? IconPath);

/// <summary>Quest image metadata item from <c>DA_MetaData_QuestImages</c>.</summary>
public sealed record UiMetaDataBatch3QuestImageItem(string ExportName, string? PersistenceDataAssetPath, string? BigImagePath, string? CollapsedImagePath);

/// <summary>Onboarding data definition from <c>DA_OnboardingData</c>.</summary>
public sealed record UiMetaDataBatch3OnboardingDefinition(string PackagePath, string AssetName, int SlideCount, string? Slides, string? DismissInputActionPath);

/// <summary>Progression bucket metadata item from <c>DA_ProgressionMetaData</c>.</summary>
public sealed record UiMetaDataBatch3ProgressionBucketItem(string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch3LocalizedString? BucketName);

/// <summary>Progression category metadata item from <c>DA_ProgressionMetaData</c>.</summary>
public sealed record UiMetaDataBatch3ProgressionCategoryItem(string ExportName, int? BucketType, UiMetaDataBatch3LocalizedString? CategoryName);

/// <summary>Quest enemy parameter group metadata item from <c>DA_QuestEnemyParameterGroups</c>.</summary>
public sealed record UiMetaDataBatch3QuestEnemyParameterGroupItem(string ExportName, string? GroupTag, int? GroupType, string? GroupName, string? GroupDescription);

/// <summary>Quest objective definition metadata item from <c>DA_QuestObjectiveMetaData</c>.</summary>
public sealed record UiMetaDataBatch3QuestObjectiveItem(string ExportName, string? ObjectiveDefinitionClassPath, UiMetaDataBatch3LocalizedString? ObjectiveDescriptionTemplate);

/// <summary>Purpose-keyed text entry from <c>DA_QuestObjectiveParameterMetadata</c>.</summary>
public sealed record UiMetaDataBatch3QuestObjectiveParameterText(string? TextPurpose, UiMetaDataBatch3LocalizedString? Text);

/// <summary>Quest objective parameter metadata item from <c>DA_QuestObjectiveParameterMetadata</c>.</summary>
public sealed record UiMetaDataBatch3QuestObjectiveParameterItem(string ExportName, string? AssetPath, ImmutableArray<UiMetaDataBatch3QuestObjectiveParameterText> Texts);

/// <summary>Score metadata item from <c>DA_ScoreMetaData</c>.</summary>
public sealed record UiMetaDataBatch3ScoreItem(string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch3LocalizedString? ScoreDescription);

/// <summary>Session modifier metadata item from <c>DA_SessionModifierMetaData</c>.</summary>
public sealed record UiMetaDataBatch3SessionModifierItem(string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch3LocalizedString? Description);

/// <summary>Weapon targeting metadata item from <c>DA_WeaponTargetingMetaData</c>.</summary>
public sealed record UiMetaDataBatch3WeaponTargetingItem(string ExportName, UiMetaDataBatch3LocalizedString? WeaponTargetingName);

/// <summary>Info modal FAQ subsection from <c>DA_UIMetaData_InfoModal_MapRotation</c>.</summary>
public sealed record UiMetaDataBatch3InfoModalSubSection(UiMetaDataBatch3LocalizedString? Header, UiMetaDataBatch3LocalizedString? Body);

/// <summary>Info modal metadata item from <c>DA_UIMetaData_InfoModal_MapRotation</c>.</summary>
public sealed record UiMetaDataBatch3InfoModalItem(string ExportName, string? Type, UiMetaDataBatch3LocalizedString? Header, UiMetaDataBatch3LocalizedString? Body, ImmutableArray<UiMetaDataBatch3InfoModalSubSection> SubSections, string? ImagePath, double? FocalPointX, double? FocalPointY);

/// <summary>Gameplay tag query extracted verbatim from an inventory filter metadata item.</summary>
public sealed record UiMetaDataBatch3FilterQuery(ImmutableArray<string> TagDictionary, ImmutableArray<int> QueryTokenStream, string? AutoDescription);

/// <summary>Inventory filter metadata package entry in UI metadata batch 3.</summary>
public sealed record UiMetaDataBatch3InventoryFilterItem(string PackagePath, string OuterAssetName, string OuterSchemaStatus, string? OuterProperties, string InnerExportName, string? InventoryFilterTag, UiMetaDataBatch3LocalizedString? DisplayName, string? IconPath, UiMetaDataBatch3FilterQuery? FilterQuery);

/// <summary>
/// Verified UI metadata definitions (batch 3) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 474 exports under
/// <c>/Game/Pioneer/UI/MetaData/</c> (450 <c>complete</c> exports, 23 undecoded outer
/// <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors, and 1 undecoded outer
/// <c>/Script/EmbarkUI.UIMetaDataRepository</c> error left explicitly <see langword="null"/>).
/// </summary>
public static class UiMetaDataBatchThreeCatalog
{
    private const string UiMetaDataSchemaError =
        "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";
    private const string UiMetaDataRepositorySchemaError =
        "error: No property chain is known for /Script/EmbarkUI.UIMetaDataRepository";

    /// <summary>All 24 undecoded outer UI metadata exports in batch 3 (23 UIMetaDataAsset + 1 UIMetaDataRepository).</summary>
    public static ImmutableArray<UiMetaDataBatch3OuterErrorDefinition> OuterErrors { get; } = [
        new("/Game/Pioneer/UI/MetaData/DA_MetaData_PromotionGroups", "DA_MetaData_PromotionGroups", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_MetaData_QuestImages", "DA_MetaData_QuestImages", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_ProgressionMetaData", "DA_ProgressionMetaData", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_QuestEnemyParameterGroups", "DA_QuestEnemyParameterGroups", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_QuestObjectiveMetaData", "DA_QuestObjectiveMetaData", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_QuestObjectiveParameterMetadata", "DA_QuestObjectiveParameterMetadata", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_ScoreMetaData", "DA_ScoreMetaData", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_SessionModifierMetaData", "DA_SessionModifierMetaData", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_UIMetaDataRepository", "DA_UIMetaDataRepository", UiMetaDataRepositorySchemaError, null),
        new("/Game/Pioneer/UI/MetaData/DA_WeaponTargetingMetaData", "DA_WeaponTargetingMetaData", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InfoModal/DA_UIMetaData_InfoModal_MapRotation", "DA_UIMetaData_InfoModal_MapRotation", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_All", "DA_UIMetaData_InventoryFilter_All", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Ammo", "DA_UIMetaData_InventoryFilter_Ammo", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Armor", "DA_UIMetaData_InventoryFilter_Armor", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Augment", "DA_UIMetaData_InventoryFilter_Augment", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Beds", "DA_UIMetaData_InventoryFilter_Beds", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Crafting", "DA_UIMetaData_InventoryFilter_Crafting", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Decoration", "DA_UIMetaData_InventoryFilter_Decoration", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Keys", "DA_UIMetaData_InventoryFilter_Keys", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Lighting", "DA_UIMetaData_InventoryFilter_Lighting", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Misc", "DA_UIMetaData_InventoryFilter_Misc", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Mods", "DA_UIMetaData_InventoryFilter_Mods", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Seating", "DA_UIMetaData_InventoryFilter_Seating", UiMetaDataSchemaError, null),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Storage", "DA_UIMetaData_InventoryFilter_Storage", UiMetaDataSchemaError, null),
    ];

    /// <summary>All 5 items from <c>DA_MetaData_PromotionGroups</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3PromotionGroupItem> PromotionGroups { get; } = [
        new("UIPromotionGroupMetaDataItem_0", new("/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend", "ID_LEADERBOARDS_PROMOTION_2X", null), 21, "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Up-DoubleArrow.T_UI_Icon_System_Up-DoubleArrow"),
        new("UIPromotionGroupMetaDataItem_1", new("/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend", "ID_LEADERBOARDS_PROMOTION", null), 1, "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Up-Arrow.T_UI_Icon_System_Up-Arrow"),
        new("UIPromotionGroupMetaDataItem_2", new("/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend", "ID_LEADERBOARDS_RANK_UNCHANGED", null), 17, "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Dash.T_UI_Icon_System_Dash"),
        new("UIPromotionGroupMetaDataItem_3", new("/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend", "ID_LEADERBOARDS_DEMOTION", null), 2, "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Down-Arrow.T_UI_Icon_System_Down-Arrow"),
        new("UIPromotionGroupMetaDataItem_4", new("/Game/Pioneer/UI/Localization/ST_Mastery.ST_Mastery", "ID_MASTERY_LEADERBOARDS_3X_PROMOTION", null), 6, "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Up-TripleArrow.T_UI_Icon_System_Up-TripleArrow"),
    ];

    /// <summary>All 301 items from <c>DA_MetaData_QuestImages</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3QuestImageItem> QuestImages { get; } = [
        new("UIQuestImageMetaDataItem_0", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_LockerRoom_Big.T_UI_LockerRoom_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_LockerRoom_Collapsed.T_UI_LockerRoom_Collapsed"),
        new("UIQuestImageMetaDataItem_1", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_AbandonedRaiderCache.Activity_Images_AbandonedRaiderCache", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_AbandonedRaiderCache.Activity_Images_AbandonedRaiderCache"),
        new("UIQuestImageMetaDataItem_10", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_ForestExploration_Big.T_UI_ForestExploration_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_ForestExploration_Collapsed.T_UI_ForestExploration_Collapsed"),
        new("UIQuestImageMetaDataItem_100", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_KeepingTheMemory.T_UI_KeepingTheMemory", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_KeepingTheMemory.T_UI_KeepingTheMemory"),
        new("UIQuestImageMetaDataItem_101", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_LootMedicalAreas.T_UI_LootMedicalAreas", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_LootMedicalAreas.T_UI_LootMedicalAreas"),
        new("UIQuestImageMetaDataItem_102", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_MajorsFootlocker.T_UI_MajorsFootlocker", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_MajorsFootlocker.T_UI_MajorsFootlocker"),
        new("UIQuestImageMetaDataItem_103", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_MarkedForDeath.T_UI_MarkedForDeath", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_MarkedForDeath.T_UI_MarkedForDeath"),
        new("UIQuestImageMetaDataItem_104", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_MarketCorrection.T_UI_MarketCorrection", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_MarketCorrection.T_UI_MarketCorrection"),
        new("UIQuestImageMetaDataItem_105", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingARCAlloy.T_UI_OnboardingARCAlloy", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingARCAlloy.T_UI_OnboardingARCAlloy"),
        new("UIQuestImageMetaDataItem_106", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingFieldDepotAntennas.T_UI_OnboardingFieldDepotAntennas", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingFieldDepotAntennas.T_UI_OnboardingFieldDepotAntennas"),
        new("UIQuestImageMetaDataItem_107", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingLootAreas.T_UI_OnboardingLootAreas", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingLootAreas.T_UI_OnboardingLootAreas"),
        new("UIQuestImageMetaDataItem_108", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingRecycling.T_UI_OnboardingRecycling", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_OnboardingRecycling.T_UI_OnboardingRecycling"),
        new("UIQuestImageMetaDataItem_109", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_PlaceLidarScanners.T_UI_PlaceLidarScanners", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_PlaceLidarScanners.T_UI_PlaceLidarScanners"),
        new("UIQuestImageMetaDataItem_11", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_ForestSqouting_Big.T_UI_ForestSqouting_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_ForestSqouting_Collapsed.T_UI_ForestSqouting_Collapsed"),
        new("UIQuestImageMetaDataItem_110", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_SearchVictoryRidge.T_UI_SearchVictoryRidge", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_SearchVictoryRidge.T_UI_SearchVictoryRidge"),
        new("UIQuestImageMetaDataItem_111", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StellaMontis_1.T_UI_StellaMontis_1", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StellaMontis_1.T_UI_StellaMontis_1"),
        new("UIQuestImageMetaDataItem_112", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StellaMontis_2.T_UI_StellaMontis_2", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StellaMontis_2.T_UI_StellaMontis_2"),
        new("UIQuestImageMetaDataItem_113", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StellaMontis_3.T_UI_StellaMontis_3", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StellaMontis_3.T_UI_StellaMontis_3"),
        new("UIQuestImageMetaDataItem_114", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StraightRecord.T_UI_StraightRecord", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_StraightRecord.T_UI_StraightRecord"),
        new("UIQuestImageMetaDataItem_115", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_SymbolOfUnification.T_UI_SymbolOfUnification", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_SymbolOfUnification.T_UI_SymbolOfUnification"),
        new("UIQuestImageMetaDataItem_116", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Default_NoImage.T_UI_Trials_Default_NoImage", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Default_NoImage.T_UI_Trials_Default_NoImage"),
        new("UIQuestImageMetaDataItem_117", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamage-Rocketeers.T_UI_TrialsDamage-Rocketeers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamage-Rocketeers.T_UI_TrialsDamage-Rocketeers"),
        new("UIQuestImageMetaDataItem_118", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamage-Wasps.T_UI_TrialsDamage-Wasps", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamage-Wasps.T_UI_TrialsDamage-Wasps"),
        new("UIQuestImageMetaDataItem_119", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageAnyARCEnemy.T_UI_TrialsDamageAnyARCEnemy", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageAnyARCEnemy.T_UI_TrialsDamageAnyARCEnemy"),
        new("UIQuestImageMetaDataItem_12", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Hatch_Big.T_UI_Hatch_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Hatch_Collapsed.T_UI_Hatch_Collapsed"),
        new("UIQuestImageMetaDataItem_120", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageBastions.T_UI_TrialsDamageBastions", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageBastions.T_UI_TrialsDamageBastions"),
        new("UIQuestImageMetaDataItem_121", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageFlyingARC.T_UI_TrialsDamageFlyingARC", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageFlyingARC.T_UI_TrialsDamageFlyingARC"),
        new("UIQuestImageMetaDataItem_122", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageGroundBasedARC.T_UI_TrialsDamageGroundBasedARC", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageGroundBasedARC.T_UI_TrialsDamageGroundBasedARC"),
        new("UIQuestImageMetaDataItem_123", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageHornets.T_UI_TrialsDamageHornets", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageHornets.T_UI_TrialsDamageHornets"),
        new("UIQuestImageMetaDataItem_124", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageLeapers.T_UI_TrialsDamageLeapers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageLeapers.T_UI_TrialsDamageLeapers"),
        new("UIQuestImageMetaDataItem_125", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageQueensOrMatriarchs.T_UI_TrialsDamageQueensOrMatriarchs", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageQueensOrMatriarchs.T_UI_TrialsDamageQueensOrMatriarchs"),
        new("UIQuestImageMetaDataItem_126", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDeliverCarriables.T_UI_TrialsDeliverCarriables", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDeliverCarriables.T_UI_TrialsDeliverCarriables"),
        new("UIQuestImageMetaDataItem_127", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyFireballs.T_UI_TrialsDestroyFireballs", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyFireballs.T_UI_TrialsDestroyFireballs"),
        new("UIQuestImageMetaDataItem_128", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyTicks.T_UI_TrialsDestroyTicks", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyTicks.T_UI_TrialsDestroyTicks"),
        new("UIQuestImageMetaDataItem_129", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyTicksFireballsPops.T_UI_TrialsDestroyTicksFireballsPops", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyTicksFireballsPops.T_UI_TrialsDestroyTicksFireballsPops"),
        new("UIQuestImageMetaDataItem_13", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_HidingFromDrone_Big.T_UI_HidingFromDrone_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_HidingFromDrone_Collapsed.T_UI_HidingFromDrone_Collapsed"),
        new("UIQuestImageMetaDataItem_130", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDownloadInfoHiddenBunker.T_UI_TrialsDownloadInfoHiddenBunker", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDownloadInfoHiddenBunker.T_UI_TrialsDownloadInfoHiddenBunker"),
        new("UIQuestImageMetaDataItem_131", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsHarvestPlants.T_UI_TrialsHarvestPlants", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsHarvestPlants.T_UI_TrialsHarvestPlants"),
        new("UIQuestImageMetaDataItem_132", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsKeepAirPurifiers.T_UI_TrialsKeepAirPurifiers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsKeepAirPurifiers.T_UI_TrialsKeepAirPurifiers"),
        new("UIQuestImageMetaDataItem_133", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsOpenARCProbes.T_UI_TrialsOpenARCProbes", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsOpenARCProbes.T_UI_TrialsOpenARCProbes"),
        new("UIQuestImageMetaDataItem_134", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSearchFirstWaveHusks.T_UI_TrialsSearchFirstWaveHusks", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSearchFirstWaveHusks.T_UI_TrialsSearchFirstWaveHusks"),
        new("UIQuestImageMetaDataItem_135", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSearchSupplyDrops.T_UI_TrialsSearchSupplyDrops", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSearchSupplyDrops.T_UI_TrialsSearchSupplyDrops"),
        new("UIQuestImageMetaDataItem_136", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsThermalRocksToxicSwamp.T_UI_TrialsThermalRocksToxicSwamp", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsThermalRocksToxicSwamp.T_UI_TrialsThermalRocksToxicSwamp"),
        new("UIQuestImageMetaDataItem_137", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyPops.T_UI_TrialsDestroyPops", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyPops.T_UI_TrialsDestroyPops"),
        new("UIQuestImageMetaDataItem_138", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageSnitches.T_UI_Trials_DamageSnitches", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageSnitches.T_UI_Trials_DamageSnitches"),
        new("UIQuestImageMetaDataItem_139", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_ANewTypeOfPlant.T_UI_ANewTypeOfPlant", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_ANewTypeOfPlant.T_UI_ANewTypeOfPlant"),
        new("UIQuestImageMetaDataItem_14", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_HatchOpening_Big.T_UI_HatchOpening_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_HatchOpening_Collapsed.T_UI_HatchOpening_Collapsed"),
        new("UIQuestImageMetaDataItem_140", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_ArmoredTransport.T_UI_ArmoredTransport", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_ArmoredTransport.T_UI_ArmoredTransport"),
        new("UIQuestImageMetaDataItem_141", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_AToxicTrail.T_UI_AToxicTrail", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_AToxicTrail.T_UI_AToxicTrail"),
        new("UIQuestImageMetaDataItem_142", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_Bees.T_UI_Bees", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_Bees.T_UI_Bees"),
        new("UIQuestImageMetaDataItem_143", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_DecipheringTheData.T_UI_DecipheringTheData", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_DecipheringTheData.T_UI_DecipheringTheData"),
        new("UIQuestImageMetaDataItem_144", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_Groundbreaking.T_UI_Groundbreaking", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_Groundbreaking.T_UI_Groundbreaking"),
        new("UIQuestImageMetaDataItem_145", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_PavingTheWay.T_UI_PavingTheWay", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_PavingTheWay.T_UI_PavingTheWay"),
        new("UIQuestImageMetaDataItem_146", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_TheCleanDream.T_UI_TheCleanDream", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_TheCleanDream.T_UI_TheCleanDream"),
        new("UIQuestImageMetaDataItem_147", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_TheStenchOfCorruption.T_UI_TheStenchOfCorruption", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/T_UI_TheStenchOfCorruption.T_UI_TheStenchOfCorruption"),
        new("UIQuestImageMetaDataItem_148", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageShredder.T_UI_Trials_DamageShredder", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageShredder.T_UI_Trials_DamageShredder"),
        new("UIQuestImageMetaDataItem_149", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsFrozenRaiderCache.T_UI_TrialsFrozenRaiderCache", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsFrozenRaiderCache.T_UI_TrialsFrozenRaiderCache"),
        new("UIQuestImageMetaDataItem_15", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Launchbay_Big.T_UI_Launchbay_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Launchbay_Collapsed.T_UI_Launchbay_Collapsed"),
        new("UIQuestImageMetaDataItem_150", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSnowballRocketeer.T_UI_TrialsSnowballRocketeer", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSnowballRocketeer.T_UI_TrialsSnowballRocketeer"),
        new("UIQuestImageMetaDataItem_151", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSnowballBastion_556px.T_UI_TrialsSnowballBastion_556px", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsSnowballBastion_556px.T_UI_TrialsSnowballBastion_556px"),
        new("UIQuestImageMetaDataItem_152", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_Bastion.T_UI_Bastion", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_Bastion.T_UI_Bastion"),
        new("UIQuestImageMetaDataItem_153", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_DeafEars.T_UI_DeafEars", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_DeafEars.T_UI_DeafEars"),
        new("UIQuestImageMetaDataItem_154", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_OnTheMap.T_UI_OnTheMap", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_OnTheMap.T_UI_OnTheMap"),
        new("UIQuestImageMetaDataItem_155", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_PrimeSpecimen.T_UI_PrimeSpecimen", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_PrimeSpecimen.T_UI_PrimeSpecimen"),
        new("UIQuestImageMetaDataItem_156", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_Spotter.T_UI_Spotter", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_Spotter.T_UI_Spotter"),
        new("UIQuestImageMetaDataItem_157", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_WithAView.T_UI_WithAView", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Jan/T_UI_WithAView.T_UI_WithAView"),
        new("UIQuestImageMetaDataItem_158", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_ADeadEnd.T_UI_ADeadEnd", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_ADeadEnd.T_UI_ADeadEnd"),
        new("UIQuestImageMetaDataItem_159", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_ARisingTide.T_UI_ARisingTide", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_ARisingTide.T_UI_ARisingTide"),
        new("UIQuestImageMetaDataItem_16", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_LaunchTunnel_Big.T_UI_LaunchTunnel_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_LaunchTunnel_Collapsed.T_UI_LaunchTunnel_Collapsed"),
        new("UIQuestImageMetaDataItem_160", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_KeepingAnEyeOut.T_UI_KeepingAnEyeOut", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_KeepingAnEyeOut.T_UI_KeepingAnEyeOut"),
        new("UIQuestImageMetaDataItem_161", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_StableHousing.T_UI_StableHousing", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_StableHousing.T_UI_StableHousing"),
        new("UIQuestImageMetaDataItem_162", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_WorthYourSalt.T_UI_WorthYourSalt", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Feb/T_UI_WorthYourSalt.T_UI_WorthYourSalt"),
        new("UIQuestImageMetaDataItem_163", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchRaiderCache.T_UI_Trials_SearchRaiderCache", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchRaiderCache.T_UI_Trials_SearchRaiderCache"),
        new("UIQuestImageMetaDataItem_164", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageSpotter.T_UI_Trials_DamageSpotter", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageSpotter.T_UI_Trials_DamageSpotter"),
        new("UIQuestImageMetaDataItem_165", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageGroundBasedARC.T_UI_TrialsDamageGroundBasedARC", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDamageGroundBasedARC.T_UI_TrialsDamageGroundBasedARC"),
        new("UIQuestImageMetaDataItem_166", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArcSpaceport.T_UI_Trials_DamageFlyingArcSpaceport", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArcSpaceport.T_UI_Trials_DamageFlyingArcSpaceport"),
        new("UIQuestImageMetaDataItem_167", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainersBlueGateTunnels.T_UI_Trials_OpenContainersBlueGateTunnels", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainersBlueGateTunnels.T_UI_Trials_OpenContainersBlueGateTunnels"),
        new("UIQuestImageMetaDataItem_168", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcSwamp.T_UI_Trials_DamageArcSwamp", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcSwamp.T_UI_Trials_DamageArcSwamp"),
        new("UIQuestImageMetaDataItem_169", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearcContainersStellaMontis.T_UI_Trials_SearcContainersStellaMontis", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearcContainersStellaMontis.T_UI_Trials_SearcContainersStellaMontis"),
        new("UIQuestImageMetaDataItem_17", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_LockerRoom_Big.T_UI_LockerRoom_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_LockerRoom_Collapsed.T_UI_LockerRoom_Collapsed"),
        new("UIQuestImageMetaDataItem_170", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_GetHitElectroStorm.T_UI_Trials_GetHitElectroStorm", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_GetHitElectroStorm.T_UI_Trials_GetHitElectroStorm"),
        new("UIQuestImageMetaDataItem_171", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_LootBirdNest.T_UI_Trials_LootBirdNest", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_LootBirdNest.T_UI_Trials_LootBirdNest"),
        new("UIQuestImageMetaDataItem_172", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainersLockedGate.T_UI_Trials_OpenContainersLockedGate", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainersLockedGate.T_UI_Trials_OpenContainersLockedGate"),
        new("UIQuestImageMetaDataItem_173", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DisableMinesLockedGate.T_UI_Trials_DisableMinesLockedGate", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DisableMinesLockedGate.T_UI_Trials_DisableMinesLockedGate"),
        new("UIQuestImageMetaDataItem_174", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFireflies.T_UI_Trials_DamageFireflies", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFireflies.T_UI_Trials_DamageFireflies"),
        new("UIQuestImageMetaDataItem_175", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageComets.T_UI_Trials_DamageComets", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageComets.T_UI_Trials_DamageComets"),
        new("UIQuestImageMetaDataItem_176", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcOldTown.T_UI_Trials_DamageArcOldTown", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcOldTown.T_UI_Trials_DamageArcOldTown"),
        new("UIQuestImageMetaDataItem_177", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_ClamoringForAttention.T_UI_ClamoringForAttention", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_ClamoringForAttention.T_UI_ClamoringForAttention"),
        new("UIQuestImageMetaDataItem_178", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_DustOnTheWire.T_UI_DustOnTheWire", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_DustOnTheWire.T_UI_DustOnTheWire"),
        new("UIQuestImageMetaDataItem_179", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_FragmentedLogs.T_UI_FragmentedLogs", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_FragmentedLogs.T_UI_FragmentedLogs"),
        new("UIQuestImageMetaDataItem_18", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Map_Big.T_UI_Map_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Map_Collapsed.T_UI_Map_Collapsed"),
        new("UIQuestImageMetaDataItem_180", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_FurtiveMeetings.T_UI_FurtiveMeetings", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_FurtiveMeetings.T_UI_FurtiveMeetings"),
        new("UIQuestImageMetaDataItem_181", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_LastEntry.T_UI_LastEntry", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_LastEntry.T_UI_LastEntry"),
        new("UIQuestImageMetaDataItem_182", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_OutstandingBalance.T_UI_OutstandingBalance", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_OutstandingBalance.T_UI_OutstandingBalance"),
        new("UIQuestImageMetaDataItem_183", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_SettledInFull.T_UI_SettledInFull", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_SettledInFull.T_UI_SettledInFull"),
        new("UIQuestImageMetaDataItem_184", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_TestCase.T_UI_TestCase", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_TestCase.T_UI_TestCase"),
        new("UIQuestImageMetaDataItem_185", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_WakingTheGrid.T_UI_WakingTheGrid", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Mar/T_UI_WakingTheGrid.T_UI_WakingTheGrid"),
        new("UIQuestImageMetaDataItem_186", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageLaserRocketeer.T_UI_Trials_DamageLaserRocketeer", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageLaserRocketeer.T_UI_Trials_DamageLaserRocketeer"),
        new("UIQuestImageMetaDataItem_187", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_AWrenchInTheWorks.T_UI_AWrenchInTheWorks", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_AWrenchInTheWorks.T_UI_AWrenchInTheWorks"),
        new("UIQuestImageMetaDataItem_188", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_BatteningDown.T_UI_BatteningDown", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_BatteningDown.T_UI_BatteningDown"),
        new("UIQuestImageMetaDataItem_189", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_CollisionCourse.T_UI_CollisionCourse", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_CollisionCourse.T_UI_CollisionCourse"),
        new("UIQuestImageMetaDataItem_19", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_NightRaid_Big.T_UI_NightRaid_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_NightRaid_Collapsed.T_UI_NightRaid_Collapsed"),
        new("UIQuestImageMetaDataItem_190", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_LineInTheSand.T_UI_LineInTheSand", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_LineInTheSand.T_UI_LineInTheSand"),
        new("UIQuestImageMetaDataItem_191", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_SafeHarbor.T_UI_SafeHarbor", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_SafeHarbor.T_UI_SafeHarbor"),
        new("UIQuestImageMetaDataItem_192", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_ShoringUpDefenses.T_UI_ShoringUpDefenses", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Apr/T_UI_ShoringUpDefenses.T_UI_ShoringUpDefenses"),
        new("UIQuestImageMetaDataItem_193", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealMeleeDamageARC.T_UI_Trials_DealMeleeDamageARC", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealMeleeDamageARC.T_UI_Trials_DealMeleeDamageARC"),
        new("UIQuestImageMetaDataItem_194", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_LootArcEnemies.T_UI_Trials_LootArcEnemies", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_LootArcEnemies.T_UI_Trials_LootArcEnemies"),
        new("UIQuestImageMetaDataItem_195", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchKitchenCabinets.T_UI_Trials_SearchKitchenCabinets", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchKitchenCabinets.T_UI_Trials_SearchKitchenCabinets"),
        new("UIQuestImageMetaDataItem_196", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchLocker.T_UI_Trials_SearchLocker", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchLocker.T_UI_Trials_SearchLocker"),
        new("UIQuestImageMetaDataItem_197", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchProbesCouriers.T_UI_Trials_SearchProbesCouriers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchProbesCouriers.T_UI_Trials_SearchProbesCouriers"),
        new("UIQuestImageMetaDataItem_198", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageMonolith.T_UI_Trials_DamageMonolith", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageMonolith.T_UI_Trials_DamageMonolith"),
        new("UIQuestImageMetaDataItem_199", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcBeachRiventide.T_UI_Trials_DamageArcBeachRiventide", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcBeachRiventide.T_UI_Trials_DamageArcBeachRiventide"),
        new("UIQuestImageMetaDataItem_2", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_CantinaConversation_Big.T_UI_CantinaConversation_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_CantinaConversation_Collapsed.T_UI_CantinaConversation_Collapsed"),
        new("UIQuestImageMetaDataItem_20", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_RadarDisplay_Big.T_UI_RadarDisplay_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_RadarDisplay_Collapsed.T_UI_RadarDisplay_Collapsed"),
        new("UIQuestImageMetaDataItem_200", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerRivenTides.T_UI_Trials_OpenContainerRivenTides", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerRivenTides.T_UI_Trials_OpenContainerRivenTides"),
        new("UIQuestImageMetaDataItem_201", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcLightImpactGrenades.T_UI_Trials_DamageArcLightImpactGrenades", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcLightImpactGrenades.T_UI_Trials_DamageArcLightImpactGrenades"),
        new("UIQuestImageMetaDataItem_202", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageABlazeGrenade.T_UI_Trials_DamageABlazeGrenade", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageABlazeGrenade.T_UI_Trials_DamageABlazeGrenade"),
        new("UIQuestImageMetaDataItem_203", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageAHeavyFuzeGrenade.T_UI_Trials_DamageAHeavyFuzeGrenade", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageAHeavyFuzeGrenade.T_UI_Trials_DamageAHeavyFuzeGrenade"),
        new("UIQuestImageMetaDataItem_204", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_SearchComputers.T_UI_Trials_SearchComputers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_SearchComputers.T_UI_Trials_SearchComputers"),
        new("UIQuestImageMetaDataItem_205", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DestroyMultipleARCAWolfpack.T_UI_Trials_DestroyMultipleARCAWolfpack", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DestroyMultipleARCAWolfpack.T_UI_Trials_DestroyMultipleARCAWolfpack"),
        new("UIQuestImageMetaDataItem_206", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_LootWeaponCrates.T_UI_Trials_LootWeaponCrates", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_LootWeaponCrates.T_UI_Trials_LootWeaponCrates"),
        new("UIQuestImageMetaDataItem_207", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageARCRedLakes.T_UI_Trials_DamageARCRedLakes", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageARCRedLakes.T_UI_Trials_DamageARCRedLakes"),
        new("UIQuestImageMetaDataItem_208", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_SearchRaiderBackpacks.T_UI_Trials_SearchRaiderBackpacks", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_SearchRaiderBackpacks.T_UI_Trials_SearchRaiderBackpacks"),
        new("UIQuestImageMetaDataItem_209", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_SearchCars.T_UI_Trials_SearchCars", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_SearchCars.T_UI_Trials_SearchCars"),
        new("UIQuestImageMetaDataItem_21", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Shelter_Big.T_UI_Shelter_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Shelter_Collapsed.T_UI_Shelter_Collapsed"),
        new("UIQuestImageMetaDataItem_210", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageGroundARCStellaMontis.T_UI_Trials_DamageGroundARCStellaMontis", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DamageGroundARCStellaMontis.T_UI_Trials_DamageGroundARCStellaMontis"),
        new("UIQuestImageMetaDataItem_211", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DestroyARC_OutsideSpaceportWalls.T_UI_Trials_DestroyARC_OutsideSpaceportWalls", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DestroyARC_OutsideSpaceportWalls.T_UI_Trials_DestroyARC_OutsideSpaceportWalls"),
        new("UIQuestImageMetaDataItem_212", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcHeavyAmmo.T_UI_Trials_DamageArcHeavyAmmo", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcHeavyAmmo.T_UI_Trials_DamageArcHeavyAmmo"),
        new("UIQuestImageMetaDataItem_213", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcJumpMine.T_UI_Trials_DamageArcJumpMine", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcJumpMine.T_UI_Trials_DamageArcJumpMine"),
        new("UIQuestImageMetaDataItem_214", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcRascal.T_UI_Trials_DamageArcRascal", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcRascal.T_UI_Trials_DamageArcRascal"),
        new("UIQuestImageMetaDataItem_215", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamageSingleDeadline.T_UI_Trials_DealDamageSingleDeadline", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamageSingleDeadline.T_UI_Trials_DealDamageSingleDeadline"),
        new("UIQuestImageMetaDataItem_216", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamageSingleJumpMine.T_UI_Trials_DealDamageSingleJumpMine", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamageSingleJumpMine.T_UI_Trials_DealDamageSingleJumpMine"),
        new("UIQuestImageMetaDataItem_217", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcTrailblazer.T_UI_Trials_DamageArcTrailblazer", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcTrailblazer.T_UI_Trials_DamageArcTrailblazer"),
        new("UIQuestImageMetaDataItem_218", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArcHullcracker.T_UI_Trials_DamageFlyingArcHullcracker", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArcHullcracker.T_UI_Trials_DamageFlyingArcHullcracker"),
        new("UIQuestImageMetaDataItem_219", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArcSnapBlast.T_UI_Trials_DamageFlyingArcSnapBlast", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArcSnapBlast.T_UI_Trials_DamageFlyingArcSnapBlast"),
        new("UIQuestImageMetaDataItem_22", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_ArcProbe1.Activity_Images_ArcProbe1", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_ArcProbe1.Activity_Images_ArcProbe1"),
        new("UIQuestImageMetaDataItem_220", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageSnitches.T_UI_Trials_DamageSnitches", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageSnitches.T_UI_Trials_DamageSnitches"),
        new("UIQuestImageMetaDataItem_221", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealMeleeDamageARC.T_UI_Trials_DealMeleeDamageARC", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealMeleeDamageARC.T_UI_Trials_DealMeleeDamageARC"),
        new("UIQuestImageMetaDataItem_222", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcLightImpactGrenades.T_UI_Trials_DamageArcLightImpactGrenades", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcLightImpactGrenades.T_UI_Trials_DamageArcLightImpactGrenades"),
        new("UIQuestImageMetaDataItem_223", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerBeachRivenTides.T_UI_Trials_OpenContainerBeachRivenTides", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerBeachRivenTides.T_UI_Trials_OpenContainerBeachRivenTides"),
        new("UIQuestImageMetaDataItem_224", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerHospital.T_UI_Trials_OpenContainerHospital", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerHospital.T_UI_Trials_OpenContainerHospital"),
        new("UIQuestImageMetaDataItem_225", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerPortAuthority.T_UI_Trials_OpenContainerPortAuthority", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerPortAuthority.T_UI_Trials_OpenContainerPortAuthority"),
        new("UIQuestImageMetaDataItem_226", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerSwamp.T_UI_Trials_OpenContainerSwamp", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerSwamp.T_UI_Trials_OpenContainerSwamp"),
        new("UIQuestImageMetaDataItem_227", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyPops.T_UI_TrialsDestroyPops", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsDestroyPops.T_UI_TrialsDestroyPops"),
        new("UIQuestImageMetaDataItem_228", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchAndroids.T_UI_Trials_SearchAndroids", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_SearchAndroids.T_UI_Trials_SearchAndroids"),
        new("UIQuestImageMetaDataItem_229", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_flyingARC_Fireworks.T_UI_Trials_Damage_flyingARC_Fireworks", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_flyingARC_Fireworks.T_UI_Trials_Damage_flyingARC_Fireworks"),
        new("UIQuestImageMetaDataItem_23", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_ArcProbe2.Activity_Images_ArcProbe2", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_ArcProbe2.Activity_Images_ArcProbe2"),
        new("UIQuestImageMetaDataItem_230", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageARC_PopTrigger.T_UI_Trials_DamageARC_PopTrigger", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageARC_PopTrigger.T_UI_Trials_DamageARC_PopTrigger"),
        new("UIQuestImageMetaDataItem_231", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcMediumAmmo.T_UI_Trials_DamageArcMediumAmmo", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArcMediumAmmo.T_UI_Trials_DamageArcMediumAmmo"),
        new("UIQuestImageMetaDataItem_232", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_Spaceport.T_UI_Trials_Open_containers_Spaceport", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_Spaceport.T_UI_Trials_Open_containers_Spaceport"),
        new("UIQuestImageMetaDataItem_233", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_Containers_OldTown.T_UI_Trials_Open_Containers_OldTown", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_Containers_OldTown.T_UI_Trials_Open_Containers_OldTown"),
        new("UIQuestImageMetaDataItem_234", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_ARC_Fireball_Burners.T_UI_Trials_Damage_ARC_Fireball_Burners", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_ARC_Fireball_Burners.T_UI_Trials_Damage_ARC_Fireball_Burners"),
        new("UIQuestImageMetaDataItem_235", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Skulkers.T_UI_Trials_Destroy_Skulkers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Skulkers.T_UI_Trials_Destroy_Skulkers"),
        new("UIQuestImageMetaDataItem_236", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArc_LightRifle.T_UI_Trials_DamageArc_LightRifle", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArc_LightRifle.T_UI_Trials_DamageArc_LightRifle"),
        new("UIQuestImageMetaDataItem_237", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainers_FrozenTrail.T_UI_Trials_OpenContainers_FrozenTrail", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainers_FrozenTrail.T_UI_Trials_OpenContainers_FrozenTrail"),
        new("UIQuestImageMetaDataItem_238", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArc_LightImpactGrenade.T_UI_Trials_DamageFlyingArc_LightImpactGrenade", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageFlyingArc_LightImpactGrenade.T_UI_Trials_DamageFlyingArc_LightImpactGrenade"),
        new("UIQuestImageMetaDataItem_239", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Tarragons.T_UI_Trials_Damage_Tarragons", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Tarragons.T_UI_Trials_Damage_Tarragons"),
        new("UIQuestImageMetaDataItem_24", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SneakUp_Big.T_UI_SneakUp_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SneakUp_Collapsed.T_UI_SneakUp_Collapsed"),
        new("UIQuestImageMetaDataItem_240", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArc_BattleRifle.T_UI_Trials_DamageArc_BattleRifle", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArc_BattleRifle.T_UI_Trials_DamageArc_BattleRifle"),
        new("UIQuestImageMetaDataItem_241", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArc_SnubnoseRevolver.T_UI_Trials_DamageArc_SnubnoseRevolver", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DamageArc_SnubnoseRevolver.T_UI_Trials_DamageArc_SnubnoseRevolver"),
        new("UIQuestImageMetaDataItem_242", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamage_Skulker_Targeter.T_UI_Trials_DealDamage_Skulker_Targeter", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamage_Skulker_Targeter.T_UI_Trials_DealDamage_Skulker_Targeter"),
        new("UIQuestImageMetaDataItem_243", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_container_OldTown_Frozen_Trail.T_UI_Trials_Open_container_OldTown_Frozen_Trail", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_container_OldTown_Frozen_Trail.T_UI_Trials_Open_container_OldTown_Frozen_Trail"),
        new("UIQuestImageMetaDataItem_244", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_BullyClusterShell.T_UI_Trials_Damage_BullyClusterShell", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_BullyClusterShell.T_UI_Trials_Damage_BullyClusterShell"),
        new("UIQuestImageMetaDataItem_245", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_Containers_Commissary_Supermarket.T_UI_Trials_Open_Containers_Commissary_Supermarket", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_Containers_Commissary_Supermarket.T_UI_Trials_Open_Containers_Commissary_Supermarket"),
        new("UIQuestImageMetaDataItem_246", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsFrozenRaiderCache.T_UI_TrialsFrozenRaiderCache", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_TrialsFrozenRaiderCache.T_UI_TrialsFrozenRaiderCache"),
        new("UIQuestImageMetaDataItem_247", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_WiresCrossed.T_UI_WiresCrossed", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_WiresCrossed.T_UI_WiresCrossed"),
        new("UIQuestImageMetaDataItem_248", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_WhenEverythingFalls.T_UI_WhenEverythingFalls", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_WhenEverythingFalls.T_UI_WhenEverythingFalls"),
        new("UIQuestImageMetaDataItem_249", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TracksOfTheBeast.T_UI_TracksOfTheBeast", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TracksOfTheBeast.T_UI_TracksOfTheBeast"),
        new("UIQuestImageMetaDataItem_25", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SquadRevive_Big.T_UI_SquadRevive_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SquadRevive_Collapsed.T_UI_SquadRevive_Collapsed"),
        new("UIQuestImageMetaDataItem_250", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_ToTheSkies.T_UI_ToTheSkies", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_ToTheSkies.T_UI_ToTheSkies"),
        new("UIQuestImageMetaDataItem_251", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TheFirstNomads.T_UI_TheFirstNomads", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TheFirstNomads.T_UI_TheFirstNomads"),
        new("UIQuestImageMetaDataItem_252", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TakingStock.T_UI_TakingStock", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TakingStock.T_UI_TakingStock"),
        new("UIQuestImageMetaDataItem_253", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_SomeonesElsesShoes.T_UI_SomeonesElsesShoes", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_SomeonesElsesShoes.T_UI_SomeonesElsesShoes"),
        new("UIQuestImageMetaDataItem_254", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_SizingThingsUp.T_UI_SizingThingsUp", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_SizingThingsUp.T_UI_SizingThingsUp"),
        new("UIQuestImageMetaDataItem_255", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_RuinsAndReverberations.T_UI_RuinsAndReverberations", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_RuinsAndReverberations.T_UI_RuinsAndReverberations"),
        new("UIQuestImageMetaDataItem_256", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_HomeToRoost.T_UI_HomeToRoost", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_HomeToRoost.T_UI_HomeToRoost"),
        new("UIQuestImageMetaDataItem_257", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_ExploringPendolaPass.T_UI_ExploringPendolaPass", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_ExploringPendolaPass.T_UI_ExploringPendolaPass"),
        new("UIQuestImageMetaDataItem_258", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_EmpatheticPrototypes.T_UI_EmpatheticPrototypes", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_EmpatheticPrototypes.T_UI_EmpatheticPrototypes"),
        new("UIQuestImageMetaDataItem_259", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_DisruptingTheFrigate.T_UI_DisruptingTheFrigate", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_DisruptingTheFrigate.T_UI_DisruptingTheFrigate"),
        new("UIQuestImageMetaDataItem_26", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Sniping_Big.T_UI_Sniping_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Sniping_Collapsed.T_UI_Sniping_Collapsed"),
        new("UIQuestImageMetaDataItem_260", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_CleanHands.T_UI_CleanHands", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_CleanHands.T_UI_CleanHands"),
        new("UIQuestImageMetaDataItem_261", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_CelestesTeenageRebellion.T_UI_CelestesTeenageRebellion", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_CelestesTeenageRebellion.T_UI_CelestesTeenageRebellion"),
        new("UIQuestImageMetaDataItem_262", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_CelestesChildhood.T_UI_CelestesChildhood", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_CelestesChildhood.T_UI_CelestesChildhood"),
        new("UIQuestImageMetaDataItem_263", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_BoardingTheFrigate.T_UI_BoardingTheFrigate", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_BoardingTheFrigate.T_UI_BoardingTheFrigate"),
        new("UIQuestImageMetaDataItem_264", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_BellyOfTheBeast.T_UI_BellyOfTheBeast", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_BellyOfTheBeast.T_UI_BellyOfTheBeast"),
        new("UIQuestImageMetaDataItem_265", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_APathNotYours.T_UI_APathNotYours", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_APathNotYours.T_UI_APathNotYours"),
        new("UIQuestImageMetaDataItem_266", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_BaitFetchBlast.T_UI_BaitFetchBlast", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_BaitFetchBlast.T_UI_BaitFetchBlast"),
        new("UIQuestImageMetaDataItem_267", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TheNomadsSideOfTheStory.T_UI_TheNomadsSideOfTheStory", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_TheNomadsSideOfTheStory.T_UI_TheNomadsSideOfTheStory"),
        new("UIQuestImageMetaDataItem_268", null, "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_Queen.T_UI_Queen", "/Game/Pioneer/UI/Assets/Images/Quests/1024x479/Oct/T_UI_Queen.T_UI_Queen"),
        new("UIQuestImageMetaDataItem_269", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Research.T_UI_Category_Research", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Research.T_UI_Category_Research"),
        new("UIQuestImageMetaDataItem_27", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SnitchDetection_Big.T_UI_SnitchDetection_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SnitchDetection_Collapsed.T_UI_SnitchDetection_Collapsed"),
        new("UIQuestImageMetaDataItem_270", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Husks_Frozen_Trail.T_UI_Trials_Search_Husks_Frozen_Trail", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Husks_Frozen_Trail.T_UI_Trials_Search_Husks_Frozen_Trail"),
        new("UIQuestImageMetaDataItem_271", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Couriers_Frozen_Trail.T_UI_Trials_Search_Couriers_Frozen_Trail", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Couriers_Frozen_Trail.T_UI_Trials_Search_Couriers_Frozen_Trail"),
        new("UIQuestImageMetaDataItem_272", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_FlyingArc_MediumAmmo.T_UI_Trials_Damage_FlyingArc_MediumAmmo", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_FlyingArc_MediumAmmo.T_UI_Trials_Damage_FlyingArc_MediumAmmo"),
        new("UIQuestImageMetaDataItem_273", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Ground_ARCS.T_UI_Trials_Destroy_Ground_ARCS", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Ground_ARCS.T_UI_Trials_Destroy_Ground_ARCS"),
        new("UIQuestImageMetaDataItem_274", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamageHeavyAmmoWeapon.T_UI_Trials_DealDamageHeavyAmmoWeapon", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DealDamageHeavyAmmoWeapon.T_UI_Trials_DealDamageHeavyAmmoWeapon"),
        new("UIQuestImageMetaDataItem_275", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_in_Cielo.T_UI_Trials_Open_containers_in_Cielo", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_in_Cielo.T_UI_Trials_Open_containers_in_Cielo"),
        new("UIQuestImageMetaDataItem_276", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_ARC_Thrusters.T_UI_Trials_Destroy_ARC_Thrusters", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_ARC_Thrusters.T_UI_Trials_Destroy_ARC_Thrusters"),
        new("UIQuestImageMetaDataItem_277", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Deal_Damage_Shotguns.T_UI_Trials_Deal_Damage_Shotguns", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Deal_Damage_Shotguns.T_UI_Trials_Deal_Damage_Shotguns"),
        new("UIQuestImageMetaDataItem_278", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DestroyARC_Yank_Grenade.T_UI_Trials_DestroyARC_Yank_Grenade", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_DestroyARC_Yank_Grenade.T_UI_Trials_DestroyARC_Yank_Grenade"),
        new("UIQuestImageMetaDataItem_279", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_Railyard.T_UI_Trials_Open_containers_Railyard", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_Railyard.T_UI_Trials_Open_containers_Railyard"),
        new("UIQuestImageMetaDataItem_28", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Spaceport_Big.T_UI_Spaceport_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Spaceport_Collapsed.T_UI_Spaceport_Collapsed"),
        new("UIQuestImageMetaDataItem_280", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Leaper_Legs.T_UI_Trials_Destroy_Leaper_Legs", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Leaper_Legs.T_UI_Trials_Destroy_Leaper_Legs"),
        new("UIQuestImageMetaDataItem_281", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Flying_ARC.T_UI_Trials_Destroy_Flying_ARC", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Destroy_Flying_ARC.T_UI_Trials_Destroy_Flying_ARC"),
        new("UIQuestImageMetaDataItem_282", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Deal_Damage_Kettle.T_UI_Trials_Deal_Damage_Kettle", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Deal_Damage_Kettle.T_UI_Trials_Deal_Damage_Kettle"),
        new("UIQuestImageMetaDataItem_283", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_Almatera_Station.T_UI_Trials_Open_containers_Almatera_Station", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Open_containers_Almatera_Station.T_UI_Trials_Open_containers_Almatera_Station"),
        new("UIQuestImageMetaDataItem_284", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Deal_Damage_Tarragon_Cluster_Grenade.T_UI_Trials_Deal_Damage_Tarragon_Cluster_Grenade", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Deal_Damage_Tarragon_Cluster_Grenade.T_UI_Trials_Deal_Damage_Tarragon_Cluster_Grenade"),
        new("UIQuestImageMetaDataItem_285", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Bastion.T_UI_Trials_Damage_Arc_On_Bastion", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Bastion.T_UI_Trials_Damage_Arc_On_Bastion"),
        new("UIQuestImageMetaDataItem_286", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Flying_Arc.T_UI_Trials_Damage_Arc_On_Flying_Arc", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Flying_Arc.T_UI_Trials_Damage_Arc_On_Flying_Arc"),
        new("UIQuestImageMetaDataItem_287", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Wasp.T_UI_Trials_Damage_Arc_On_Wasp", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Wasp.T_UI_Trials_Damage_Arc_On_Wasp"),
        new("UIQuestImageMetaDataItem_288", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Fire_Vaporizers.T_UI_Trials_Damage_Fire_Vaporizers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Fire_Vaporizers.T_UI_Trials_Damage_Fire_Vaporizers"),
        new("UIQuestImageMetaDataItem_289", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_Anvil.T_UI_Trials_Damage_Arc_Anvil", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_Anvil.T_UI_Trials_Damage_Arc_Anvil"),
        new("UIQuestImageMetaDataItem_29", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SquadHeroic_Big.T_UI_SquadHeroic_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SquadHeroic_Collapsed.T_UI_SquadHeroic_Collapsed"),
        new("UIQuestImageMetaDataItem_290", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_Hairpin.T_UI_Trials_Damage_Arc_Hairpin", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_Hairpin.T_UI_Trials_Damage_Arc_Hairpin"),
        new("UIQuestImageMetaDataItem_291", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DestroyMultipleARCAWolfpack.T_UI_Trials_DestroyMultipleARCAWolfpack", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/May2026/T_UI_Trials_DestroyMultipleARCAWolfpack.T_UI_Trials_DestroyMultipleARCAWolfpack"),
        new("UIQuestImageMetaDataItem_292", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerRivenTides.T_UI_Trials_OpenContainerRivenTides", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_OpenContainerRivenTides.T_UI_Trials_OpenContainerRivenTides"),
        new("UIQuestImageMetaDataItem_293", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Candleberry.T_UI_Trials_Search_Candleberry", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Candleberry.T_UI_Trials_Search_Candleberry"),
        new("UIQuestImageMetaDataItem_294", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Snowpiles.T_UI_Trials_Search_Snowpiles", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Search_Snowpiles.T_UI_Trials_Search_Snowpiles"),
        new("UIQuestImageMetaDataItem_295", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Throw_Snowball_Arc.T_UI_Trials_Throw_Snowball_Arc", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Throw_Snowball_Arc.T_UI_Trials_Throw_Snowball_Arc"),
        new("UIQuestImageMetaDataItem_296", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Throw_Snowball_Bullies.T_UI_Trials_Throw_Snowball_Bullies", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Throw_Snowball_Bullies.T_UI_Trials_Throw_Snowball_Bullies"),
        new("UIQuestImageMetaDataItem_297", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Throw_Snowball_Leapers.T_UI_Trials_Throw_Snowball_Leapers", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Throw_Snowball_Leapers.T_UI_Trials_Throw_Snowball_Leapers"),
        new("UIQuestImageMetaDataItem_298", null, "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Rocketeer.T_UI_Trials_Damage_Arc_On_Rocketeer", "/Game/Pioneer/UI/Assets/Images/Quests/Trials/T_UI_Trials_Damage_Arc_On_Rocketeer.T_UI_Trials_Damage_Arc_On_Rocketeer"),
        new("UIQuestImageMetaDataItem_3", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_ForestExploration_Big.T_UI_ForestExploration_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_ForestExploration_Collapsed.T_UI_ForestExploration_Collapsed"),
        new("UIQuestImageMetaDataItem_30", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SquadInDam_Big.T_UI_SquadInDam_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SquadInDam_Collapsed.T_UI_SquadInDam_Collapsed"),
        new("UIQuestImageMetaDataItem_31", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SquadVista_Big.T_UI_SquadVista_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SquadVista_Collapsed.T_UI_SquadVista_Collapsed"),
        new("UIQuestImageMetaDataItem_32", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SquadWalking_Big.T_UI_SquadWalking_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SquadWalking_Collapsed.T_UI_SquadWalking_Collapsed"),
        new("UIQuestImageMetaDataItem_33", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Wreckage_Big.T_UI_Wreckage_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Wreckage_Collapsed.T_UI_Wreckage_Collapsed"),
        new("UIQuestImageMetaDataItem_34", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_BaronHusk.Activity_Images_BaronHusk", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_BaronHusk.Activity_Images_BaronHusk"),
        new("UIQuestImageMetaDataItem_35", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_Door.Activity_Images_Door", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_Door.Activity_Images_Door"),
        new("UIQuestImageMetaDataItem_36", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_Any.T_UI_DOCK_Levels_Any", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_Any.T_UI_DOCK_Levels_Any"),
        new("UIQuestImageMetaDataItem_37", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_ColonyFieldCrate.Activity_Images_ColonyFieldCrate", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_ColonyFieldCrate.Activity_Images_ColonyFieldCrate"),
        new("UIQuestImageMetaDataItem_38", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_Crate.Activity_Images_Crate", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_Crate.Activity_Images_Crate"),
        new("UIQuestImageMetaDataItem_39", null, "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_SupplyDrop.Activity_Images_SupplyDrop", "/Game/Pioneer/UI/Assets/Images/Quests/Activity_Images_SupplyDrop.Activity_Images_SupplyDrop"),
        new("UIQuestImageMetaDataItem_4", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_SnitchDetection_Big.T_UI_SnitchDetection_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_SnitchDetection_Collapsed.T_UI_SnitchDetection_Collapsed"),
        new("UIQuestImageMetaDataItem_40", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_Spaceport.T_UI_DOCK_Levels_Spaceport", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_Spaceport.T_UI_DOCK_Levels_Spaceport"),
        new("UIQuestImageMetaDataItem_41", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_Dam.T_UI_DOCK_Levels_Dam", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_Dam.T_UI_DOCK_Levels_Dam"),
        new("UIQuestImageMetaDataItem_42", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_BuriedCity.T_UI_DOCK_Levels_BuriedCity", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DOCK_Levels_BuriedCity.T_UI_DOCK_Levels_BuriedCity"),
        new("UIQuestImageMetaDataItem_43", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Analyzer.T_UI_Analyzer", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Analyzer.T_UI_Analyzer"),
        new("UIQuestImageMetaDataItem_44", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Communication_Hideout.T_UI_Communication_Hideout", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Communication_Hideout.T_UI_Communication_Hideout"),
        new("UIQuestImageMetaDataItem_45", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Control_Tower_Connection.T_UI_Control_Tower_Connection", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Control_Tower_Connection.T_UI_Control_Tower_Connection"),
        new("UIQuestImageMetaDataItem_46", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Controlled_Demolition.T_UI_Controlled_Demolition", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Controlled_Demolition.T_UI_Controlled_Demolition"),
        new("UIQuestImageMetaDataItem_47", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Describe_The_Pharmacist.T_UI_Describe_The_Pharmacist", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Describe_The_Pharmacist.T_UI_Describe_The_Pharmacist"),
        new("UIQuestImageMetaDataItem_48", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Digging_Up_Dirt.T_UI_Digging_Up_Dirt", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Digging_Up_Dirt.T_UI_Digging_Up_Dirt"),
        new("UIQuestImageMetaDataItem_49", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Espresso.T_UI_Espresso", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Espresso.T_UI_Espresso"),
        new("UIQuestImageMetaDataItem_5", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Cantina_Big.T_UI_Cantina_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Cantina_Collapsed.T_UI_Cantina_Collapsed"),
        new("UIQuestImageMetaDataItem_50", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Final_Arc_Part_One.T_UI_Final_Arc_Part_One", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Final_Arc_Part_One.T_UI_Final_Arc_Part_One"),
        new("UIQuestImageMetaDataItem_51", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Final_Arc_Part_Two.T_UI_Final_Arc_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Final_Arc_Part_Two.T_UI_Final_Arc_Part_Two"),
        new("UIQuestImageMetaDataItem_52", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Fireball_Burner.T_UI_Fireball_Burner", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Fireball_Burner.T_UI_Fireball_Burner"),
        new("UIQuestImageMetaDataItem_53", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Greenhouse_Part_One.T_UI_Greenhouse_Part_One", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Greenhouse_Part_One.T_UI_Greenhouse_Part_One"),
        new("UIQuestImageMetaDataItem_534", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_RaiderDown.T_UI_RaiderDown", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_RaiderDown.T_UI_RaiderDown"),
        new("UIQuestImageMetaDataItem_54", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Greenhouse_Part_Two.T_UI_Greenhouse_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Greenhouse_Part_Two.T_UI_Greenhouse_Part_Two"),
        new("UIQuestImageMetaDataItem_55", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Greenhouse_Solar_Panel.T_UI_Greenhouse_Solar_Panel", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Greenhouse_Solar_Panel.T_UI_Greenhouse_Solar_Panel"),
        new("UIQuestImageMetaDataItem_56", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Hatch_Repairs.T_UI_Hatch_Repairs", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Hatch_Repairs.T_UI_Hatch_Repairs"),
        new("UIQuestImageMetaDataItem_57", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Investigate_Arc_Part_Four.T_UI_Investigate_Arc_Part_Four", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Investigate_Arc_Part_Four.T_UI_Investigate_Arc_Part_Four"),
        new("UIQuestImageMetaDataItem_58", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Investigate_Arc_Part_Three.T_UI_Investigate_Arc_Part_Three", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Investigate_Arc_Part_Three.T_UI_Investigate_Arc_Part_Three"),
        new("UIQuestImageMetaDataItem_59", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Investigate_Arc_Part_Two.T_UI_Investigate_Arc_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Investigate_Arc_Part_Two.T_UI_Investigate_Arc_Part_Two"),
        new("UIQuestImageMetaDataItem_6", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_Cantina_Big.T_UI_Cantina_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_Cantina_Collapsed.T_UI_Cantina_Collapsed"),
        new("UIQuestImageMetaDataItem_60", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Lance_Bandages.T_UI_Lance_Bandages", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Lance_Bandages.T_UI_Lance_Bandages"),
        new("UIQuestImageMetaDataItem_61", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Lances_Tea_Party.T_UI_Lances_Tea_Party", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Lances_Tea_Party.T_UI_Lances_Tea_Party"),
        new("UIQuestImageMetaDataItem_62", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Loot_Raider_Camps.T_UI_Loot_Raider_Camps", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Loot_Raider_Camps.T_UI_Loot_Raider_Camps"),
        new("UIQuestImageMetaDataItem_63", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Loot_Supply_Drop.T_UI_Loot_Supply_Drop", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Loot_Supply_Drop.T_UI_Loot_Supply_Drop"),
        new("UIQuestImageMetaDataItem_64", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Mark_Pattern_House_The_Dam.T_UI_Mark_Pattern_House_The_Dam", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Mark_Pattern_House_The_Dam.T_UI_Mark_Pattern_House_The_Dam"),
        new("UIQuestImageMetaDataItem_65", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Mark_Pattern_House_The_Dam_Part_Two.T_UI_Mark_Pattern_House_The_Dam_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Mark_Pattern_House_The_Dam_Part_Two.T_UI_Mark_Pattern_House_The_Dam_Part_Two"),
        new("UIQuestImageMetaDataItem_66", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Medicine.T_UI_Medicine", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Medicine.T_UI_Medicine"),
        new("UIQuestImageMetaDataItem_67", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_More_Arc_Part_One.T_UI_More_Arc_Part_One", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_More_Arc_Part_One.T_UI_More_Arc_Part_One"),
        new("UIQuestImageMetaDataItem_68", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_More_Arc_Part_Three.T_UI_More_Arc_Part_Three", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_More_Arc_Part_Three.T_UI_More_Arc_Part_Three"),
        new("UIQuestImageMetaDataItem_69", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_More_Arc_Part_Two.T_UI_More_Arc_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_More_Arc_Part_Two.T_UI_More_Arc_Part_Two"),
        new("UIQuestImageMetaDataItem_7", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_CantinaConversation_Big.T_UI_CantinaConversation_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_CantinaConversation_Collapsed.T_UI_CantinaConversation_Collapsed"),
        new("UIQuestImageMetaDataItem_70", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Movie_Night.T_UI_Movie_Night", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Movie_Night.T_UI_Movie_Night"),
        new("UIQuestImageMetaDataItem_71", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Power_Out_Part_One.T_UI_Power_Out_Part_One", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Power_Out_Part_One.T_UI_Power_Out_Part_One"),
        new("UIQuestImageMetaDataItem_715", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_WeaponCrate.T_UI_WeaponCrate", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_WeaponCrate.T_UI_WeaponCrate"),
        new("UIQuestImageMetaDataItem_72", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Power_Out_Part_Two.T_UI_Power_Out_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Power_Out_Part_Two.T_UI_Power_Out_Part_Two"),
        new("UIQuestImageMetaDataItem_73", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Rare_Books.T_UI_Rare_Books", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Rare_Books.T_UI_Rare_Books"),
        new("UIQuestImageMetaDataItem_74", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Rat_Infestation.T_UI_Rat_Infestation", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Rat_Infestation.T_UI_Rat_Infestation"),
        new("UIQuestImageMetaDataItem_75", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Safe_Passage.T_UI_Safe_Passage", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Safe_Passage.T_UI_Safe_Passage"),
        new("UIQuestImageMetaDataItem_76", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Secure_Water_Part_One.T_UI_Secure_Water_Part_One", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Secure_Water_Part_One.T_UI_Secure_Water_Part_One"),
        new("UIQuestImageMetaDataItem_77", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Secure_Water_Part_Three.T_UI_Secure_Water_Part_Three", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Secure_Water_Part_Three.T_UI_Secure_Water_Part_Three"),
        new("UIQuestImageMetaDataItem_78", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Secure_Water_Part_Two.T_UI_Secure_Water_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Secure_Water_Part_Two.T_UI_Secure_Water_Part_Two"),
        new("UIQuestImageMetaDataItem_79", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Snap_Blast_Hornet.T_UI_Snap_Blast_Hornet", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Snap_Blast_Hornet.T_UI_Snap_Blast_Hornet"),
        new("UIQuestImageMetaDataItem_8", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_CelesteFace_Big.T_UI_CelesteFace_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_CelesteFace_Collapsed.T_UI_CelesteFace_Collapsed"),
        new("UIQuestImageMetaDataItem_80", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Solar_Panel_Flash_Flood.T_UI_Solar_Panel_Flash_Flood", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Solar_Panel_Flash_Flood.T_UI_Solar_Panel_Flash_Flood"),
        new("UIQuestImageMetaDataItem_81", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Stun_A_Rollbot.T_UI_Stun_A_Rollbot", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Stun_A_Rollbot.T_UI_Stun_A_Rollbot"),
        new("UIQuestImageMetaDataItem_82", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_The_League.T_UI_The_League", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_The_League.T_UI_The_League"),
        new("UIQuestImageMetaDataItem_83", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Toledo_Tribute.T_UI_Toledo_Tribute", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Toledo_Tribute.T_UI_Toledo_Tribute"),
        new("UIQuestImageMetaDataItem_84", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Topside.T_UI_Topside", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Topside.T_UI_Topside"),
        new("UIQuestImageMetaDataItem_85", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Turnabout.T_UI_Turnabout", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Turnabout.T_UI_Turnabout"),
        new("UIQuestImageMetaDataItem_86", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Wheat_Part_One.T_UI_Wheat_Part_One", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Wheat_Part_One.T_UI_Wheat_Part_One"),
        new("UIQuestImageMetaDataItem_87", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Wheat_Part_Three.T_UI_Wheat_Part_Three", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Wheat_Part_Three.T_UI_Wheat_Part_Three"),
        new("UIQuestImageMetaDataItem_88", null, "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Wheat_Part_Two.T_UI_Wheat_Part_Two", "/Game/Pioneer/UI/Assets/Images/Quests/936x620/T_UI_Wheat_Part_Two.T_UI_Wheat_Part_Two"),
        new("UIQuestImageMetaDataItem_89", null, "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Rocketeer.T_UI_ARC_Rocketeer", "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Rocketeer.T_UI_ARC_Rocketeer"),
        new("UIQuestImageMetaDataItem_9", null, "/Game/Pioneer/UI/Assets/Images/Quests/856x1380/T_UI_CelesteRoom_Big.T_UI_CelesteRoom_Big", "/Game/Pioneer/UI/Assets/Images/Quests/856x400/T_UI_CelesteRoom_Collapsed.T_UI_CelesteRoom_Collapsed"),
        new("UIQuestImageMetaDataItem_90", null, "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Fireball.T_UI_ARC_Fireball", "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Fireball.T_UI_ARC_Fireball"),
        new("UIQuestImageMetaDataItem_91", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BlueGateIntroDestruction.T_UI_BlueGateIntroDestruction", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BlueGateIntroDestruction.T_UI_BlueGateIntroDestruction"),
        new("UIQuestImageMetaDataItem_92", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BlueGateIntroInfrastructure.T_UI_BlueGateIntroInfrastructure", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BlueGateIntroInfrastructure.T_UI_BlueGateIntroInfrastructure"),
        new("UIQuestImageMetaDataItem_93", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BlueGateIntroNomads.T_UI_BlueGateIntroNomads", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BlueGateIntroNomads.T_UI_BlueGateIntroNomads"),
        new("UIQuestImageMetaDataItem_94", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BrokenMonument.T_UI_BrokenMonument", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_BrokenMonument.T_UI_BrokenMonument"),
        new("UIQuestImageMetaDataItem_95", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_CelestesJournals.T_UI_CelestesJournals", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_CelestesJournals.T_UI_CelestesJournals"),
        new("UIQuestImageMetaDataItem_96", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DeliverFieldCrate.T_UI_DeliverFieldCrate", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_DeliverFieldCrate.T_UI_DeliverFieldCrate"),
        new("UIQuestImageMetaDataItem_97", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_FindingLidarScanners.T_UI_FindingLidarScanners", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_FindingLidarScanners.T_UI_FindingLidarScanners"),
        new("UIQuestImageMetaDataItem_98", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_GreasingHerPalms.T_UI_GreasingHerPalms", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_GreasingHerPalms.T_UI_GreasingHerPalms"),
        new("UIQuestImageMetaDataItem_99", null, "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_IndustrialEspionage.T_UI_IndustrialEspionage", "/Game/Pioneer/UI/Assets/Images/Quests/T_UI_IndustrialEspionage.T_UI_IndustrialEspionage"),
    ];

    /// <summary>The <c>DA_OnboardingData</c> export (nested slides and import ref left explicitly <see langword="null"/>).</summary>
    public static ImmutableArray<UiMetaDataBatch3OnboardingDefinition> OnboardingData { get; } = [
        new("/Game/Pioneer/UI/MetaData/DA_OnboardingData", "DA_OnboardingData", 12, null, null),
    ];

    /// <summary>All 6 bucket items from <c>DA_ProgressionMetaData</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3ProgressionBucketItem> ProgressionBuckets { get; } = [
        new("UIProgressionBucketMetaDataItem_18", null, new("/Game/Pioneer/UI/Localization/ST_Characters.ST_Characters", "CHARACTER009_LONGNAME", null)),
        new("UIProgressionBucketMetaDataItem_20", null, new("/Game/Pioneer/UI/Localization/ST_Characters.ST_Characters", "CHARACTER007_LONGNAME", null)),
        new("UIProgressionBucketMetaDataItem_21", null, new("/Game/Pioneer/UI/Localization/ST_Characters.ST_Characters", "CHARACTER001_LONGNAME", null)),
        new("UIProgressionBucketMetaDataItem_24", null, new("/Game/Pioneer/UI/Localization/ST_Characters.ST_Characters", "CHARACTER004_LONGNAME", null)),
        new("UIProgressionBucketMetaDataItem_25", null, new("/Game/Pioneer/UI/Localization/ST_Characters.ST_Characters", "CHARACTER006_LONGNAME", null)),
        new("UIProgressionBucketMetaDataItem_7", null, new("/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats", "ID_PLAYERSTATS_CAREER", null)),
    ];

    /// <summary>All 2 category items from <c>DA_ProgressionMetaData</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3ProgressionCategoryItem> ProgressionCategories { get; } = [
        new("UIProgressionCategoryMetaDataItem_0", 1, new("/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats", "ID_PLAYERSTATS_CAREER", null)),
        new("UIProgressionCategoryMetaDataItem_1", 2, new("/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats", "ID_PLAYERSTATS_CHARACTERS", null)),
    ];

    /// <summary>All 55 items from <c>DA_QuestEnemyParameterGroups</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3QuestEnemyParameterGroupItem> QuestEnemyParameterGroups { get; } = [
        new("UIQuestParameterGroupMetaData_0", "Quest.Groups.Enemies.AllARC", 1, "Any ARC", "Any ARC"),
        new("UIQuestParameterGroupMetaData_1", "Quest.Groups.Enemies.Flying", 1, "Flying ARC", "All ARC that fly"),
        new("UIQuestParameterGroupMetaData_10", "Quest.Groups.ChamberStations.ExplosiveBench", null, "Explosive Bench All Levels", "Any Explosive Bench (All Levels)"),
        new("UIQuestParameterGroupMetaData_11", "Quest.Groups.ChamberStations.WeaponBench", null, "Weapon Bench All Levels", "Any Weapon Bench (All Levels)"),
        new("UIQuestParameterGroupMetaData_12", "Quest.Groups.ChamberStations.ModBench", null, "Mod Bench All Levels", "Any Mod Bench (All Levels)"),
        new("UIQuestParameterGroupMetaData_13", "Quest.Groups.ChamberStations.RecycleStation", null, "Recycle Station All Levels", "Any Recycle Station (All Levels)"),
        new("UIQuestParameterGroupMetaData_14", "Quest.Groups.Items.AllWeapons", null, "Any Weapon", "Any Weapon"),
        new("UIQuestParameterGroupMetaData_15", "Quest.Groups.Items.AllArmor", null, "Any Armor", "Any Armor"),
        new("UIQuestParameterGroupMetaData_16", "Quest.Groups.Items.AllAmmo", null, "Any Ammo", "Any Ammo"),
        new("UIQuestParameterGroupMetaData_17", "Quest.Groups.Items.DronePart", null, "Drone Parts", "Parts of ARC Drones that can be looted from their remains"),
        new("UIQuestParameterGroupMetaData_18", "Quest.Groups.Items.ShotgunAmmoWeapon", null, "Shotgun Ammo Weapons", "All weapons that are using shotgun ammo"),
        new("UIQuestParameterGroupMetaData_19", "Quest.Groups.Items.Grenade", null, "Grenades", "All grenades"),
        new("UIQuestParameterGroupMetaData_2", "Quest.Groups.Items.HealingItem", null, "Healing Items", "Items that give you back health or stamina during the round"),
        new("UIQuestParameterGroupMetaData_20", "Quest.Groups.Items.HeavyAmmoWeapon", null, "Heavy Ammo Weapons", "All weapons that are using heavy ammo"),
        new("UIQuestParameterGroupMetaData_21", "Quest.Groups.Items.LightAmmoWeapon", null, "Light Ammo Weapons", "All weapons that are using light ammo"),
        new("UIQuestParameterGroupMetaData_22", "Quest.Groups.Items.MediumAmmoWeapon", null, "Medium Ammo Weapons", "All weapons that are using medium ammo"),
        new("UIQuestParameterGroupMetaData_23", "Quest.Groups.Enemies.Ground", 1, "Ground ARC", "ARC that move on the ground"),
        new("UIQuestParameterGroupMetaData_24", "Quest.Groups.Enemies.Bastion&Leaper&Rocketeer", 1, "Bastion, Leaper and rocketeer", "Bastion, Leaper and rocketeer"),
        new("UIQuestParameterGroupMetaData_25", "Quest.Groups.Enemies.Queen&Matriarch", 1, "Queen and Matriarch", "Queen and Matriarch"),
        new("UIQuestParameterGroupMetaData_26", "Quest.Groups.Enemies.Tick&Fireball&Pop", 1, "Tick, Fireball and POP", "Tick, Fireball and POP"),
        new("UIQuestParameterGroupMetaData_27", "Quest.Groups.Items.StickyGrenade", null, "Sticky Grenades", "All sticky grenades"),
        new("UIQuestParameterGroupMetaData_28", "Quest.Groups.Items.Deployable.AllTrapsAndMines", null, "All Traps and Mines", "All Traps and Mines"),
        new("UIQuestParameterGroupMetaData_29", "Quest.Groups.Items.FireDamageItems", null, "Fire Damage Items", "Fire Damage Items"),
        new("UIQuestParameterGroupMetaData_3", "Quest.Groups.ChamberStations.MedStation", null, "Med Station All Levels", "Any Med Station (All Levels)"),
        new("UIQuestParameterGroupMetaData_30", "Quest.Groups.Items.EnergyAmmoWeapon", null, "Energy Ammo Weapons", "Energy Ammo Weapons"),
        new("UIQuestParameterGroupMetaData_31", "Quest.Groups.Enemies.Armored", 1, "Armored ARC", "Includes all ARC that are armored in some way"),
        new("UIQuestParameterGroupMetaData_32", "Quest.Groups.Items.LauncherAmmoWeapon", null, "Launcher Ammo Weapons", "Launcher Ammo Weapons"),
        new("UIQuestParameterGroupMetaData_33", "Quest.Groups.Items.AscensionModules", null, "Ascension Modules", "Ascension Modules"),
        new("UIQuestParameterGroupMetaData_34", "Quest.Groups.Enemies.Bastion&Bombardier", 1, "Bastion and Bombardier", "Bastion and Bombardier"),
        new("UIQuestParameterGroupMetaData_35", "Quest.Groups.Enemies.Flying.Small", 1, "Small Flying ARC", "Wasp, Hornet, Firefly"),
        new("UIQuestParameterGroupMetaData_36", "Quest.Groups.Items.SpecificWeapon.Rattler", null, "Rattler Gun Group", "All Rattler variants"),
        new("UIQuestParameterGroupMetaData_37", "Quest.Groups.Items.SpecificWeapon.Equalizer", null, "Equalizer Gun Group", "All Equalizer variants"),
        new("UIQuestParameterGroupMetaData_38", "Quest.Groups.Items.WeaponBurstResearch", null, "Burst Research Gun Group", "For Research feature. Includes the Burst Burletta and Charged Burst Aphelion"),
        new("UIQuestParameterGroupMetaData_39", "Quest.Groups.Items.SpecificWeapon.Osprey", null, "Osprey Gun Group", "All Osprey variants"),
        new("UIQuestParameterGroupMetaData_4", "Quest.Groups.ChamberStations.AssemblyStation", null, " Assembly Station (All Levels)", "Any Assembly Station (All Levels)"),
        new("UIQuestParameterGroupMetaData_40", "Quest.Groups.Items.Shotguns", null, "Shotguns", "All Shotguns and their variants"),
        new("UIQuestParameterGroupMetaData_41", "Quest.Groups.Items.SpecificWeapon.Hairpin", null, "Hairpin Gun Group", "All Hairpin variants"),
        new("UIQuestParameterGroupMetaData_42", "Quest.Groups.Items.SpecificWeapon.Bettina", null, "Bettina Gun Group", "All Bettina variants"),
        new("UIQuestParameterGroupMetaData_43", "Quest.Groups.Items.SpecificWeapon.Kettle", null, "Kettle Gun Group", "All Kettle variants"),
        new("UIQuestParameterGroupMetaData_44", "Quest.Groups.Items.SpecificWeapon.Aphelion", null, "Aphelion Gun Group", "All Aphelion variants"),
        new("UIQuestParameterGroupMetaData_45", "Quest.Groups.Items.SpecificWeapon.Renegade", null, "Renegade Gun Group", "All Renegade variants"),
        new("UIQuestParameterGroupMetaData_46", "Quest.Groups.Items.SpecificWeapon.Anvil", null, "Anvil Gun Group", "All Anvil variants"),
        new("UIQuestParameterGroupMetaData_47", "Quest.Groups.Items.SpecificWeapon.Hullcracker", null, "Hullcracker Gun Group", "All Hullcracker variants"),
        new("UIQuestParameterGroupMetaData_48", "Quest.Groups.Items.SpecificWeapon.Rascal", null, "Rascal Gun Group", "All Rascal variants"),
        new("UIQuestParameterGroupMetaData_49", "Quest.Groups.Items.SpecificWeapon.Burletta", null, "Burletta Gun Group", "All Burletta variants"),
        new("UIQuestParameterGroupMetaData_5", "Quest.Groups.ChamberStations.ElectricalFabricator", null, "Electrical Fabricator All Levels", "Any Electrical Fabricator (All Levels)"),
        new("UIQuestParameterGroupMetaData_50", "Quest.Groups.Items.SpecificWeapon.IlToro", null, "Il Toro Gun Group", "All Il Toro variants"),
        new("UIQuestParameterGroupMetaData_51", "Quest.Groups.Items.SpecificWeapon.Canto", null, "Canto Gun Group", "All Canto variants"),
        new("UIQuestParameterGroupMetaData_52", "Quest.Groups.Items.SpecificWeapon.Jupiter", null, "Jupiter Gun Group", "All Jupiter variants"),
        new("UIQuestParameterGroupMetaData_53", "Quest.Groups.Enemies.ARCDealingFireDamage", 1, "ARC Dealing fire damage", "Includes all ARC that deal fire damage"),
        new("UIQuestParameterGroupMetaData_54", "Quest.Groups.Items.AllInstruments", null, "Instruments", "All instruments in the game"),
        new("UIQuestParameterGroupMetaData_6", "Quest.Groups.ChamberStations.LabStation", null, "Lab Station All Levels", "Any Lab Station (All Levels)"),
        new("UIQuestParameterGroupMetaData_7", "Quest.Groups.ChamberStations.MechanicalFabricator", null, "Mechanical Fabricator All Levels", "Any Mechanical Fabricator (All Levels)"),
        new("UIQuestParameterGroupMetaData_8", "Quest.Groups.ChamberStations.UtilityBench", null, "Utility Bench All Levels", "Any Utility Bench (All Levels)"),
        new("UIQuestParameterGroupMetaData_9", "Quest.Groups.ChamberStations.ArmorBench", null, "Armor Bench All Levels", "Any Armor Bench (All Levels)"),
    ];

    /// <summary>All 20 items from <c>DA_QuestObjectiveMetaData</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3QuestObjectiveItem> QuestObjectives { get; } = [
        new("UIQuestObjectiveDefinitionClassMetaDataItem_0", null, new(null, "DA5E9D9C41AF77476D08AA9F9C7CF486", "Deliver {Amount} {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_1", null, new(null, "557D703B4A4AEF649BEA83AA3113AD62", "Visit {POIVolume}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_10", null, new(null, "C2BA01084B9D1E6BC7DED3B16C0928AB", "Craft {Amount} {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_11", null, new(null, "12C1C32E41FFE0CF9DBBE0A198FA1DB4", "Buy {Amount} {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_12", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCOREACTIONS_EXTRACT", null)),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_13", null, new(null, "BFB044AC441C92A199E76AA60DCF6FC2", "Receive {Amount} damage")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_14", null, new(null, "F2D13B8F4C5D7F89C9B65BB3787D1609", "Play {Amount} Round(s)")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_15", null, new(null, "355156FC4923828B876A8F828F9B6E16", "Complete Quest: {Quest}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_16", null, new(null, "0C7ECB564DED69CE44B219ABB3A64818", "Heal {Amount} Players")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_17", null, new(null, "0BAEC7464D31EF77C0E491828786BD4D", "Destroy {Amount} Parts")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_18", null, new(null, "3E3448014F9B07595FE0A7809F84074F", "Deal Damage {Amount} Times")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_19", null, new(null, "EABC4D6C4DE37764C7F9B0818FE7490E", "Take {Amount} Photos")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_2", null, new(null, "B3462D3D4FE2619351119E9D7A2194CF", "Obtain {Amount} {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_3", null, new(null, "6857AD0449C578E48933FCA088686E94", "Kill {Amount} {Target}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_4", null, new(null, "96F7CE224481ACDC1E56819450229F65", "Deal {Amount} damage")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_5", null, new(null, "A54FE4764FEED4C66A90CD83133103A9", "Recycle {Amount} {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_6", null, new(null, "6962202544652BF5CFF62484370BBD30", "Ping {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_7", null, new(null, "2DA501814A16B5EDEC761BBDF34EEA71", "Sell {Amount} {Item}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_8", null, new(null, "055474BA4E6387C68376F48F28E54B56", "Interact with {Target}")),
        new("UIQuestObjectiveDefinitionClassMetaDataItem_9", null, new(null, "DA716FFB41BF27EF20CCD1A97E75B594", "Complete {Amount} {Cadence} Quests")),
    ];

    /// <summary>All 2 items from <c>DA_QuestObjectiveParameterMetadata</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3QuestObjectiveParameterItem> QuestObjectiveParameters { get; } = [
        new("UIQuestObjectiveParameterMetaDataItem_0", null, [new("UI.QuestObjective.TextPurpose.ObjectSingular", new(null, "C8EF45204DA095B31392208D2C0481F9", "Spaceport"))]),
        new("UIQuestObjectiveParameterMetaDataItem_2", null, [new("UI.QuestObjective.TextPurpose.ObjectSingular", new(null, "8DF6778D43467FA1AC915B852A4E8DA6", "Metal Scrap")), new("UI.QuestObjective.TextPurpose.ObjectPlural", new(null, "7F69B1D74B23D46BA7AB998FE8F05B13", "Metal Scraps"))]),
    ];

    /// <summary>All 21 items from <c>DA_ScoreMetaData</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3ScoreItem> Scores { get; } = [
        new("UIScoreMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_DOUBLE_KILL", null)),
        new("UIScoreMetaDataItem_1", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_TRIPLE_KILL", null)),
        new("UIScoreMetaDataItem_17", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_BARON_SLAYER", null)),
        new("UIScoreMetaDataItem_18", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_MELEE_KILL", null)),
        new("UIScoreMetaDataItem_19", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_STUN_BOSS", null)),
        new("UIScoreMetaDataItem_2", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_QUADRUPLE_KILL", null)),
        new("UIScoreMetaDataItem_20", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_STUN_MINION", null)),
        new("UIScoreMetaDataItem_21", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_ACTIVATE_OUTPOST", null)),
        new("UIScoreMetaDataItem_22", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_ACTIVATE_RADAR", null)),
        new("UIScoreMetaDataItem_23", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_FIRST_CRAFT", null)),
        new("UIScoreMetaDataItem_24", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_LEGENDARY_CRAFTER", null)),
        new("UIScoreMetaDataItem_25", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_HEAL_OTHER_PLAYER", null)),
        new("UIScoreMetaDataItem_26", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_HEAL_SQUAD", null)),
        new("UIScoreMetaDataItem_27", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_REVIVE_OTHER_PLAYER", null)),
        new("UIScoreMetaDataItem_28", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_REVIVE_SQUAD_MATE", null)),
        new("UIScoreMetaDataItem_29", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_SQUAD_SAVIOR", null)),
        new("UIScoreMetaDataItem_3", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_KILL", null)),
        new("UIScoreMetaDataItem_36", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_KILL_ASSIST", null)),
        new("UIScoreMetaDataItem_4", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_QUEEN_SLAYER", null)),
        new("UIScoreMetaDataItem_57", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_VICTORY", null)),
        new("UIScoreMetaDataItem_58", null, new("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", "ID_XPSCORE_DEFEAT", null)),
    ];

    /// <summary>All 19 items from <c>DA_SessionModifierMetaData</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3SessionModifierItem> SessionModifiers { get; } = [
        new("UISessionModifierMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_POWER_RECHARGE_INCREASE_100_PERCENT", null)),
        new("UISessionModifierMetaDataItem_1", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_FASTER_DBNO_BLEEDOUT", null)),
        new("UISessionModifierMetaDataItem_10", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_PLAYER_HEALTH_REGEN", null)),
        new("UISessionModifierMetaDataItem_11", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_LOOT_INCREASE_1000_PERCENT", null)),
        new("UISessionModifierMetaDataItem_12", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_LOOT_INCREASE_1000_PERCENT", null)),
        new("UISessionModifierMetaDataItem_13", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_LESS_LOOT_BOXES_25_PERCENT", null)),
        new("UISessionModifierMetaDataItem_14", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_MORE_LOOT_ENEMIES", null)),
        new("UISessionModifierMetaDataItem_15", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_LESS_LOOT_ENEMIES", null)),
        new("UISessionModifierMetaDataItem_16", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_MORE_LOOT_ENEMIES", null)),
        new("UISessionModifierMetaDataItem_17", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_NO_RESPAWNS", null)),
        new("UISessionModifierMetaDataItem_18", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_UNLIMITED_RESPAWNS", null)),
        new("UISessionModifierMetaDataItem_2", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_SLOWER_DBNO_BLEEDOUT", null)),
        new("UISessionModifierMetaDataItem_3", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_FASTER_DBNO_BLEEDOUT", null)),
        new("UISessionModifierMetaDataItem_4", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_ENEMY_DEAL_LESS_DAMAGE_60_PERCENT", null)),
        new("UISessionModifierMetaDataItem_5", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_ENEMY_DEAL_DAMAGE_100_PERCENT", null)),
        new("UISessionModifierMetaDataItem_6", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_PLAYER_DEAL_MORE_DAMAGE", null)),
        new("UISessionModifierMetaDataItem_7", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_ENEMY_DAMAGE_VULNERABILITY_50_PERCENT", null)),
        new("UISessionModifierMetaDataItem_8", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_PLAYER_DAMAGE_RESISTANCE_50_PERCENT", null)),
        new("UISessionModifierMetaDataItem_9", null, new("/Game/Pioneer/UI/Localization/ST_SessionModifiers.ST_SessionModifiers", "ID_SESSIONMODIFIERS_MORE_PLAYER_HEALTH_50_PERCENT", null)),
    ];

    /// <summary>All 4 items from <c>DA_WeaponTargetingMetaData</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3WeaponTargetingItem> WeaponTargetings { get; } = [
        new("UIWeaponTargetingMetaDataItem_0", new("/Game/Pioneer/UI/Localization/ST_WeaponMods.ST_WeaponMods", "ID_WEAPONMODS_MANUAL_TARGETING", null)),
        new("UIWeaponTargetingMetaDataItem_1", new("/Game/Pioneer/UI/Localization/ST_WeaponMods.ST_WeaponMods", "ID_WEAPONMODS_SMART_TARGETING", null)),
        new("UIWeaponTargetingMetaDataItem_2", new("/Game/Pioneer/UI/Localization/ST_WeaponMods.ST_WeaponMods", "ID_WEAPONMODS_LOCK_ON_TARGETING", null)),
        new("UIWeaponTargetingMetaDataItem_6", new("/Game/Pioneer/UI/Localization/ST_WeaponMods.ST_WeaponMods", "ID_WEAPONMODS_AUTOMATIC_TARGETING", null)),
    ];

    /// <summary>All 1 item from <c>DA_UIMetaData_InfoModal_MapRotation</c>.</summary>
    public static ImmutableArray<UiMetaDataBatch3InfoModalItem> InfoModals { get; } = [
        new("UIInfoModalMetaDataItem_0", "UI.Notification.InfoModal.Type.MapRotation", new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_HEADER_ALT2", null), new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_GENERAL", null), [new(new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_FAQ_HEADER_1", null), new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_FAQ_DESC_1_ALT", null)), new(new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_FAQ_HEADER_2", null), new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_FAQ_DESC_2", null)), new(new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_FAQ_HEADER_3", null), new("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MAP_MAP_ROTATION_INFO_MODAL_DESCRIPTION_FAQ_DESC_3", null))], "/Game/Pioneer/UI/Assets/Images/T_UI_MapRotation_01.T_UI_MapRotation_01", 0.80000000000000004, 0.5),
    ];

    /// <summary>All 13 <c>DA_UIMetaData_InventoryFilter_*</c> packages in batch 3.</summary>
    public static ImmutableArray<UiMetaDataBatch3InventoryFilterItem> InventoryFilters { get; } = [
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_All", "DA_UIMetaData_InventoryFilter_All", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.All", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_ALL", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_All.T_UI_ItemCategory_All", new(["UI.ItemClassification"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Ammo", "DA_UIMetaData_InventoryFilter_Ammo", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Ammunition", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_AMMUNITION", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Ammunition.T_UI_ItemCategory_Ammunition", new(["UI.ItemClassification.Category.RiflePayload"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.RiflePayload )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Armor", "DA_UIMetaData_InventoryFilter_Armor", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Armor", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_ARMOR", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor.T_UI_ItemCategory_Armor", new(["UI.ItemClassification.Category.Armor"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Armor )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Augment", "DA_UIMetaData_InventoryFilter_Augment", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Augment", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_AUGMENTATIONS", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Augmentation.T_UI_ItemCategory_Augmentation", new(["UI.ItemClassification.Category.Augment"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Augment )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Beds", "DA_UIMetaData_InventoryFilter_Beds", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Furniture.Beds", new("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_BEDS", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Bed.T_UI_Category_Bed", new(["UI.ItemClassification.Category.Furniture.Beds"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Furniture.Beds )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Crafting", "DA_UIMetaData_InventoryFilter_Crafting", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.CraftingItems", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_CRAFTINGMATERIALS", null), "/Game/Pioneer/Core/UI/UI_Elements/Icons/T_UI_Icon_Crafting.T_UI_Icon_Crafting", new(["UI.ItemClassification.Category.CraftingMaterial"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.CraftingMaterial )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Decoration", "DA_UIMetaData_InventoryFilter_Decoration", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Furniture.Decoration", new("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_DECORATION", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Decoration.T_UI_Category_Decoration", new(["UI.ItemClassification.Category.Furniture.Decoration"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Furniture.Decoration )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Keys", "DA_UIMetaData_InventoryFilter_Keys", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Keys", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_KEYS", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Key.T_UI_Utility_Key", new(["UI.ItemClassification.Category.Utility.Key"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Utility.Key )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Lighting", "DA_UIMetaData_InventoryFilter_Lighting", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Furniture.Lighting", new("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_LIGHTING", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Lamp.T_UI_Category_Lamp", new(["UI.ItemClassification.Category.Furniture.Lighting"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Furniture.Lighting )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Misc", "DA_UIMetaData_InventoryFilter_Misc", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Misc", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_MISC", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Misc.T_UI_ItemCategory_Misc", new(["UI.ItemClassification.Category.Misc", "UI.ItemClassification.Category.Recipe"], [0, 1, 1, 2, 0, 1], " ANY( UI.ItemClassification.Category.Misc,\n UI.ItemClassification.Category.Recipe )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Mods", "DA_UIMetaData_InventoryFilter_Mods", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Modifications", new("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_FILTER_MODIFICATIONS", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Modification.T_UI_ItemCategory_Modification", new(["UI.ItemClassification.Category.Modification"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Modification )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Seating", "DA_UIMetaData_InventoryFilter_Seating", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Furniture.Seating", new("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_SEATING", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Chair.T_UI_Category_Chair", new(["UI.ItemClassification.Category.Furniture.Seating"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Furniture.Seating )")),
        new("/Game/Pioneer/UI/MetaData/InventoryFilter/DA_UIMetaData_InventoryFilter_Storage", "DA_UIMetaData_InventoryFilter_Storage", UiMetaDataSchemaError, null, "UIInventoryFilterMetaDataItem_0", "UI.Inventory.CategoryFilter.Furniture.Storage", new("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", "ID_OUTPOST_FURNITURE_STORAGE", null), "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Category_Storage.T_UI_Category_Storage", new(["UI.ItemClassification.Category.Furniture.Storage"], [0, 1, 1, 1, 0], " ANY( UI.ItemClassification.Category.Furniture.Storage )")),
    ];
}
