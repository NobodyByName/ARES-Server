using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="CoreAiBatch1Catalog"/>.
/// </summary>
public sealed class CoreAiBatch1CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedNinePackagesAndFortyEightExports()
    {
        int totalPackages = CoreAiBatch1Catalog.UtilityAssets.Length + 3;
        int totalExports =
            CoreAiBatch1Catalog.UtilityAssets.Sum(u => u.Exports.Length + 1) +
            3 + // DA_Common_Disabled_MonitoringRules (3 complete)
            1 + // DA_Extractor_SpawnableOrchestrator (1 complete)
            1;  // DA_AutobotTemplate (1 undecoded error)

        Assert.Equal(CoreAiBatch1Catalog.PackageCount, totalPackages);
        Assert.Equal(9, totalPackages);
        Assert.Equal(CoreAiBatch1Catalog.ExportCount, totalExports);
        Assert.Equal(48, totalExports);
        Assert.Equal(41, CoreAiBatch1Catalog.CompleteExportCount);
        Assert.Equal(7, CoreAiBatch1Catalog.ErrorExportCount);
        Assert.Equal(0, CoreAiBatch1Catalog.RemainingUnextractedCount);
    }

    [Fact]
    public void UtilityAssets_KeepUndecodedOutersAndExternalRefsNull()
    {
        ImmutableArray<CoreAiBatch1UtilityAsset> utilities = CoreAiBatch1Catalog.UtilityAssets;
        Assert.Equal(6, utilities.Length);
        Assert.All(utilities, u => Assert.Null(u.OuterProperties));

        IEnumerable<CoreAiBatch1Curve> allCurves = utilities.SelectMany(u => u.Exports).SelectMany(e => e.Curves);
        Assert.All(allCurves, c => Assert.Null(c.ExternalCurveRef));

        CoreAiBatch1UtilityExport constant = utilities
            .Single(u => u.Name == "DA_Hunt_Alert_Utility")
            .Exports.Single(e => e.ExportName == "BT_ConstantUtility_0");
        Assert.Equal(0.01f, constant.ConstantValue);

        CoreAiBatch1UtilityExport capability = utilities
            .Single(u => u.Name == "DA_Hunt_Combat_Utility")
            .Exports.Single(e => e.ExportName == "BT_CapabilityUtility_0");
        Assert.Equal("Part.Capability.Weapon.Primary", capability.CapabilityGroupTag);
    }

    [Fact]
    public void NonUtilityAssets_PreserveCookedValuesAndNullStubs()
    {
        CoreAiBatch1MonitoringRulesAsset rules = CoreAiBatch1Catalog.DisabledMonitoringRules;
        Assert.Equal(1, rules.Operator);
        Assert.Equal(60f, rules.GroundDetectionMinimumDuration);
        Assert.Equal(5f, rules.UpsideDownDuration);
        Assert.Null(rules.RulesRefs);

        CoreAiBatch1SpawnableOrchestratorAsset extractor = CoreAiBatch1Catalog.ExtractorSpawnableOrchestrator;
        Assert.EndsWith("BP_Extractor.BP_Extractor_C", extractor.ActorClassPath, StringComparison.Ordinal);
        Assert.EndsWith("BP_Probe_02_A_SpawnOrchestrator.BP_Probe_02_A_SpawnOrchestrator_C", extractor.OrchestratorPath, StringComparison.Ordinal);

        Assert.Null(CoreAiBatch1Catalog.AutobotTemplate.Properties);
        Assert.Equal(16, CoreAiBatch1Catalog.AutobotTemplate.SerialSize);
    }
}
