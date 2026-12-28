using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 17 packages / 20 complete exports from <c>next-batch-characters-backpacks-8.json</c>.</summary>
public sealed class CharactersBackpacksBatchEightCatalogTests
{
    [Fact]
    public void Visual_parts_and_bone_modifiers_match_extracted_counts_and_explicit_nulls()
    {
        Assert.Equal(17, CharactersBackpacksBatchEightCatalog.VisualParts.Length);
        Assert.Equal(3, CharactersBackpacksBatchEightCatalog.BoneModifiers.Length);
        Assert.Equal(17, CharactersBackpacksBatchEightCatalog.VisualParts.Select(v => v.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(17, CharactersBackpacksBatchEightCatalog.VisualParts.Select(v => v.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(CharactersBackpacksBatchEightCatalog.VisualParts, part =>
        {
            Assert.True(part.ReadComplete);
            Assert.Equal("ScriptImport:2640106fd9d5ddad", part.ClassImport);
            Assert.Null(part.ResolvedStaticMeshPath);
            Assert.Null(part.ResolvedMeshPath);
            Assert.All(part.MaterialOverrides, mo => Assert.Null(mo.ResolvedMaterialPath));
        });

        Assert.Equal(12, CharactersBackpacksBatchEightCatalog.VisualParts.Count(v => v.StaticMeshImportIndex is not null));
        Assert.Equal(5, CharactersBackpacksBatchEightCatalog.VisualParts.Count(v => v.MeshImportIndex is not null));
        Assert.Equal(5, CharactersBackpacksBatchEightCatalog.VisualParts.Count(v => v.OverrideAttachment is true));
        Assert.Equal(1, CharactersBackpacksBatchEightCatalog.VisualParts.Count(v => v.AttachToSocket is not null));
        Assert.Equal(1, CharactersBackpacksBatchEightCatalog.VisualParts.Count(v => v.ApplyTransformTranslation is not null));
    }

    [Fact]
    public void Backpack_straps_preserves_sockets_tag_overrides_and_bone_modifiers()
    {
        BackpackVisualPartBatchEightDefinition straps = Assert.Single(
            CharactersBackpacksBatchEightCatalog.VisualParts,
            v => v.ExportName == "DA_VP_BackpackStraps_Strap");
        Assert.Equal(401, straps.SerialSize);
        Assert.Equal(-11, straps.MeshImportIndex);
        Assert.Equal(10, straps.Sockets.Length);
        Assert.Contains("slot_frame", straps.Sockets);
        Assert.Contains("slot_backpackcharm", straps.Sockets);
        Assert.Equal(3, straps.TagOverrides.Length);
        Assert.Equal([2], straps.TagOverrides[0].ModifierExportIndices);
        Assert.Equal([3], straps.TagOverrides[1].ModifierExportIndices);
        Assert.Equal([4], straps.TagOverrides[2].ModifierExportIndices);

        Assert.Equal(17, CharactersBackpacksBatchEightCatalog.BoneModifiers[0].BoneNames.Length);
        Assert.Equal(17, CharactersBackpacksBatchEightCatalog.BoneModifiers[1].BoneNames.Length);
        Assert.Equal(2, CharactersBackpacksBatchEightCatalog.BoneModifiers[2].BoneNames.Length);
        Assert.All(CharactersBackpacksBatchEightCatalog.BoneModifiers, bm => Assert.Equal(1, bm.BonePriority));
    }

    [Fact]
    public void Tactical_bag_frame_and_treasurechest_preserve_verbatim_fields()
    {
        BackpackVisualPartBatchEightDefinition tactical = Assert.Single(
            CharactersBackpacksBatchEightCatalog.VisualParts,
            v => v.ExportName == "DA_VP_TacticalBag_TacticalBag");
        Assert.NotNull(tactical.ApplyTransformTranslation);
        Assert.Equal(1, tactical.ApplyTransformTranslation.X);
        Assert.Equal(0, tactical.ApplyTransformTranslation.Y);
        Assert.Equal(0, tactical.ApplyTransformTranslation.Z);

        BackpackVisualPartBatchEightDefinition frame = Assert.Single(
            CharactersBackpacksBatchEightCatalog.VisualParts,
            v => v.ExportName == "DA_VP_BackpackFrame_Default");
        Assert.Equal("slot_frame", frame.AttachToSocket);
        Assert.True(frame.OverrideAttachment);

        BackpackVisualPartBatchEightDefinition chest = Assert.Single(
            CharactersBackpacksBatchEightCatalog.VisualParts,
            v => v.ExportName == "DA_VP_TreasureChest_Treasurechest");
        Assert.Equal("Treasurechest", chest.MaterialOverrides[0].SlotName);
    }
}
