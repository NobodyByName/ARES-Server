using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class MapConditionsCatalogTests
{
    [Fact]
    public void AllMetaDataContainsAllTwentyOneEntriesWithNullUndecodedWrappers()
    {
        ImmutableArray<MapConditionMetaDataEntry> all = MapConditionsCatalog.AllMetaData;

        Assert.Equal(21, all.Length);
        Assert.Equal(21, all.Select(entry => entry.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, entry =>
        {
            Assert.Equal(14, entry.WrapperSerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.WrapperSchemaStatus);
            Assert.Null(entry.WrapperProperties);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.InRange(entry.Difficulty, 1, 5);
            Assert.False(string.IsNullOrEmpty(entry.Title.Key));
            Assert.False(string.IsNullOrEmpty(entry.Description.Key));
            Assert.False(string.IsNullOrEmpty(entry.IconPath));
        });

        Assert.Equal(5, all.Count(entry => entry.RaiderHatchesBlocked == true));
        Assert.Equal(4, all.Count(entry => entry.LoadoutRequirement == 1));
        Assert.Equal(2, all.Count(entry => entry.IconMaterialPath is not null));
        Assert.Equal(3, all.Count(entry => entry.StyleTag is not null));
        Assert.Null(MapConditionsCatalog.FtueMetaData.PreviewImagePath);
        Assert.Null(MapConditionsCatalog.PeppermintMetaData.BulletPoints);
        Assert.Null(MapConditionsCatalog.SpearmintMetaData.BulletPoints);
        Assert.Null(MapConditionsCatalog.TowerDefenceMetaData.BulletPoints);
        Assert.NotNull(MapConditionsCatalog.BlizzardMetaData.MapMarkerFilter);
        Assert.Equal(2, MapConditionsCatalog.BlizzardMetaData.MapMarkerFilter.AllowedMapMarkers.Length);
        Assert.Equal(["FE.Ambience.Turbulence"], MapConditionsCatalog.TurbulenceMetaData.MatchmakingFrontendAmbienceTags);
    }

    [Fact]
    public void GameplayEffectSettingsMatchExtractedPropertiesAndExplicitNulls()
    {
        MapConditionColdEffectSettings blizzard = MapConditionsCatalog.BlizzardColdEffectSettings;
        Assert.Equal(180, blizzard.CoolDuration);
        Assert.Equal(8, blizzard.WarmupDuration);
        Assert.Equal(8, blizzard.SnowMeltDuration);
        Assert.Equal(60, blizzard.CoveredInSnowDuration);
        Assert.Equal(false, blizzard.ShouldPlayFreezingAnimationWhileCold);
        Assert.Equal(0.3, blizzard.MinTemperatureForDamage);
        Assert.Equal(true, blizzard.UseFreezeLens);
        Assert.Null(blizzard.GameplayEffectPath);
        Assert.Null(blizzard.ColdBreathingEffectPath);

        MapConditionColdEffectSettings coldSnap = MapConditionsCatalog.ColdSnapDefault;
        Assert.Null(coldSnap.CoolDuration);
        Assert.Equal(30, coldSnap.WarmupDuration);
        Assert.Equal(30, coldSnap.SnowMeltDuration);
        Assert.Equal(45, coldSnap.CoveredInSnowDuration);
        Assert.Null(coldSnap.ShouldPlayFreezingAnimationWhileCold);
        Assert.Null(coldSnap.MinTemperatureForDamage);
        Assert.Null(coldSnap.UseFreezeLens);

        MapConditionElectromagneticStormSettings storm = MapConditionsCatalog.ElectromagneticStormDefault;
        Assert.Equal(140, storm.SerialSize);
        Assert.Equal(2.1, storm.LightningStrikeAnticipationDelay);
        Assert.Equal(10000, storm.DistanceThresholdForConcurrency);
        Assert.Equal(6, storm.MaxDynamicLocalizedStorms);
        Assert.Equal(80, storm.LightingHitChancePlayer);
        Assert.Equal(8, storm.MaxAmountOfStrikes);
        Assert.Equal(45, storm.FossilizedLightningSpawnInterval);

        MapConditionFrigateAIManagerSettings ai = MapConditionsCatalog.FrigateAIManager;
        Assert.Equal(["Enemy.Navigation.Frigate"], ai.FrigateSpaceNavQueryTags);
        Assert.Equal([0, 1, 1, 1, 0], ai.FrigateSpaceNavQueryTokenStream);
        Assert.Equal(240, ai.FlyingRespawnCooldownEscalation);
        Assert.Equal(15, ai.MaxNumActiveCouriers);

        MapConditionFrigateCargoDescentSettings descent = MapConditionsCatalog.FrigateCargoDescentLowSpeed;
        Assert.Equal(1200, descent.MaxSpeed);
        Assert.Equal(0.7, descent.SlowdownStartFraction);
        Assert.Equal(0.9, descent.SecondSlowdownStartFraction);
        Assert.Equal(1400, descent.SlowdownSpeed);
    }

    [Fact]
    public void PicnicTablesAndShieldFlickerSettingsMatchExtractedData()
    {
        Assert.Single(MapConditionsCatalog.RequiredItemTablePicnicA.Entries);
        Assert.Equal(1, MapConditionsCatalog.RequiredItemTablePicnicA.Entries[0].MinAmount);
        Assert.Equal(1, MapConditionsCatalog.RequiredItemTablePicnicA.Entries[0].MaxAmount);
        Assert.Null(MapConditionsCatalog.RequiredItemTablePicnicA.Entries[0].RequiredItemPath);

        Assert.Single(MapConditionsCatalog.RequiredItemTablePicnicB.Entries);
        Assert.Equal(3, MapConditionsCatalog.RequiredItemTablePicnicB.Entries[0].MinAmount);
        Assert.Equal(5, MapConditionsCatalog.RequiredItemTablePicnicB.Entries[0].MaxAmount);

        Assert.Equal(3, MapConditionsCatalog.RequiredItemTablePicnicC.Entries.Length);
        Assert.All(MapConditionsCatalog.RequiredItemTablePicnicC.Entries, row =>
        {
            Assert.Equal(10, row.MinAmount);
            Assert.Equal(20, row.MaxAmount);
            Assert.Null(row.RequiredItemPath);
        });

        MapConditionShieldFlickerSettings flicker1p = MapConditionsCatalog.ShieldFlicker1p;
        Assert.Equal(true, flicker1p.AudioAttachToComponent);
        Assert.Equal(2, flicker1p.AudioAttachmentRule);
        Assert.NotNull(flicker1p.DefaultSoundPath);

        MapConditionShieldFlickerSettings flicker3p = MapConditionsCatalog.ShieldFlicker3p;
        Assert.Null(flicker3p.AudioAttachToComponent);
        Assert.Null(flicker3p.AudioAttachmentRule);
        Assert.Null(flicker3p.DefaultSoundPath);
    }
}
