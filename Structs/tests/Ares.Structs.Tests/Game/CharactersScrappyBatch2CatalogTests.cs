using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersScrappyBatch2CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedCharactersScrappyBatch2PackagesAndExports()
    {
        Assert.Equal(32, CharactersScrappyBatch2Catalog.TotalPackageCount);
        Assert.Equal(34, CharactersScrappyBatch2Catalog.TotalExportCount);
        Assert.Equal(CharactersScrappyBatch2Catalog.TotalExportCount, CharactersScrappyBatch2Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveSocketCasingOverrideAttachmentAndSchemaCounts()
    {
        int visualPartCount = 0;
        int boneModifierCount = 0;
        int lowerHeadSocketCount = 0;
        int upperHeadSocketCount = 0;
        int nullSocketMeshCount = 0;

        foreach (CharactersScrappyBatch2Export export in CharactersScrappyBatch2Catalog.Exports)
        {
            Assert.Equal("complete", export.SchemaStatus);
            Assert.False(export.DecodedPropertyNames.IsEmpty);

            if (export.ExportName.StartsWith("DA_VP_", StringComparison.Ordinal))
            {
                visualPartCount++;
                Assert.NotNull(export.MeshKind);
                Assert.Null(export.BoneTransformCount);

                if (string.Equals(export.AttachToSocket, "head", StringComparison.Ordinal))
                {
                    lowerHeadSocketCount++;
                    Assert.Equal("StaticMesh", export.MeshKind);
                    Assert.True(export.OverrideAttachment);
                }
                else if (string.Equals(export.AttachToSocket, "Head", StringComparison.Ordinal))
                {
                    upperHeadSocketCount++;
                    Assert.Equal("StaticMesh", export.MeshKind);
                    Assert.True(export.OverrideAttachment);
                }
                else
                {
                    nullSocketMeshCount++;
                    Assert.Null(export.AttachToSocket);
                    Assert.Equal("Mesh", export.MeshKind);
                }
            }
            else
            {
                boneModifierCount++;
                Assert.Equal("CustomizationVisualPartOffsetBoneModifier_0", export.ExportName);
                Assert.Null(export.MeshKind);
                Assert.Null(export.AttachToSocket);
                Assert.Null(export.OverrideAttachment);
                Assert.NotNull(export.BoneTransformCount);
            }
        }

        Assert.Equal(32, visualPartCount);
        Assert.Equal(2, boneModifierCount);
        Assert.Equal(14, lowerHeadSocketCount);
        Assert.Equal(6, upperHeadSocketCount);
        Assert.Equal(12, nullSocketMeshCount);

        Assert.Contains(
            CharactersScrappyBatch2Catalog.Exports,
            e => e.AssetName == "DA_VP_Scrappy_Rooster_Pilot_Helmet"
                && e.MeshKind == "Mesh"
                && e.AttachToSocket is null
                && e.OverrideAttachment == true);
        Assert.Contains(
            CharactersScrappyBatch2Catalog.Exports,
            e => e.AssetName == "DA_VP_Popstar_Helmet"
                && e.AttachToSocket == "Head"
                && e.BroadcastTags.Contains("Audio.Customization.Scrappy.Helmet"));
    }
}
