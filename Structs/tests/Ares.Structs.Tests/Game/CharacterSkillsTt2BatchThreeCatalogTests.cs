using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

public sealed class CharacterSkillsTt2BatchThreeCatalogTests
{
    [Fact]
    public void Persistence_assets_match_all_fourteen_extracted_packages()
    {
        Assert.Equal(14, CharacterSkillsTt2BatchThreeCatalog.PersistenceAssets.Length);
        foreach (CharacterSkillTt2BatchThreePersistenceDefinition asset in CharacterSkillsTt2BatchThreeCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/TT2/DA_Persistence_", asset.PackagePath);
            Assert.StartsWith("Online.Skills.", asset.IdentifierTag);
            Assert.NotEqual(0, asset.AssetId);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", asset.ClassImport);
            Assert.Equal(24, asset.SerialSize);
        }
    }

    [Fact]
    public void Ui_metadata_assets_match_all_eleven_extracted_packages_and_keep_outer_export_null()
    {
        Assert.Equal(11, CharacterSkillsTt2BatchThreeCatalog.UiMetaDataAssets.Length);
        foreach (CharacterSkillTt2BatchThreeUiMetaDataDefinition asset in CharacterSkillsTt2BatchThreeCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/TT2/DA_UIMetaData_", asset.PackagePath);
            Assert.Equal("ScriptImport:27c487ad516064d", asset.ClassImport);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterExportClassImport);
            Assert.Null(asset.OuterExportProperties);
            Assert.NotEmpty(asset.DisplayNameKey);
            Assert.NotEmpty(asset.DescriptionKey);
            Assert.NotEmpty(asset.IconPath);
        }
    }

    [Fact]
    public void Modifier_icon_presence_matches_extraction()
    {
        int withModifier = 0;
        int withoutModifier = 0;
        foreach (CharacterSkillTt2BatchThreeUiMetaDataDefinition asset in CharacterSkillsTt2BatchThreeCatalog.UiMetaDataAssets)
        {
            if (asset.ModifierIconPath is not null)
            {
                withModifier++;
                Assert.NotNull(asset.ModifierIconPackageName);
                Assert.NotNull(asset.ModifierIconAssetName);
            }
            else
            {
                withoutModifier++;
                Assert.Null(asset.ModifierIconPackageName);
                Assert.Null(asset.ModifierIconAssetName);
            }
        }

        Assert.Equal(7, withModifier);
        Assert.Equal(4, withoutModifier);
    }
}
