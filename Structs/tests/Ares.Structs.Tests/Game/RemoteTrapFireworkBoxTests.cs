using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class RemoteTrapFireworkBoxTests
{
    [Fact]
    public void DefaultMatchesExtractedValues()
    {
        RemoteTrapFireworkBoxDefinition def = RemoteTrapFireworkBox.Default;

        Assert.Equal("/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/DA_Item_RemoteTrap_FireworkBox", def.AssetPath);
        Assert.Equal(3, def.MaxStackCount);
        Assert.Equal("ExplosiveDamage", def.DamageAttribute);
        Assert.Equal(50.0, def.ExplosionDamage);
        Assert.Equal(500.0, def.ExplosionRadius);
        Assert.Equal(5.0, def.FireworkDamage);
        Assert.Equal(500.0, def.FireworkRadius);
        Assert.Equal(RemoteTrapFireworkBox.DamageFalloffCurvePath, def.DamageFalloffCurve);
        Assert.Equal(
            "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/DA_Persistence_RemoteTrap_FireworkBox.DA_Persistence_RemoteTrap_FireworkBox",
            def.PersistenceDataAsset);
    }

    [Fact]
    public void UndecodedFieldsRemainNull()
    {
        RemoteTrapFireworkBoxDefinition def = RemoteTrapFireworkBox.Default;

        Assert.Null(def.ItemName);
        Assert.Null(def.QualityLevel);
        Assert.Null(def.SecondaryUseDuration);
        Assert.Null(def.RocketsToFire);
        Assert.Null(def.GroundTraceDistance);
    }
}
