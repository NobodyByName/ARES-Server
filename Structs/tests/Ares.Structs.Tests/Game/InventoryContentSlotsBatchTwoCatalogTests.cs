using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="InventoryContentSlotsBatchTwoCatalog"/>.
/// </summary>
public sealed class InventoryContentSlotsBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedFinalBatchBreakdown()
    {
        ImmutableArray<InventoryContentSlotPersistenceDefinition> persistence = InventoryContentSlotsBatchTwoCatalog.PersistenceAssets;
        ImmutableArray<InventoryContentSlotUiMetaDataDefinition> uiMetaData = InventoryContentSlotsBatchTwoCatalog.UiMetaDataAssets;

        Assert.Equal(7, persistence.Length);
        Assert.Equal(22, uiMetaData.Length);
        Assert.Equal(8, uiMetaData.Count(u => u.IsModSlot));
        Assert.Equal(14, uiMetaData.Count(u => !u.IsModSlot));
        Assert.Equal(29, persistence.Length + uiMetaData.Length);
        Assert.Equal(7, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.All(uiMetaData, u => Assert.Null(u.OuterPayload));
        Assert.All(uiMetaData, u => Assert.Null(u.PersistenceDataAsset));
        Assert.All(uiMetaData, u => Assert.Null(u.EmptySlotTooltipSource));
    }

    [Fact]
    public void RepresentativeSlots_PreserveVerbatimTagsIdsAndImagePaths()
    {
        InventoryContentSlotPersistenceDefinition xlSafePocket = InventoryContentSlotsBatchTwoCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_Inventory_ContentSlot_XLSafePocket");
        InventoryContentSlotPersistenceDefinition meleeAny = InventoryContentSlotsBatchTwoCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_Inventory_ContentSlot_MeleeWeapon_Generic");
        InventoryContentSlotUiMetaDataDefinition armorGeneric = InventoryContentSlotsBatchTwoCatalog.UiMetaDataAssets
            .Single(u => u.AssetName == "DA_UIMetaData_ContentSlot_Armor_Generic");
        InventoryContentSlotUiMetaDataDefinition underBarrel = InventoryContentSlotsBatchTwoCatalog.UiMetaDataAssets
            .Single(u => u.AssetName == "DA_UIMetaData_ModSlot_UnderBarrel");

        Assert.Equal("Online.Item.Inventory.ContentSlot.XLSafePocket", xlSafePocket.IdentifierTag);
        Assert.Equal(2116860288, xlSafePocket.AssetId);
        Assert.Equal("Online.Item.Inventory.ContentSlot.MeleeWeapon.Any", meleeAny.IdentifierTag);
        Assert.Equal(-666604429, meleeAny.AssetId);
        Assert.Equal("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Generic_Armour.T_UI_Generic_Armour", armorGeneric.EmptySlotImagePath);
        Assert.Equal("ID_WEAPONMODS_EMPTY_SLOT_FOR_AN_UNDERBARREL_MOD", underBarrel.EmptySlotTooltipKey);
    }
}
