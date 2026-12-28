using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersScrappyBatch1CatalogTests
{
    [Fact]
    public void Entries_ContainAllTwentyFiveVisualPartsWithNullUnresolvedRefs()
    {
        IReadOnlyList<ScrappyVisualPartBatch1Entry> entries =
            CharactersScrappyBatch1Catalog.Entries;

        Assert.Equal(25, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);
        int boneModifierCount = 0;

        foreach (ScrappyVisualPartBatch1Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("DA_VP_", entry.PackageName, StringComparison.Ordinal);
            Assert.StartsWith("/Game/Pioneer/Characters/Scrappy/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Null(entry.StaticMeshPath);
            Assert.Null(entry.MeshPath);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));

            if (entry.BoneModifierExportName is not null)
            {
                boneModifierCount++;
                Assert.Equal("CustomizationVisualPartOffsetBoneModifier_0", entry.BoneModifierExportName);
                Assert.NotNull(entry.BoneModifierBones);
                Assert.NotEmpty(entry.BoneModifierBones);
            }
            else
            {
                Assert.Null(entry.BoneModifierBones);
            }
        }

        Assert.Equal(2, boneModifierCount);
    }

    [Fact]
    public void NotableEntries_PreserveVerbatimNamesAndDecodedFields()
    {
        ScrappyVisualPartBatch1Entry horntethead =
            CharactersScrappyBatch1Catalog.VisualPartScrappyHornetHunterHorntethead;
        Assert.Equal("DA_VP_Scrappy_HornetHunter_Horntethead", horntethead.PackageName);
        Assert.True(horntethead.OverrideAttachment);
        Assert.Equal("head", horntethead.AttachToSocket);
        Assert.NotNull(horntethead.BroadcastTags);
        Assert.Contains("Character.Scrappy.MorphTarget.comb_right", horntethead.BroadcastTags);

        ScrappyVisualPartBatch1Entry batter =
            CharactersScrappyBatch1Catalog.VisualPartScrappyRoosterBatterHelmet;
        Assert.Equal("CustomizationVisualPartOffsetBoneModifier_0", batter.BoneModifierExportName);
        Assert.NotNull(batter.BoneModifierBones);
        Assert.Contains("comb", batter.BoneModifierBones);
        Assert.Equal(1, batter.TagOverrideCount);
        Assert.Null(batter.BroadcastTags);

        ScrappyVisualPartBatch1Entry beekeeper =
            CharactersScrappyBatch1Catalog.VisualPartScrappyRoosterBeekeeperBoonieHat;
        Assert.Null(beekeeper.AttachToSocket);
        Assert.Equal("CustomizationVisualPartOffsetBoneModifier_0", beekeeper.BoneModifierExportName);
        Assert.NotNull(beekeeper.BoneModifierBones);
        Assert.Contains("comb", beekeeper.BoneModifierBones);

        ScrappyVisualPartBatch1Entry bucket =
            CharactersScrappyBatch1Catalog.VisualPartScrappyRoosterBucket;
        Assert.Null(bucket.AttachToSocket);
        Assert.False(bucket.HasApplyTransform);
        Assert.NotNull(bucket.BroadcastTags);
    }
}
