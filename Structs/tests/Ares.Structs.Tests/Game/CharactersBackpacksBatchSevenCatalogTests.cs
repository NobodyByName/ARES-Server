using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack charm and container definitions in batch 7.</summary>
public sealed class CharactersBackpacksBatchSevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchSevenCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchSevenCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchSevenCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        Assert.Equal(2, CharactersBackpacksBatchSevenCatalog.All.Count(static x => !x.MaterialOverrides.HasValue));
        Assert.Equal(23, CharactersBackpacksBatchSevenCatalog.All.Count(static x => x.MaterialOverrides.HasValue));
        Assert.Equal(9, CharactersBackpacksBatchSevenCatalog.All.Count(static x => x.OverrideAttachment == true));
        Assert.Equal(16, CharactersBackpacksBatchSevenCatalog.All.Count(static x => !x.OverrideAttachment.HasValue));

        Assert.All(
            CharactersBackpacksBatchSevenCatalog.All,
            static item =>
            {
                Assert.Null(item.StaticMeshRef);
                Assert.Null(item.StaticMeshPath);
                Assert.Null(item.MeshRef);
                Assert.Null(item.MeshPath);
                if (item.MaterialOverrides.HasValue)
                {
                    Assert.All(
                        item.MaterialOverrides.Value,
                        static ovr =>
                        {
                            Assert.Null(ovr.MaterialRef);
                            Assert.Null(ovr.ResolvedPath);
                        });
                }
            });
    }

    [Fact]
    public void ApocalypseBagPreservesExactApplyTransformAndSlotName()
    {
        CharactersBackpacksBatch7Definition apocalypseBag = CharactersBackpacksBatchSevenCatalog.All
            .Single(static x => x.Name == "DA_VP_ApocalypseBag_ApocalypseBag");

        Assert.Null(apocalypseBag.OverrideAttachment);
        Assert.NotNull(apocalypseBag.ApplyTransform);
        Assert.Equal(-1.0, apocalypseBag.ApplyTransform.Translation.X);
        Assert.Equal(0.0, apocalypseBag.ApplyTransform.Translation.Y);
        Assert.Equal(0.0, apocalypseBag.ApplyTransform.Translation.Z);
        Assert.Equal(0.9, apocalypseBag.ApplyTransform.Scale3D.X);
        Assert.Equal(0.9, apocalypseBag.ApplyTransform.Scale3D.Y);
        Assert.Equal(0.9, apocalypseBag.ApplyTransform.Scale3D.Z);

        Assert.True(apocalypseBag.MaterialOverrides.HasValue);
        CharactersBackpacksBatch7MaterialOverrideDefinition ovr = Assert.Single(apocalypseBag.MaterialOverrides.Value);
        Assert.Equal("ApocalypseBag", ovr.SlotName);
        Assert.Null(ovr.MaterialRef);
        Assert.Null(ovr.ResolvedPath);

        Assert.Equal(24, CharactersBackpacksBatchSevenCatalog.All.Count(static x => x.ApplyTransform is null));
    }

    [Fact]
    public void PoetmanteauPreservesVerbatimSpellingAndSlotName()
    {
        CharactersBackpacksBatch7Definition poetmanteau = CharactersBackpacksBatchSevenCatalog.All
            .Single(static x => x.Name == "DA_VP_Poetmanteau");

        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Containers/Portmanteau/Bag/DA_VP_Poetmanteau", poetmanteau.DataAssetPackage);
        Assert.Null(poetmanteau.OverrideAttachment);
        Assert.Null(poetmanteau.ApplyTransform);
        Assert.True(poetmanteau.MaterialOverrides.HasValue);

        CharactersBackpacksBatch7MaterialOverrideDefinition ovr = Assert.Single(poetmanteau.MaterialOverrides.Value);
        Assert.Equal("Bag", ovr.SlotName);
        Assert.Null(ovr.MaterialRef);
        Assert.Null(ovr.ResolvedPath);
    }

    [Fact]
    public void OverrideAttachmentContainersMatchExtractedNineEntries()
    {
        string[] expectedNames =
        [
            "DA_VP_BasketBackpack_Container",
            "DA_VP_Cartographer_Backpack",
            "DA_VP_Duffelbag_Duffelbag",
            "DA_VP_FringeBag_FringeBag",
            "DA_VP_HikingBag_Backpack",
            "DA_VP_RollupBackpack_Backpack",
            "DA_VP_RollupBackpack_Radiobox",
            "DA_VP_Scout_ScoutContainer",
            "DA_VP_Seasack",
        ];

        string[] actualNames = CharactersBackpacksBatchSevenCatalog.All
            .Where(static x => x.OverrideAttachment == true)
            .Select(static x => x.Name)
            .ToArray();

        Assert.Equal(expectedNames, actualNames);
    }
}
