using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class SessionModifiersBatchTwoCatalogTests
{
    [Fact]
    public void Catalog_contains_the_twenty_five_extracted_weather_session_modifiers()
    {
        Assert.Equal(25, SessionModifiersBatchTwoCatalog.Modifiers.Count);
        Assert.Equal(25, SessionModifiersBatchTwoCatalog.ByAssetName.Count);
        Assert.Equal(25, SessionModifiersBatchTwoCatalog.Modifiers.Select(m => m.AssetId).Distinct().Count());
        Assert.Equal(25, SessionModifiersBatchTwoCatalog.Modifiers.Select(m => m.Identifier).Distinct(StringComparer.Ordinal).Count());

        foreach (SessionModifierBatchTwoDefinition modifier in SessionModifiersBatchTwoCatalog.Modifiers)
        {
            Assert.StartsWith("/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_", modifier.PackagePath, StringComparison.Ordinal);
            Assert.StartsWith("Online.SessionMod.Weather.", modifier.Identifier, StringComparison.Ordinal);
            Assert.NotEqual(0, modifier.AssetId);
        }
    }

    [Fact]
    public void Key_identifiers_and_asset_ids_match_extraction_verbatim()
    {
        SessionModifierBatchTwoDefinition frigate = SessionModifiersBatchTwoCatalog.ByAssetName["DA_Persistence_SessionMod_Weather_FrozenTrail_Frigate_Overcast"];
        Assert.Equal("Online.SessionMod.Weather.frigate.FrozenTrail", frigate.Identifier);
        Assert.Equal(1211463663, frigate.AssetId);

        SessionModifierBatchTwoDefinition nightSm = SessionModifiersBatchTwoCatalog.ByAssetName["DA_Persistence_SessionMod_Weather_MountainCompound_NightSM"];
        Assert.Equal("Online.SessionMod.Weather.NightStellaMontis", nightSm.Identifier);
        Assert.Equal(1979177371, nightSm.AssetId);

        SessionModifierBatchTwoDefinition night = SessionModifiersBatchTwoCatalog.ByAssetName["DA_Persistence_SessionMod_Weather_Night"];
        Assert.Equal("Online.SessionMod.Weather.Night", night.Identifier);
        Assert.Equal(2004579680, night.AssetId);

        SessionModifierBatchTwoDefinition rivenDawn = SessionModifiersBatchTwoCatalog.ByAssetName["DA_Persistence_SessionMod_Weather_RivenTides_RedDawn"];
        Assert.Equal("Online.SessionMod.Weather.RedDawn.RivenTides", rivenDawn.Identifier);
        Assert.Equal(89374978, rivenDawn.AssetId);
    }
}
