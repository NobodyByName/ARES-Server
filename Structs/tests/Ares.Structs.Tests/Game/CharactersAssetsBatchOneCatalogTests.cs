using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchOneCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        IReadOnlyList<CharactersAssetsBatchOneVisualPartEntry> entries = CharactersAssetsBatchOneCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(10, entries.Count(e => e.OutfitFolder == "Abyss"));
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "AgileAstronaut"));
        Assert.Equal(7, entries.Count(e => e.OutfitFolder == "Angler"));
        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });

        CharactersAssetsBatchOneVisualPartEntry upperbody = Assert.Single(entries, e => e.AssetName == "DA_VP_Abyss_Upperbody");
        Assert.NotNull(upperbody.MaterialParameterOverrides);
        CharactersAssetsBatchOneMaterialParameterOverride mpo = Assert.Single(upperbody.MaterialParameterOverrides);
        Assert.Equal(-5, mpo.MaterialTemplateImportIndex);
        Assert.Null(mpo.MaterialTemplateTargetPath);
        Assert.Equal("Body", mpo.FilterOnMaterialSlotName);
        Assert.Null(mpo.FilterOnParentMaterialImportIndex);

        CharactersAssetsBatchOneVisualPartEntry helmet = Assert.Single(entries, e => e.AssetName == "DA_VP_AgileAstronaut_Helmet");
        Assert.NotNull(helmet.BroadcastTags);
        Assert.Contains("Character.Headgear.CoversHead", helmet.BroadcastTags);
        Assert.NotNull(helmet.TagOverrides);
        CharactersAssetsBatchOneTagOverride to = Assert.Single(helmet.TagOverrides);
        Assert.Empty(to.TagDictionary);
        Assert.Equal(" ALL( )", to.AutoDescription);
    }

    [Fact]
    public void OffsetBoneModifiers_PreserveOptionalBonePriorityAndTransforms()
    {
        IReadOnlyList<CharactersAssetsBatchOneOffsetBoneModifierEntry> entries = CharactersAssetsBatchOneCatalog.OffsetBoneModifierEntries;
        Assert.Equal(8, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });

        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Abyss_Airbag" && e.BonePriority == 20));
        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Abyss_Upperbody" && e.BonePriority is null));
        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_AgileAstronaut_Jacket" && e.BonePriority is null));
        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Angler_Coat" && e.BonePriority.HasValue));
    }

    [Fact]
    public void MaterialAndVisibilityModifiers_MatchExtractedValues()
    {
        IReadOnlyList<CharactersAssetsBatchOneSetMaterialModifierEntry> matEntries = CharactersAssetsBatchOneCatalog.SetMaterialModifierEntries;
        Assert.Equal(2, matEntries.Count);
        Assert.All(matEntries, m =>
        {
            Assert.Equal("ScriptImport:3133562cf09a8e65", m.ExportClass);
            Assert.False(m.SetInGameMaterial);
            Assert.True(m.SetFrontEndMaterial);
            Assert.Equal(1, m.MaterialSlot);
            Assert.Equal("/Game/Pioneer/Characters/Assets/AgileAstronaut/Helmet/MI_Helmet_Helmet_Glass_FrontEnd.MI_Helmet_Helmet_Glass_FrontEnd", m.MaterialPath);
            Assert.Equal(m.MaterialPath, m.FrontEndMaterialPath);
        });

        IReadOnlyList<CharactersAssetsBatchOneSetVisibilityModifierEntry> visEntries = CharactersAssetsBatchOneCatalog.SetVisibilityModifierEntries;
        CharactersAssetsBatchOneSetVisibilityModifierEntry vis = Assert.Single(visEntries);
        Assert.Equal("DA_VP_Abyss_Airtube", vis.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetVisibilityModifier_0", vis.ExportName);
        Assert.Equal("ScriptImport:1ab80e36abe76901", vis.ExportClass);
        Assert.Equal("/Game/Pioneer/Characters/Assets/Abyss/Airtube/DA_VP_Abyss_Airtube.DA_VP_Abyss_Airtube", vis.PartPath);
    }
}
