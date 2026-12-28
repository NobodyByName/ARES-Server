using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked extraction point values in <see cref="CoreGameplayBatch2Catalog"/>.
/// </summary>
public sealed class CoreGameplayBatch2CatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveUniqueExtractionPointsWithValidLocalizationAndDialogueTags()
    {
        ImmutableArray<ExtractionPointBatch2Definition> all = CoreGameplayBatch2Catalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(e => e.DialogueTag).Distinct(StringComparer.Ordinal).Count());

        foreach (ExtractionPointBatch2Definition entry in all)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.TitleKey));
            Assert.False(string.IsNullOrWhiteSpace(entry.DescriptionKey));
            Assert.StartsWith("DialogueBucketParameter.POI.Extraction.", entry.DialogueTag, StringComparison.Ordinal);
        }

        Assert.Equal("DialogueBucketParameter.POI.Extraction.Elevator.NorthComplex", CoreGameplayBatch2Catalog.NorthComplex.DialogueTag);
        Assert.Equal("DialogueBucketParameter.POI.Extraction.Elevator.Customs", CoreGameplayBatch2Catalog.RivenTidesCustomsElevator.DialogueTag);
        Assert.Equal("DialogueBucketParameter.POI.Extraction.Elevator.Central", CoreGameplayBatch2Catalog.SpaceportElevatorCentral.DialogueTag);
        Assert.Equal("DialogueBucketParameter.POI.Extraction.Fan.Cliffside", CoreGameplayBatch2Catalog.TbgAirshaftCentral.DialogueTag);
        Assert.Equal("DialogueBucketParameter.POI.Extraction.Hatch.Fragrant", CoreGameplayBatch2Catalog.TbgHatchSouth.DialogueTag);
    }
}
