using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-3.json</c>.</summary>
public sealed class EffectsDataAssetsBatchThreeCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_three_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(23, EffectsDataAssetsBatchThreeCatalog.Effects.Length);
        Assert.Equal(23, EffectsDataAssetsBatchThreeCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(23, EffectsDataAssetsBatchThreeCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchThreeCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(7, EffectsDataAssetsBatchThreeCatalog.Effects.Count(e => e.FolderCategory == "Downwash"));
        Assert.Equal(16, EffectsDataAssetsBatchThreeCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Capabilities"));
        Assert.Equal(22, EffectsDataAssetsBatchThreeCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(22, EffectsDataAssetsBatchThreeCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(1, EffectsDataAssetsBatchThreeCatalog.Effects.Count(e => e.DecalSettings is not null));
        Assert.Equal(11, EffectsDataAssetsBatchThreeCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
    }

    [Fact]
    public void Downwash_data_standard_preserves_null_height_and_unresolved_refs()
    {
        DownwashDataBatchThreeDefinition standard = Assert.Single(EffectsDataAssetsBatchThreeCatalog.DownwashData);
        Assert.Equal("DA_DownwashData_Standard", standard.ExportName);
        Assert.Equal("Downwash", standard.FolderCategory);
        Assert.Equal("ScriptImport:1d385cea4c57da8", standard.ClassImport);
        Assert.Equal(14, standard.SerialSize);
        Assert.True(standard.DataAssetReadComplete);
        Assert.Equal(-7, standard.DownwashEffectImportIndex);
        Assert.Null(standard.ResolvedDownwashEffectPath);
        Assert.Equal(-5, standard.SurfaceTypesImportIndex);
        Assert.Null(standard.ResolvedSurfaceTypesPath);
        Assert.Null(standard.DownwashHeight);
        Assert.Null(standard.TrailingUnverifiedPayload);
    }

    [Fact]
    public void Downwash_property_map_preserves_all_ten_surface_type_entries()
    {
        DownwashPropertyMapBatchThreeDefinition map = Assert.Single(EffectsDataAssetsBatchThreeCatalog.DownwashPropertyMaps);
        Assert.Equal("DA_DownwashPropertyMap_Default", map.ExportName);
        Assert.Equal("Downwash", map.FolderCategory);
        Assert.Equal("ScriptImport:326ba32c01dbec00", map.ClassImport);
        Assert.Equal(174, map.SerialSize);
        Assert.True(map.DataAssetReadComplete);
        Assert.Equal(10, map.SurfaceTypeBoolPropertyMap.Length);
        Assert.Equal(new DownwashSurfaceTypePropertyEntry("SurfaceType2", "Sand"), map.SurfaceTypeBoolPropertyMap[0]);
        Assert.Equal(new DownwashSurfaceTypePropertyEntry("SurfaceType10", "Snow"), map.SurfaceTypeBoolPropertyMap[9]);
        Assert.Null(map.TrailingUnverifiedPayload);
    }
}
