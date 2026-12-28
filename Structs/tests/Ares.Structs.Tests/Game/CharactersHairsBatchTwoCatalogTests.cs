using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersHairsBatchTwoCatalogTests
{
    [Fact]
    public void HairColorsPreserveExactMaterialParameterOverrideSlots()
    {
        Assert.Equal(2, CharactersHairsBatchTwoCatalog.HairColors.Length);
        Assert.All(CharactersHairsBatchTwoCatalog.HairColors, static color =>
        {
            Assert.Equal(
                ["shader_head_shader", "M_Hair", "M_Braids"],
                color.MaterialParameterOverrides.Select(static item => item.FilterOnMaterialSlotName));
            Assert.All(color.MaterialParameterOverrides, static item =>
            {
                Assert.Null(item.MaterialTemplate);
                Assert.Null(item.FilterOnParentMaterial);
            });
        });

        Assert.Equal(
            ["DA_VP_HairColorPink", "DA_VP_HairColorRed"],
            CharactersHairsBatchTwoCatalog.HairColors.Select(static color => color.AssetName));
    }

    [Fact]
    public void VisualPartsPreserveVerbatimTagsOverridesAndModifierExports()
    {
        Assert.Equal(8, CharactersHairsBatchTwoCatalog.VisualParts.Length);
        Assert.All(CharactersHairsBatchTwoCatalog.VisualParts, static part =>
        {
            Assert.Null(part.Mesh);
            Assert.True(part.OverrideAttachment);
            Assert.Equal(["M_Hair"], part.MaterialOverrideSlots);
            Assert.Single(part.TagOverrides);
            Assert.Single(part.MaterialParameterOverrides);
            Assert.Equal("shader_head_shader", part.MaterialParameterOverrides[0].FilterOnMaterialSlotName);
            Assert.Null(part.MaterialParameterOverrides[0].MaterialTemplate);
            Assert.Null(part.MaterialParameterOverrides[0].FilterOnParentMaterial);
        });

        CharacterHairBatchTwoVisualPartDefinition mulletCurly = Assert.Single(
            CharactersHairsBatchTwoCatalog.VisualParts,
            static part => part.AssetName == "DA_VP_MulletCurly");
        Assert.NotNull(mulletCurly.BroadcastTags);
        Assert.Equal(["Character.MorphTarget.default_ears"], mulletCurly.BroadcastTags.Value);

        CharacterHairBatchTwoVisualPartDefinition middleFade = Assert.Single(
            CharactersHairsBatchTwoCatalog.VisualParts,
            static part => part.AssetName == "DA_VP_MiddleFade");
        Assert.Equal(5, middleFade.TagOverrides[0].TagDictionary.Length);
        Assert.Contains("Character.Headgear.Headband", middleFade.TagOverrides[0].TagDictionary);

        CharacterHairBatchTwoVisualPartDefinition shortWavy = Assert.Single(
            CharactersHairsBatchTwoCatalog.VisualParts,
            static part => part.AssetName == "DA_VP_ShortWavy_01");
        Assert.Equal("CustomizationVisualPartSetVisibilityModifier_0", shortWavy.VisibilityModifierExportName);
    }
}
