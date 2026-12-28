using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class CoreGameplayBatch7FinalCatalogTests
{
    [Fact]
    public void Catalog_ContainsAllRemainingCoreGameplayBatch7Packages()
    {
        Assert.Equal(21, CoreGameplayBatch7FinalCatalog.TotalPackageCount);
        Assert.Equal(CoreGameplayBatch7FinalCatalog.TotalPackageCount, CoreGameplayBatch7FinalCatalog.PingInfos.Length);
    }

    [Fact]
    public void PingInfos_PreserveObjectTagAndDialogueTagExplicitNulls()
    {
        int withObjectTag = 0;
        int withoutObjectTag = 0;
        int withoutDialogueTag = 0;

        foreach (CoreGameplayBatch7PingInfoEntry entry in CoreGameplayBatch7FinalCatalog.PingInfos)
        {
            Assert.Equal("complete", entry.SchemaStatus);
            Assert.False(string.IsNullOrWhiteSpace(entry.Title.Namespace));
            Assert.False(string.IsNullOrWhiteSpace(entry.Title.Key));
            Assert.False(string.IsNullOrWhiteSpace(entry.IconPath));

            if (entry.ObjectTag is null)
            {
                withoutObjectTag++;
            }
            else
            {
                withObjectTag++;
            }

            if (entry.DialogueTag is null)
            {
                withoutDialogueTag++;
                Assert.Equal("DA_PingInfo_MastLift", entry.AssetName);
            }
        }

        Assert.Equal(6, withObjectTag);
        Assert.Equal(15, withoutObjectTag);
        Assert.Equal(1, withoutDialogueTag);
    }
}
