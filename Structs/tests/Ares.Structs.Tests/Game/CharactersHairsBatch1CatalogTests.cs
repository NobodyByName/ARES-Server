using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (43 complete exports) from <c>next-batch-characters-hairs-1.json</c> and explicit nulls.</summary>
public sealed class CharactersHairsBatch1CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_two_groups()
    {
        int total =
            CharactersHairsBatch1Catalog.VisualPartEntries.Length +
            CharactersHairsBatch1Catalog.ColorPresetEntries.Length;

        Assert.Equal(25, total);
        Assert.Equal(18, CharactersHairsBatch1Catalog.VisualPartEntries.Length);
        Assert.Equal(7, CharactersHairsBatch1Catalog.ColorPresetEntries.Length);
        Assert.Equal(17, CharactersHairsBatch1Catalog.VisualPartEntries.Count(v => v.SkeletalMeshImport is not null));
        Assert.Equal(1, CharactersHairsBatch1Catalog.VisualPartEntries.Count(v => v.StaticMeshImport is not null));
    }

    [Fact]
    public void Buzzcut_straight_uses_static_mesh_and_preserves_tag_overrides_and_nulls()
    {
        CharactersHairsBatch1VisualPartDefinition buzzcut = CharactersHairsBatch1Catalog.VisualPartEntries
            .Single(v => v.Name == "DA_VP_BuzzcutStraight");

        Assert.Null(buzzcut.SkeletalMeshImport);
        Assert.Null(buzzcut.SkeletalMeshPath);
        Assert.Equal(-13, buzzcut.StaticMeshImport);
        Assert.Null(buzzcut.StaticMeshPath);
        Assert.Null(buzzcut.OverrideAttachment);
        Assert.Null(buzzcut.BroadcastTags);
        Assert.Equal("M_Hair", buzzcut.MaterialOverrideSlot);
        Assert.Equal(-5, buzzcut.MaterialOverrideImport);
        Assert.Null(buzzcut.MaterialOverridePath);
        Assert.Equal(
            ["Character.Headgear.CoversHead", "Character.Headgear.CoversTopOfHead", "Character.Headgear.Helmet", "Character.Headgear.Hood"],
            buzzcut.TagOverrideDictionary);
    }

    [Fact]
    public void Visual_parts_preserve_broadcast_tags_sub_exports_and_tag_override_variants()
    {
        Assert.Equal(4, CharactersHairsBatch1Catalog.VisualPartEntries.Count(v => v.BroadcastTags is not null));
        Assert.All(
            CharactersHairsBatch1Catalog.VisualPartEntries.Where(v => v.BroadcastTags is not null),
            v => Assert.Equal(["Character.MorphTarget.default_ears"], v.BroadcastTags!.Value));

        CharactersHairsBatch1VisualPartDefinition dreadsShort = CharactersHairsBatch1Catalog.VisualPartEntries
            .Single(v => v.Name == "DA_VP_DreadsShort");
        Assert.Equal("CustomizationVisualPartSetVisibilityModifier_0", dreadsShort.SubExportName);
        Assert.Equal(["Character.Headgear.CoversHead"], dreadsShort.TagOverrideDictionary);

        CharactersHairsBatch1VisualPartDefinition dreadsSidecut = CharactersHairsBatch1Catalog.VisualPartEntries
            .Single(v => v.Name == "DA_VP_DreadsSidecut");
        Assert.Equal("CustomizationVisualPartSetVisibilityModifier_0", dreadsSidecut.SubExportName);
        Assert.Equal(
            ["Character.Headgear.CoversHead", "Character.Headgear.Helmet", "Character.Headgear.Hood", "Character.Headgear.Hairband"],
            dreadsSidecut.TagOverrideDictionary);

        Assert.All(CharactersHairsBatch1Catalog.VisualPartEntries, v =>
        {
            Assert.Null(v.SkeletalMeshPath);
            Assert.Null(v.StaticMeshPath);
            Assert.Null(v.MaterialOverridePath);
            Assert.All(v.MaterialParameterOverrides, m =>
            {
                Assert.Null(m.MaterialTemplatePath);
                Assert.Null(m.FilterOnParentMaterialPath);
            });
        });
    }

    [Fact]
    public void Color_presets_preserve_all_three_material_slots_and_explicit_nulls()
    {
        Assert.All(CharactersHairsBatch1Catalog.ColorPresetEntries, c =>
        {
            Assert.Equal(3, c.MaterialParameterOverrides.Length);
            Assert.Equal(
                ["shader_head_shader", "M_Hair", "M_Braids"],
                c.MaterialParameterOverrides.Select(m => m.FilterOnMaterialSlotName));
            Assert.All(c.MaterialParameterOverrides, m =>
            {
                Assert.Null(m.MaterialTemplatePath);
                Assert.Null(m.FilterOnParentMaterialPath);
            });
        });
    }
}
