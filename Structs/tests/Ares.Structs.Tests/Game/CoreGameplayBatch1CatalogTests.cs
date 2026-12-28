using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="CoreGameplayBatch1Catalog"/>.
/// </summary>
public sealed class CoreGameplayBatch1CatalogTests
{
    [Fact]
    public void ArcProbeDrops_MatchExtractedTimingsAndNullUnresolvedClasses()
    {
        ImmutableArray<ArcProbeDropBatch1Definition> drops = CoreGameplayBatch1Catalog.ArcProbeDrops;

        Assert.Equal(3, drops.Length);
        foreach (ArcProbeDropBatch1Definition drop in drops)
        {
            Assert.Equal(9999999.0, drop.TimeBeforeSelfDestructWithoutInteraction);
            Assert.Equal(9999999.0, drop.TimeBeforeSelfDestructAfterInteraction);
            Assert.Equal(10.0, drop.SpawnEffectDuration);
            Assert.Equal(5.0, drop.AnnouncementDisplayTime);
            Assert.Equal("ARC Cargo Drop", drop.AnnouncementTitleSource);
            Assert.Null(drop.CargoDropActorClassPath);
            Assert.Null(drop.SpawnOrchestratorClassPath);
            Assert.Null(drop.SpawnEffectClassPath);
        }

        Assert.Equal(90.0, CoreGameplayBatch1Catalog.ArcProbeDropHighTier.MinTimeBetweenDrops);
        Assert.Equal(120.0, CoreGameplayBatch1Catalog.ArcProbeDropHighTier.MaxTimeBetweenDrops);
        Assert.Equal(0.1, CoreGameplayBatch1Catalog.ArcProbeDropHighTier.TimeToDrop);

        Assert.Equal(190.0, CoreGameplayBatch1Catalog.ArcProbeDropNormal.MinTimeBetweenDrops);
        Assert.Equal(240.0, CoreGameplayBatch1Catalog.ArcProbeDropNormal.MaxTimeBetweenDrops);
        Assert.Null(CoreGameplayBatch1Catalog.ArcProbeDropNormal.TimeToDrop);

        Assert.Equal(30.0, CoreGameplayBatch1Catalog.ArcProbeDropProbeHeist.MinTimeBetweenDrops);
        Assert.Equal(60.0, CoreGameplayBatch1Catalog.ArcProbeDropProbeHeist.MaxTimeBetweenDrops);
        Assert.Equal(0.1, CoreGameplayBatch1Catalog.ArcProbeDropProbeHeist.TimeToDrop);
    }

    [Fact]
    public void Attachments_ContainLadderAndZiplineWithNullBaseAnimationPath()
    {
        ImmutableArray<AttachmentInfoBatch1Definition> attachments = CoreGameplayBatch1Catalog.Attachments;

        Assert.Equal(2, attachments.Length);
        foreach (AttachmentInfoBatch1Definition attachment in attachments)
        {
            Assert.Null(attachment.BaseAnimationPath);
        }

        Assert.Equal(4, CoreGameplayBatch1Catalog.AttachmentLadder.AttachmentAnimation);
    }

    [Fact]
    public void ExtractionPoints_ContainEighteenUniqueEntriesWithDialogueTags()
    {
        ImmutableArray<ExtractionPointBatch1Definition> points = CoreGameplayBatch1Catalog.ExtractionPoints;

        Assert.Equal(18, points.Length);
        Assert.Equal(18, points.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, points.Select(p => p.DialogueTag).Distinct(StringComparer.Ordinal).Count());

        Assert.Equal(
            "DialogueBucketParameter.POI.Extraction.Metro.East",
            CoreGameplayBatch1Catalog.ExtractionPointBuriedCityEast.DialogueTag);
        Assert.Equal(
            "DialogueBucketParameter.POI.Extraction.Fan.SeedVault",
            CoreGameplayBatch1Catalog.ExtractionPointMountainCompoundSeedVaultAirshaft.DialogueTag);
        Assert.Equal(
            "DialogueBucketParameter.POI.Extraction.MultiProbe.Glacial",
            CoreGameplayBatch1Catalog.ExtractionPointFZTRiver.DialogueTag);
    }
}
