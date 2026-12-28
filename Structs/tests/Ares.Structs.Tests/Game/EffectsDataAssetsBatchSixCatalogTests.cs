using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-6.json</c>.</summary>
public sealed class EffectsDataAssetsBatchSixCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchSixCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchSixCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchSixCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchSixCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.DecalSettings);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(13, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.FolderCategory == "Enemies"));
        Assert.Equal(9, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Capabilities"));
        Assert.Equal(2, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Exhaust"));
        Assert.Equal(1, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Courier"));
        Assert.Equal(21, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(20, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(1, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(0, EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.DecalSettings is not null));
    }

    [Fact]
    public void Tarragon_self_destruct_prepare_preserves_unresolved_camera_shake_ref()
    {
        EffectDataAssetBatchSixDefinition tarragon = Assert.Single(
            EffectsDataAssetsBatchSixCatalog.Effects,
            e => e.ExportName == "DA_Tarragon_SelfDestruct_Prepare");
        Assert.Equal(101, tarragon.SerialSize);
        Assert.Equal("Enemies/Capabilities", tarragon.FolderCategory);
        Assert.NotNull(tarragon.CameraShakeSettings);
        Assert.True(tarragon.CameraShakeSettings.EnableCameraShake);
        Assert.Equal(-2, tarragon.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Null(tarragon.CameraShakeSettings.ResolvedCameraShakeClassPath);
        Assert.Equal(2500, tarragon.CameraShakeSettings.CameraShakeOuterRadius);
    }

    [Fact]
    public void Courier_scanner_and_exhaust_assets_preserve_folder_categories()
    {
        EffectDataAssetBatchSixDefinition scanner = Assert.Single(
            EffectsDataAssetsBatchSixCatalog.Effects,
            e => e.FolderCategory == "Enemies/Courier");
        Assert.Equal("DA_Courier_Scanner", scanner.ExportName);
        Assert.NotNull(scanner.NiagaraSettings);
        Assert.Null(scanner.AudioSettings);

        int exhaustCount = EffectsDataAssetsBatchSixCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Exhaust");
        Assert.Equal(2, exhaustCount);
    }
}
