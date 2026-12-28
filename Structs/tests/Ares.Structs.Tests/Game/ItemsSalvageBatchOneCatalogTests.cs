using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted salvage packages (13 persistence + 12 UI metadata) in items salvage batch 1.</summary>
public sealed class ItemsSalvageBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(13, ItemsSalvageBatchOneCatalog.AllPersistence.Length);
        Assert.Equal(12, ItemsSalvageBatchOneCatalog.AllMetaData.Length);

        HashSet<int> assetIds = ItemsSalvageBatchOneCatalog.AllPersistence
            .Select(static x => x.AssetId)
            .ToHashSet();
        Assert.Equal(13, assetIds.Count);

        HashSet<string> allPackages = ItemsSalvageBatchOneCatalog.AllPersistence
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsSalvageBatchOneCatalog.AllMetaData.Select(static x => x.DataAssetPackage))
            .ToHashSet(StringComparer.Ordinal);
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("Online.Item.Salvage.ARCMemoryCard", ItemsSalvageBatchOneCatalog.PersistenceARCMemoryCard.IdentifierTag);
        Assert.Equal(1923062356, ItemsSalvageBatchOneCatalog.PersistenceARCMemoryCard.AssetId);

        Assert.Equal("Online.Item.Salvage.ARCRaidToken", ItemsSalvageBatchOneCatalog.PersistenceARCRaidToken.IdentifierTag);
        Assert.Equal(1814042366, ItemsSalvageBatchOneCatalog.PersistenceARCRaidToken.AssetId);

        Assert.Equal("Online.Item.Salvage.Accordion_01", ItemsSalvageBatchOneCatalog.PersistenceAccordion01.IdentifierTag);
        Assert.Equal(-141877207, ItemsSalvageBatchOneCatalog.PersistenceAccordion01.AssetId);

        Assert.Equal("Online.Item.Salvage.AdvancedARCPowercell", ItemsSalvageBatchOneCatalog.PersistenceAdvancedARCPowercell.IdentifierTag);
        Assert.Equal(246081482, ItemsSalvageBatchOneCatalog.PersistenceAdvancedARCPowercell.AssetId);

        Assert.Equal("Online.Item.Salvage.AdvancedElectricalComponents", ItemsSalvageBatchOneCatalog.PersistenceAdvancedElectricalComponents.IdentifierTag);
        Assert.Equal(-770265029, ItemsSalvageBatchOneCatalog.PersistenceAdvancedElectricalComponents.AssetId);

        Assert.Equal("Online.Item.Salvage.AdvancedGunParts", ItemsSalvageBatchOneCatalog.PersistenceAdvancedGunParts.IdentifierTag);
        Assert.Equal(-926389249, ItemsSalvageBatchOneCatalog.PersistenceAdvancedGunParts.AssetId);

        Assert.Equal("Online.Item.Salvage.AlarmClock", ItemsSalvageBatchOneCatalog.PersistenceAlarmClock.IdentifierTag);
        Assert.Equal(-428713325, ItemsSalvageBatchOneCatalog.PersistenceAlarmClock.AssetId);

        Assert.Equal("Online.Item.Salvage.AncientFortSecurityCode", ItemsSalvageBatchOneCatalog.PersistenceAncientFortSecurityCode.IdentifierTag);
        Assert.Equal(-2134681974, ItemsSalvageBatchOneCatalog.PersistenceAncientFortSecurityCode.AssetId);

        Assert.Equal("Online.Item.Salvage.AntiSeptic", ItemsSalvageBatchOneCatalog.PersistenceAntiSeptic.IdentifierTag);
        Assert.Equal(1332241414, ItemsSalvageBatchOneCatalog.PersistenceAntiSeptic.AssetId);

        Assert.Equal("Online.Item.Salvage.Mat_Intact_Baron_Reagents", ItemsSalvageBatchOneCatalog.PersistenceArcCoolant01.IdentifierTag);
        Assert.Equal(421801273, ItemsSalvageBatchOneCatalog.PersistenceArcCoolant01.AssetId);

        Assert.Equal("Online.Item.Salvage.Mat_Baron_Reagents", ItemsSalvageBatchOneCatalog.PersistenceArcImpureCoolant01.IdentifierTag);
        Assert.Equal(1729534311, ItemsSalvageBatchOneCatalog.PersistenceArcImpureCoolant01.AssetId);

        Assert.Equal("Online.Item.Salvage.ArchiveDeskLamp", ItemsSalvageBatchOneCatalog.PersistenceArchiveDeskLamp.IdentifierTag);
        Assert.Equal(922990939, ItemsSalvageBatchOneCatalog.PersistenceArchiveDeskLamp.AssetId);

        Assert.Equal("Online.Item.Salvage.AscensionFragments", ItemsSalvageBatchOneCatalog.PersistenceAscensionFragments.IdentifierTag);
        Assert.Equal(1358208668, ItemsSalvageBatchOneCatalog.PersistenceAscensionFragments.AssetId);
    }

    [Fact]
    public void MetaDataEntriesPreserveExactKeysTraitsAndExplicitNulls()
    {
        Assert.All(ItemsSalvageBatchOneCatalog.AllMetaData, static item =>
        {
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.OuterMetaDataProperties);
            Assert.NotNull(item.IconPath);
            Assert.NotNull(item.BigIconPath);
        });

        ItemsSalvageBatch1MetaDataDefinition memoryCard = ItemsSalvageBatchOneCatalog.UiARCMemoryCard;
        Assert.Equal("ID_ITEMNAMES_ARCMEMORYCARD", memoryCard.ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_ARCMEMORYCARD_DESCRIPTION", memoryCard.DescriptionKey);
        Assert.Equal(4, memoryCard.QualityLevel);
        Assert.Null(memoryCard.Traits);

        ItemsSalvageBatch1MetaDataDefinition code = ItemsSalvageBatchOneCatalog.UiAncientFortSecurityCode;
        Assert.Equal("ID_ITEMNAMES_ANCIENT_FORT_SECURITY_CODE", code.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_SECURITYCODE", code.DescriptionKey);
        Assert.Null(code.QualityLevel);
        Assert.NotNull(code.Traits);
        ItemsSalvageBatch1TraitDefinition trait = Assert.Single(code.Traits.Value);
        Assert.Equal(1, trait.DisplayType);
        Assert.Equal("ID_ITEMDESCRIPTIONS_USEINDICATORS_USED_LOCKED_GATE", trait.DescriptionKey);
        Assert.Null(trait.DescriptionSource);
        Assert.Equal(0.0, trait.ModifierValue);

        ItemsSalvageBatch1MetaDataDefinition lamp = ItemsSalvageBatchOneCatalog.UiArchiveDeskLamp;
        Assert.Equal("ID_OUTPOST_FURNITURE_CA_LAMPDESK_01_A", lamp.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_SELLINGLOW", lamp.DescriptionKey);
        Assert.Equal(4, lamp.QualityLevel);
        Assert.Null(lamp.Traits);
    }
}
