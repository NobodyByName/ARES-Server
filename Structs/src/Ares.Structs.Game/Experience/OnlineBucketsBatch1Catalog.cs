using System.Collections.Immutable;

namespace Ares.Structs.Game.Experience;

/// <summary>
/// Decoded persistence bucket entry (<c>DA_Persistence_*</c>) extracted from <c>/Game/Pioneer/Online/Buckets/</c>.
/// </summary>
public sealed record OnlineBucketsBatch1PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Decoded <c>DA_BucketRepository</c> package extracted from <c>/Game/Pioneer/Online/Buckets/</c>.
/// Unresolved import index references remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineBucketsBatch1RepositoryEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string? CareerBucketRef,
    string? SessionScoreBucketRef,
    string? FirearmBucketRef,
    string? LauncherBucketRef,
    string? ArmorBucketRef,
    string? SchematicBucketRef);

/// <summary>
/// Verified catalog of all 7 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/Online/Buckets/</c> (batch 1).
/// Covers all 7 exports (7 <c>complete</c>, 0 errors). Unresolved import references in <c>DA_BucketRepository</c>
/// remain explicitly <c>null</c>. Zero guessed constants. Remaining unextracted count in
/// <c>/Game/Pioneer/Online/Buckets/</c>: <c>0</c>.
/// </summary>
public static class OnlineBucketsBatch1Catalog
{
    public const int PackageCount = 7;
    public const int ExportCount = 7;
    public const int CompleteExportCount = 7;
    public const int ErrorExportCount = 0;
    public const int RemainingUnextractedCount = 0;

    public static OnlineBucketsBatch1RepositoryEntry BucketRepository { get; } =
        new(
            "DA_BucketRepository",
            "/Game/Pioneer/Online/Buckets/DA_BucketRepository",
            32,
            null,
            null,
            null,
            null,
            null,
            null);

    public static ImmutableArray<OnlineBucketsBatch1PersistenceEntry> PersistenceBuckets { get; } =
        ImmutableArray.Create<OnlineBucketsBatch1PersistenceEntry>(
            new("DA_Persistence_ArmorXP", "/Game/Pioneer/Online/Buckets/DA_Persistence_ArmorXP", 40, "Online.Bucket.XP.Armor", -1083540236),
            new("DA_Persistence_CareerXP", "/Game/Pioneer/Online/Buckets/DA_Persistence_CareerXP", 40, "Online.Bucket.XP.Career", -431251557),
            new("DA_Persistence_FirearmXP", "/Game/Pioneer/Online/Buckets/DA_Persistence_FirearmXP", 24, "Online.Bucket.XP.Firearm", 1956168178),
            new("DA_Persistence_LauncherXP", "/Game/Pioneer/Online/Buckets/DA_Persistence_LauncherXP", 24, "Online.Bucket.XP.Launcher", 240513302),
            new("DA_Persistence_SchematicXP", "/Game/Pioneer/Online/Buckets/DA_Persistence_SchematicXP", 24, "Online.Bucket.XP.Schematic", 1585430599),
            new("DA_Persistence_SessionScore", "/Game/Pioneer/Online/Buckets/DA_Persistence_SessionScore", 40, "Online.Bucket.SessionScore", 732183126));
}
