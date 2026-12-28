using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from UI metadata batch 9.</summary>
public sealed record UiMetaDataBatch9LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record for a purchasable offer extracted from batch 9.</summary>
public sealed record UiMetaDataBatch9PurchasableOfferPersistenceItem(string PackagePath, string AssetName, string? IdentifierTag, int? AssetId);

/// <summary>Purchasable offer data asset extracted from batch 9 (unresolved import refs left null).</summary>
public sealed record UiMetaDataBatch9PurchasableOfferItem(string PackagePath, string AssetName, string? PersistenceDataAssetPath, int? DevelopmentAvailability);

/// <summary>Purchasable offer UI metadata package and inner item extracted from batch 9.</summary>
public sealed record UiMetaDataBatch9PurchasableOfferMetaDataItem(string PackagePath, string AssetName, string OuterSchemaStatus, string? OuterProperties, string ExportName, string? PersistenceDataAssetPath, UiMetaDataBatch9LocalizedString? OfferTitle, string? OfferImagePath, int? OfferType);

/// <summary>
/// Verbatim catalog of the 25 packages (33 exports: 25 complete, 8 undecoded outer UIMetaDataAsset errors left null)
/// extracted from <c>/Game/Pioneer/UI/MetaData/</c> in <c>next-batch-ui-metadata-9.json</c>.
/// </summary>
public static class UiMetaDataBatchNineCatalog
{
    /// <summary>Exact schema error emitted for undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports.</summary>
    public const string UiMetaDataSchemaError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 <c>DA_Persistence_PurchasableOffer_ItemPackage_*</c> packages in batch 9.</summary>
    public static ImmutableArray<UiMetaDataBatch9PurchasableOfferPersistenceItem> PurchasableOfferPersistences { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ImprovisationPack/DA_Persistence_PurchasableOffer_ItemPackage_ImprovisationPack", "DA_Persistence_PurchasableOffer_ItemPackage_ImprovisationPack", "Online.PurchasableOffer.ItemPackage.ImprovisationPack", -1166445323),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/KeyPack/DA_Persistence_PurchasableOffer_ItemPackage_KeyPack", "DA_Persistence_PurchasableOffer_ItemPackage_KeyPack", "Online.PurchasableOffer.ItemPackage.KeyPack", 1261896032),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/LootInPeaceBundle/DA_Persistence_PurchasableOffer_ItemPackage_LootInPeaceBundle", "DA_Persistence_PurchasableOffer_ItemPackage_LootInPeaceBundle", "Online.PurchasableOffer.ItemPackage.LootInPeaceBundle", 141769068),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/MedicPack/DA_Persistence_PurchasableOffer_ItemPackage_MedicPack", "DA_Persistence_PurchasableOffer_ItemPackage_MedicPack", "Online.PurchasableOffer.ItemPackage.MedicPack", -339423236),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/NinjaBundle/DA_Persistence_PurchasableOffer_ItemPackage_NinjaBundle", "DA_Persistence_PurchasableOffer_ItemPackage_NinjaBundle", "Online.PurchasableOffer.ItemPackage.NinjaBundle", 1702684923),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/PartyBundle/DA_Persistence_PurchasableOffer_ItemPackage_PartyBundle", "DA_Persistence_PurchasableOffer_ItemPackage_PartyBundle", "Online.PurchasableOffer.ItemPackage.PartyBundle", 27452590),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/RockerBundle/DA_Persistence_PurchasableOffer_ItemPackage_RockerBundle", "DA_Persistence_PurchasableOffer_ItemPackage_RockerBundle", "Online.PurchasableOffer.ItemPackage.RockerBundle", 42235700),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ScoutBundle/DA_Persistence_PurchasableOffer_ItemPackage_ScoutBundle", "DA_Persistence_PurchasableOffer_ItemPackage_ScoutBundle", "Online.PurchasableOffer.ItemPackage.ScoutBundle", 1593193587),
    ];

    /// <summary>All 9 <c>DA_PurchasableOffer_*</c> packages in batch 9.</summary>
    public static ImmutableArray<UiMetaDataBatch9PurchasableOfferItem> PurchasableOffers { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GoalieBundle/DA_PurchasableOffer_GoalieBundle", "DA_PurchasableOffer_GoalieBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ImprovisationPack/DA_PurchasableOffer_ImprovisationPack", "DA_PurchasableOffer_ImprovisationPack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/KeyPack/DA_PurchasableOffer_KeyPack", "DA_PurchasableOffer_KeyPack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/LootInPeaceBundle/DA_PurchasableOffer_LootInPeaceBundle", "DA_PurchasableOffer_LootInPeaceBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/MedicPack/DA_PurchasableOffer_MedicPack", "DA_PurchasableOffer_MedicPack", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/NinjaBundle/DA_PurchasableOffer_NinjaBundle", "DA_PurchasableOffer_NinjaBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/PartyBundle/DA_PurchasableOffer_PartyBundle", "DA_PurchasableOffer_PartyBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/RockerBundle/DA_PurchasableOffer_RockerBundle", "DA_PurchasableOffer_RockerBundle", null, 2),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ScoutBundle/DA_PurchasableOffer_ScoutBundle", "DA_PurchasableOffer_ScoutBundle", null, 2),
    ];

    /// <summary>All 8 <c>DA_UIMetadata_PurchasableOffer_ItemPackage_*</c> packages in batch 9.</summary>
    public static ImmutableArray<UiMetaDataBatch9PurchasableOfferMetaDataItem> PurchasableOfferMetaDataItems { get; } = [
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/GoalieBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_GoalieBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_GoalieBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_PROTECTION", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/ImprovisationPack/DA_UIMetadata_PurchasableOffer_ItemPackage_ImprovisationPack", "DA_UIMetadata_PurchasableOffer_ItemPackage_ImprovisationPack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_IMPROVISATION", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/KeyPack/DA_UIMetadata_PurchasableOffer_ItemPackage_KeyPack", "DA_UIMetadata_PurchasableOffer_ItemPackage_KeyPack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_KEYHOLDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/LootInPeaceBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_LootInPeaceBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_LootInPeaceBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_PROTECTION", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/MedicPack/DA_UIMetadata_PurchasableOffer_ItemPackage_MedicPack", "DA_UIMetadata_PurchasableOffer_ItemPackage_MedicPack", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_MEDIC", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/NinjaBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_NinjaBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_NinjaBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_NINJA", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/PartyBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_PartyBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_PartyBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_MAYHEM", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
        new("/Game/Pioneer/UI/MetaData/PurchasableOffers/ItemPackage/RockerBundle/DA_UIMetadata_PurchasableOffer_ItemPackage_RockerBundle", "DA_UIMetadata_PurchasableOffer_ItemPackage_RockerBundle", UiMetaDataSchemaError, null, "UIPurchasableOfferMetaDataItem_0", null, new("/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLE_ITEMBUNDLE_PYROJAMPACK", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Crates/T_UI_Deck_Crate_Generic_1x1.T_UI_Deck_Crate_Generic_1x1", 5),
    ];
}
