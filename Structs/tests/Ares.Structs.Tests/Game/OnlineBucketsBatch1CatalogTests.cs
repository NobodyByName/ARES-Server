using System.Collections.Immutable;
using Ares.Structs.Game.Experience;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> import placeholders in <see cref="OnlineBucketsBatch1Catalog"/>.
/// </summary>
public sealed class OnlineBucketsBatch1CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedSevenPackagesAndZeroRemaining()
    {
        int totalPackages = OnlineBucketsBatch1Catalog.PersistenceBuckets.Length + 1;
        Assert.Equal(OnlineBucketsBatch1Catalog.PackageCount, totalPackages);
        Assert.Equal(7, totalPackages);
        Assert.Equal(7, OnlineBucketsBatch1Catalog.ExportCount);
        Assert.Equal(7, OnlineBucketsBatch1Catalog.CompleteExportCount);
        Assert.Equal(0, OnlineBucketsBatch1Catalog.ErrorExportCount);
        Assert.Equal(0, OnlineBucketsBatch1Catalog.RemainingUnextractedCount);
    }

    [Fact]
    public void BucketRepository_LeavesUnresolvedImportRefsNull()
    {
        OnlineBucketsBatch1RepositoryEntry repo = OnlineBucketsBatch1Catalog.BucketRepository;
        Assert.Equal("DA_BucketRepository", repo.Name);
        Assert.Equal(32, repo.SerialSize);
        Assert.Null(repo.CareerBucketRef);
        Assert.Null(repo.SessionScoreBucketRef);
        Assert.Null(repo.FirearmBucketRef);
        Assert.Null(repo.LauncherBucketRef);
        Assert.Null(repo.ArmorBucketRef);
        Assert.Null(repo.SchematicBucketRef);
    }

    [Fact]
    public void PersistenceBuckets_PreserveUniqueAssetIdsAndOnlineBucketTags()
    {
        ImmutableArray<OnlineBucketsBatch1PersistenceEntry> buckets = OnlineBucketsBatch1Catalog.PersistenceBuckets;
        Assert.Equal(6, buckets.Length);
        Assert.Equal(6, buckets.Select(b => b.AssetId).Distinct().Count());
        Assert.All(buckets, b => Assert.StartsWith("Online.Bucket.", b.IdentifierTagName, StringComparison.Ordinal));
        Assert.Equal(-1083540236, buckets.Single(b => b.Name == "DA_Persistence_ArmorXP").AssetId);
        Assert.Equal(732183126, buckets.Single(b => b.Name == "DA_Persistence_SessionScore").AssetId);
    }
}
