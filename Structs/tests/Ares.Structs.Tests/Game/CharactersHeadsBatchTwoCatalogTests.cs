using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 23 final complete <c>DA_VP_FaceStyle_*</c> exports from <c>next-batch-characters-heads-2.json</c> and explicit nulls.</summary>
public sealed class CharactersHeadsBatchTwoCatalogTests
{
    [Fact]
    public void Face_styles_contains_twenty_three_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(23, CharactersHeadsBatchTwoCatalog.FaceStyles.Length);
        Assert.Equal(23, CharactersHeadsBatchTwoCatalog.FaceStyles.Select(f => f.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(23, CharactersHeadsBatchTwoCatalog.FaceStyles.Select(f => f.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(CharactersHeadsBatchTwoCatalog.FaceStyles, style =>
        {
            Assert.Equal(25, style.SerialSize);
            Assert.True(style.DataAssetReadComplete);
            Assert.Null(style.TrailingUnverifiedPayload);
            Assert.Single(style.MaterialParameterOverrides);

            CharacterHeadMaterialOverrideRecord mpo = style.MaterialParameterOverrides[0];
            Assert.Equal(-3, mpo.MaterialTemplateImportIndex);
            Assert.Null(mpo.ResolvedMaterialTemplatePath);
            Assert.Equal("shader_head_shader", mpo.FilterOnMaterialSlotName);
            Assert.Null(mpo.FilterOnParentMaterial);
        });
    }

    [Fact]
    public void Face_styles_preserve_exact_alphabetical_boundary_names()
    {
        Assert.Equal("DA_VP_FaceStyle_NoseStripe", CharactersHeadsBatchTwoCatalog.FaceStyles[0].ExportName);
        Assert.Equal("DA_VP_FaceStyle_TribalSheepFace", CharactersHeadsBatchTwoCatalog.FaceStyles[22].ExportName);
    }
}
