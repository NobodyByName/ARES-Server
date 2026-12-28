using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="CharactersHeadsBatchOneCatalog"/>.
/// </summary>
public sealed class CharactersHeadsBatchOneCatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveFaceStylesWithExplicitNullUnresolvedRefs()
    {
        ImmutableArray<CharacterFaceStyleBatchOneDefinition> all = CharactersHeadsBatchOneCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(f => f.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(f => f.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, f => Assert.Equal("shader_head_shader", f.FilterOnMaterialSlotName));
        Assert.All(all, f => Assert.Null(f.MaterialTemplate));
        Assert.All(all, f => Assert.Null(f.FilterOnParentMaterial));
    }

    [Fact]
    public void RepresentativeFaceStyles_PreserveVerbatimAssetNames()
    {
        Assert.Contains(CharactersHeadsBatchOneCatalog.All, f => f.AssetName == "DA_VP_FaceStyle_AcneScar01");
        Assert.Contains(CharactersHeadsBatchOneCatalog.All, f => f.AssetName == "DA_VP_FaceStyle_MilitaryPaint_White");
        Assert.Contains(CharactersHeadsBatchOneCatalog.All, f => f.AssetName == "DA_VP_FaceStyle_NeutralMakeup");
    }
}
