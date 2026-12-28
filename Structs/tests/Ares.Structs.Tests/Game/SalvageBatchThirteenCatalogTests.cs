using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch 13 salvage definitions and explicit nulls for absent/unresolved fields.</summary>
public sealed class SalvageBatchThirteenCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_salvage_entries_with_shared_metadata_and_null_unresolved_refs()
    {
        Assert.Equal(10, SalvageBatchThirteenCatalog.All.Length);
        Assert.Equal(10, SalvageBatchThirteenCatalog.All.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirteenCatalog.All.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirteenCatalog.All.Select(e => e.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(SalvageBatchThirteenCatalog.All, entry =>
        {
            Assert.Equal(12, entry.Purpose);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.CanDrop);
            Assert.Null(entry.PickupEffectsPath);
            Assert.Null(entry.DropEffectsPath);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.ItemAnimationContainerPath);
        });
    }

    [Fact]
    public void Mat_arc_core_matches_consumable_repair_properties_and_context_actions()
    {
        SalvageBatchThirteenEntry core = SalvageBatchThirteenCatalog.MatArcCore;
        Assert.Equal("DA_Item_Salvage_Mat_ARC_Core", core.AssetName);
        Assert.Equal(2, core.ItemCategory);
        Assert.Equal(0.5, core.Weight);
        Assert.Equal(5, core.MaxStackCount);
        Assert.Equal(446, core.SerialSize);
        Assert.Equal("/Game/Pioneer/Items/Salvage/Mat_ARC_Core/BP_ItemActor_Salvage_Mat_ARC_Core.BP_ItemActor_Salvage_Mat_ARC_Core_C", core.ItemActorClass);
        Assert.Equal(1, core.InputReleasedEndUseReason);
        Assert.Equal(1.5, core.PickupMeshUniformScale);
        Assert.True(core.ConsumedOnUse);
        Assert.True(core.ConsumedOnUseSecondary);
        Assert.Equal(["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], core.StaticLootAvoidGroups);
        Assert.Equal(["Inventory.ItemType.Improvised", "Inventory.ItemType.Consumable"], core.InventoryItemTypeTags);
        Assert.Equal(-6, core.PickupEffectsImportIndex);
        Assert.Equal(-5, core.DropEffectsImportIndex);
        Assert.Equal(-18, core.PersistenceDataAssetImportIndex);
        Assert.Equal(-8, core.ItemAnimationContainerImportIndex);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use", core.OnUseEffectAsset);
        Assert.Equal(core.OnUseEffectAsset, core.OnUseSecondaryEffectAsset);

        Assert.NotNull(core.ContextActions);
        Assert.Equal(2, core.ContextActions.Value.Length);
        Assert.Equal("ID_INGAMEINTERACTIONS_REPAIR_OWN_ARMOR", core.ContextActions.Value[0].ActionStringTableKey);
        Assert.Equal("ID_INGAMEINTERACTIONS_REPAIR_OTHER_ARMOR", core.ContextActions.Value[1].ActionStringTableKey);
        Assert.Null(core.ContextActions.Value[0].EnhancedInputActionPath);
        Assert.Null(core.ContextActions.Value[1].EnhancedInputActionPath);
    }

    [Fact]
    public void Standard_salvage_entries_match_extracted_fields_and_leave_absent_collections_null()
    {
        SalvageBatchThirteenEntry magnet = SalvageBatchThirteenCatalog.Magnet;
        Assert.Equal(0.25, magnet.Weight);
        Assert.Equal(15, magnet.MaxStackCount);
        Assert.Null(magnet.StaticLootAvoidGroups);
        Assert.NotNull(magnet.StaticLootPlacement);
        Assert.Equal(3, magnet.StaticLootPlacement.Value.Length);

        SalvageBatchThirteenEntry accelerator = SalvageBatchThirteenCatalog.MagneticAccelerator;
        Assert.Equal(1.0, accelerator.Weight);
        Assert.Equal(3, accelerator.MaxStackCount);
        Assert.Null(accelerator.StaticLootAvoidGroups);

        SalvageBatchThirteenEntry magnetron = SalvageBatchThirteenCatalog.Magnetron;
        Assert.Equal(1.5, magnetron.Weight);
        Assert.Equal(3, magnetron.MaxStackCount);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Exodus"], magnetron.StaticLootAvoidGroups);
        Assert.Equal(["Online.Release.1.2"], magnetron.Tags);

        SalvageBatchThirteenEntry tazza = SalvageBatchThirteenCatalog.MajolicaTazza01;
        Assert.Equal(0.5, tazza.Weight);
        Assert.Equal(3, tazza.MaxStackCount);
        Assert.Null(tazza.StaticLootAvoidGroups);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], tazza.InventoryItemTypeTags);
        Assert.Equal("DialogueBucketParameter.Item.FancyPlate", tazza.DialogueObjectTag);

        SalvageBatchThirteenEntry metal = SalvageBatchThirteenCatalog.MatArcMetal;
        Assert.Equal(0.25, metal.Weight);
        Assert.Equal(15, metal.MaxStackCount);
        Assert.Null(metal.StaticLootAvoidGroups);
        Assert.Null(metal.StaticLootPlacement);

        Assert.Equal(0.3, SalvageBatchThirteenCatalog.MatArcCircuitBoard.Weight);
        Assert.Equal(0.3, SalvageBatchThirteenCatalog.MatArcMechanism.Weight);
        Assert.Equal(1.0, SalvageBatchThirteenCatalog.MatBaronCloth.Weight);
        Assert.Equal(1.0, SalvageBatchThirteenCatalog.MatBaronIngot.Weight);
    }
}
