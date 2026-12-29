using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted salvage item definitions (batch 1) and explicit null handling for absent/unresolved fields.</summary>
public sealed class ExtractedSalvageBatch1CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_salvage_items_with_shared_metadata_and_null_unresolved_refs()
    {
        Assert.Equal(10, ExtractedSalvageBatch1Catalog.All.Length);
        Assert.Equal(10, ExtractedSalvageBatch1Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedSalvageBatch1Catalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedSalvageBatch1Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedSalvageBatch1Catalog.All.Select(item => item.DefaultPickupMesh).Distinct(StringComparer.Ordinal).Count());

        foreach (ExtractedSalvageItemDefinition item in ExtractedSalvageBatch1Catalog.All)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.False(string.IsNullOrEmpty(item.DialogueObjectTag));
            Assert.NotEmpty(item.Tags);
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Ancient_fort_security_code_leaves_absent_fields_explicitly_null()
    {
        ExtractedSalvageItemDefinition keyCode = ExtractedSalvageBatch1Catalog.AncientFortSecurityCode;
        Assert.Equal("AncientFortSecurityCode", keyCode.Name);
        Assert.Null(keyCode.Weight);
        Assert.Null(keyCode.MaxStackCount);
        Assert.Null(keyCode.DropTags);
        Assert.Null(keyCode.StaticLootAvoidGroups);
        Assert.Null(keyCode.StaticLootPlacement);
        Assert.Equal(["Online.Release.Base"], keyCode.Tags);
        Assert.Equal(["Inventory.ItemType.Misc.KeyCode"], keyCode.InventoryItemTypeTags);
    }

    [Fact]
    public void Stack_weights_and_drop_tags_match_extracted_properties()
    {
        Assert.Equal(0.5, ExtractedSalvageBatch1Catalog.ArcMemoryCard.Weight);
        Assert.Equal(3, ExtractedSalvageBatch1Catalog.ArcMemoryCard.MaxStackCount);
        Assert.Equal(["Item.Drop.Category.Area.ARC", "Item.Drop.Type.Salvage.Material.Epic"], ExtractedSalvageBatch1Catalog.ArcMemoryCard.DropTags!.Value);
        Assert.Equal(["Online.Release.2.0", "Research.ItemType.Study"], ExtractedSalvageBatch1Catalog.ArcMemoryCard.Tags);
        Assert.Null(ExtractedSalvageBatch1Catalog.ArcMemoryCard.StaticLootPlacement);

        Assert.Equal(3.0, ExtractedSalvageBatch1Catalog.Accordion01.Weight);
        Assert.Equal(3, ExtractedSalvageBatch1Catalog.Accordion01.MaxStackCount);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], ExtractedSalvageBatch1Catalog.Accordion01.StaticLootAvoidGroups!.Value);
        Assert.Equal(5, ExtractedSalvageBatch1Catalog.Accordion01.StaticLootPlacement!.Value.Length);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"], ExtractedSalvageBatch1Catalog.Accordion01.Tags);

        Assert.Equal(0.5, ExtractedSalvageBatch1Catalog.AdvancedArcPowercell.Weight);
        Assert.Equal(5, ExtractedSalvageBatch1Catalog.AdvancedArcPowercell.MaxStackCount);
        Assert.Null(ExtractedSalvageBatch1Catalog.AdvancedArcPowercell.StaticLootAvoidGroups);
        Assert.Null(ExtractedSalvageBatch1Catalog.AdvancedArcPowercell.StaticLootPlacement);

        Assert.Equal(1.0, ExtractedSalvageBatch1Catalog.AdvancedElectricalComponents.Weight);
        Assert.Equal(5, ExtractedSalvageBatch1Catalog.AdvancedElectricalComponents.MaxStackCount);
        Assert.Equal(2, ExtractedSalvageBatch1Catalog.AdvancedElectricalComponents.StaticLootPlacement!.Value.Length);

        Assert.Equal(1.0, ExtractedSalvageBatch1Catalog.AdvancedGunParts.Weight);
        Assert.Equal(5, ExtractedSalvageBatch1Catalog.AdvancedGunParts.MaxStackCount);
        Assert.Single(ExtractedSalvageBatch1Catalog.AdvancedGunParts.StaticLootPlacement!.Value);

        Assert.Equal(2.0, ExtractedSalvageBatch1Catalog.AlarmClock.Weight);
        Assert.Equal(3, ExtractedSalvageBatch1Catalog.AlarmClock.MaxStackCount);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], ExtractedSalvageBatch1Catalog.AlarmClock.StaticLootAvoidGroups!.Value);
        Assert.Equal(3, ExtractedSalvageBatch1Catalog.AlarmClock.StaticLootPlacement!.Value.Length);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"], ExtractedSalvageBatch1Catalog.AlarmClock.Tags);

        Assert.Equal(1.0, ExtractedSalvageBatch1Catalog.AntiSeptic.Weight);
        Assert.Equal(5, ExtractedSalvageBatch1Catalog.AntiSeptic.MaxStackCount);
        Assert.Equal(4, ExtractedSalvageBatch1Catalog.AntiSeptic.StaticLootPlacement!.Value.Length);

        Assert.Equal(1.0, ExtractedSalvageBatch1Catalog.ArcCoolant01.Weight);
        Assert.Equal(3, ExtractedSalvageBatch1Catalog.ArcCoolant01.MaxStackCount);
        Assert.Single(ExtractedSalvageBatch1Catalog.ArcCoolant01.StaticLootPlacement!.Value);
        Assert.Equal("Socket.LootContainer.ARC.Parasitic.Lid", ExtractedSalvageBatch1Catalog.ArcCoolant01.StaticLootPlacement.Value[0].SocketTag);

        Assert.Equal(1.0, ExtractedSalvageBatch1Catalog.ArcImpureCoolant01.Weight);
        Assert.Equal(3, ExtractedSalvageBatch1Catalog.ArcImpureCoolant01.MaxStackCount);
        Assert.Single(ExtractedSalvageBatch1Catalog.ArcImpureCoolant01.StaticLootPlacement!.Value);
        Assert.Equal("Socket.LootContainer.ARC.Parasitic.Lid", ExtractedSalvageBatch1Catalog.ArcImpureCoolant01.StaticLootPlacement.Value[0].SocketTag);
    }
}
