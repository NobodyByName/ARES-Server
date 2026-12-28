using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-2.json</c> (22 effects, 3 downwash data).</summary>
public sealed class EffectsDataAssetsBatchTwoCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_two_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(22, EffectsDataAssetsBatchTwoCatalog.Effects.Length);
        Assert.Equal(22, EffectsDataAssetsBatchTwoCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(22, EffectsDataAssetsBatchTwoCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchTwoCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(2, EffectsDataAssetsBatchTwoCatalog.Effects.Count(e => e.FolderCategory == "Collision"));
        Assert.Equal(19, EffectsDataAssetsBatchTwoCatalog.Effects.Count(e => e.FolderCategory == "Damage"));
        Assert.Equal(1, EffectsDataAssetsBatchTwoCatalog.Effects.Count(e => e.FolderCategory == "Downwash"));
        Assert.Equal(20, EffectsDataAssetsBatchTwoCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(22, EffectsDataAssetsBatchTwoCatalog.Effects.Count(e => e.AudioSettings is not null));
    }

    [Fact]
    public void Downwash_data_contains_three_complete_exports_with_exact_heights_and_null_refs()
    {
        Assert.Equal(3, EffectsDataAssetsBatchTwoCatalog.DownwashData.Length);
        Assert.Equal(3, EffectsDataAssetsBatchTwoCatalog.DownwashData.Select(d => d.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(3, EffectsDataAssetsBatchTwoCatalog.DownwashData.Select(d => d.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchTwoCatalog.DownwashData, dw =>
        {
            Assert.True(dw.DataAssetReadComplete);
            Assert.Equal("Downwash", dw.FolderCategory);
            Assert.Equal("ScriptImport:1d385cea4c57da8", dw.ClassImport);
            Assert.Equal(22, dw.SerialSize);
            Assert.Equal(-7, dw.DownwashEffectImportIndex);
            Assert.Null(dw.ResolvedDownwashEffectPath);
            Assert.Equal(-5, dw.SurfaceTypesImportIndex);
            Assert.Null(dw.ResolvedSurfaceTypesPath);
            Assert.Null(dw.TrailingUnverifiedPayload);
        });

        Assert.Equal(1500.0d, EffectsDataAssetsBatchTwoCatalog.DownwashData.Single(d => d.ExportName == "DA_DownwashData_Large").DownwashHeight);
        Assert.Equal(4000.0d, EffectsDataAssetsBatchTwoCatalog.DownwashData.Single(d => d.ExportName == "DA_DownwashData_Rocket").DownwashHeight);
        Assert.Equal(500.0d, EffectsDataAssetsBatchTwoCatalog.DownwashData.Single(d => d.ExportName == "DA_DownwashData_Smaller").DownwashHeight);
    }
}
