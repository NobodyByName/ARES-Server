using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch18CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch18Catalog.PackageCount);
        Assert.Equal(36, ItemsSalvageBatch18Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch18Catalog.CompleteExportCount);
        Assert.Equal(11, ItemsSalvageBatch18Catalog.UndecodedExportCount);
        Assert.Equal(11, ItemsSalvageBatch18Catalog.PersistenceEntries.Count);
        Assert.Equal(11, ItemsSalvageBatch18Catalog.UiMetadataEntries.Count);
        Assert.Equal(2, ItemsSalvageBatch18Catalog.EffectEntries.Count);
        Assert.Single(ItemsSalvageBatch18Catalog.AnimationContainerEntries);
        Assert.Equal(11, ItemsSalvageBatch18Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            ItemsSalvageBatch18Catalog.PersistenceEntries.Count,
            ItemsSalvageBatch18Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        ItemsSalvageBatch18PersistenceEntry phone = Assert.Single(
            ItemsSalvageBatch18Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_Salvage_Phone_01");
        Assert.Equal("Online.Item.Salvage.Cellphone", phone.IdentifierTagName);
        Assert.Equal(2043067003, phone.AssetId);

        ItemsSalvageBatch18PersistenceEntry code = Assert.Single(
            ItemsSalvageBatch18Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_Salvage_PilgrimsPeakSecurityCode");
        Assert.Equal("Online.Item.Salvage.PilgrimsPeakSecurityCode", code.IdentifierTagName);
        Assert.Equal(989020743, code.AssetId);
    }

    [Fact]
    public void UiMetadataEntries_PreserveAbsentQualityLevelAndNullUnresolvedFields()
    {
        foreach (ItemsSalvageBatch18UiMetadataEntry entry in ItemsSalvageBatch18Catalog.UiMetadataEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.Equal(entry.IconPath, entry.BigIconPath);
        }

        ItemsSalvageBatch18UiMetadataEntry code = Assert.Single(
            ItemsSalvageBatch18Catalog.UiMetadataEntries,
            e => e.AssetName == "DA_UIMetaData_Salvage_PilgrimsPeakSecurityCode");
        Assert.Null(code.QualityLevel);
        Assert.Single(code.Traits);
        Assert.Equal("ID_ITEMDESCRIPTIONS_USEINDICATORS_USED_LOCKED_GATE", code.Traits[0].DescriptionText?.Key);
    }

    [Fact]
    public void EffectsAndAnimationContainer_PreserveDecodedValuesAndNullImports()
    {
        ItemsSalvageBatch18EffectEntry deployed = Assert.Single(
            ItemsSalvageBatch18Catalog.EffectEntries,
            e => e.AssetName == "DA_Effect_Salvage_PopPart_Deployed");
        Assert.Null(deployed.NiagaraSystemPath);
        Assert.True(deployed.AudioAttachToComponent);
        Assert.Equal(2, deployed.AudioAttachmentRule);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/TimedBomb/TimedBomb_Deploy.TimedBomb_Deploy", deployed.AudioDefaultSoundPath);

        ItemsSalvageBatch18EffectEntry explosion = Assert.Single(
            ItemsSalvageBatch18Catalog.EffectEntries,
            e => e.AssetName == "DA_Effect_Salvage_PopPart_Explosion");
        Assert.Equal("/Game/Pioneer/Effects/Systems/Items/SalvagedPopPart/NS_SalvagePopPart_Explosion.NS_SalvagePopPart_Explosion", explosion.NiagaraSystemPath);
        Assert.Equal(4, explosion.AudioFadeOutTime);
        Assert.Null(explosion.CameraShakeClass);
        Assert.Equal(20000, explosion.CameraShakeOuterRadius);

        ItemsSalvageBatch18AnimationContainerEntry anim = Assert.Single(ItemsSalvageBatch18Catalog.AnimationContainerEntries);
        Assert.Null(anim.BasePose);
        Assert.Null(anim.PrimaryUseAnimations);
        Assert.Null(anim.ArchetypeLocoStateAsset);
        Assert.Equal("Animation.Item.Gadget.TwoHanded.Deployable", anim.AnimationTagName);
        Assert.Equal(4.359998, anim.LeftHandItemSize);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (ItemsSalvageBatch18UndecodedExportEntry entry in ItemsSalvageBatch18Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
