using System.Collections.Immutable;
using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

public sealed class EffectsSystemsBatchOneCatalogTests
{
    [Fact]
    public void CatalogHasExpectedPackageAndExportCounts()
    {
        ImmutableArray<EffectsSystemsBatchOneExportDefinition> exports = EffectsSystemsBatchOneCatalog.Exports;

        Assert.Equal(15, EffectsSystemsBatchOneCatalog.PackageCount);
        Assert.Equal(20, exports.Length);
        Assert.Equal(15, exports.Select(static e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(14, exports.Count(static e => e.ClassPath == "/Script/Angelscript.EffectDataAsset"));
        Assert.Equal(5, exports.Count(static e => e.ClassPath == "/Script/Angelscript.BT_AlertnessUtility"));
        Assert.Equal(1, exports.Count(static e => e.ClassPath == "/Script/EmbarkAI.BTUtilityCalculationData"));
    }

    [Fact]
    public void DecodedAndUndecodedExportsPreserveNullFidelity()
    {
        ImmutableArray<EffectsSystemsBatchOneExportDefinition> exports = EffectsSystemsBatchOneCatalog.Exports;

        Assert.Equal(19, exports.Count(static e => e.PropertyError is null && e.PropertiesJson is not null));
        Assert.Equal(1, exports.Count(static e => e.PropertyError is not null && e.PropertiesJson is null));

        EffectsSystemsBatchOneExportDefinition snitchUtility = Assert.Single(exports, static e => e.ExportName == "DA_Snitch_Alert_Utility");
        Assert.Equal("No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", snitchUtility.PropertyError);
        Assert.Null(snitchUtility.PropertiesJson);
        Assert.Null(snitchUtility.NiagaraSystem);
        Assert.Null(snitchUtility.DefaultSound);

        EffectsSystemsBatchOneExportDefinition courierShield = Assert.Single(exports, static e => e.ExportName == "DA_Courier_Shield");
        Assert.Equal("/Game/Pioneer/Effects/Systems/Enemies/Courier/NS_Courier_Shield.NS_Courier_Shield", courierShield.NiagaraSystem);
        Assert.Equal("/Game/Pioneer/Audio/Drones/HeavyDrone/HeavyDrone_Laser_DroneShield_Activate.HeavyDrone_Laser_DroneShield_Activate", courierShield.DefaultSound);
        Assert.Equal(2d, courierShield.FadeOutTime);

        EffectsSystemsBatchOneExportDefinition monolithImpact = Assert.Single(exports, static e => e.ExportName == "DA_Monolith_Mine_Impact");
        Assert.Equal("/Game/Pioneer/Items/Salvage/PopPart/CameraShake_PopPart.CameraShake_PopPart_C", monolithImpact.CameraShakeClass);
    }
}
