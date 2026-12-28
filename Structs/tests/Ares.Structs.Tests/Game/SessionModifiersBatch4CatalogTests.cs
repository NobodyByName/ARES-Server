using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked session modifier persistence definitions from <c>next-batch-session-modifiers-4.json</c>.</summary>
public sealed class SessionModifiersBatch4CatalogTests
{
    [Fact]
    public void Catalog_contains_twenty_five_unique_session_modifiers()
    {
        Assert.Equal(25, SessionModifiersBatch4Catalog.Definitions.Length);
        Assert.Equal(25, SessionModifiersBatch4Catalog.Definitions.Select(d => d.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, SessionModifiersBatch4Catalog.Definitions.Select(d => d.AssetId).Distinct().Count());
        foreach (SessionModifierBatch4Definition d in SessionModifiersBatch4Catalog.Definitions)
        {
            Assert.StartsWith("/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_", d.DataAssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.SessionMod.Weather", d.IdentifierTag, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Exact_tag_casing_and_suffix_exceptions_match_source_json()
    {
        SessionModifierBatch4Definition heavyRain = SessionModifiersBatch4Catalog.Definitions.Single(d => d.Name == "DA_Persistence_SessionMod_Weather_TheBlueGate_HeavyRain");
        Assert.Equal("Online.SessionMod.Weather", heavyRain.IdentifierTag);
        Assert.Equal(-270782177, heavyRain.AssetId);

        SessionModifierBatch4Definition[] frigates =
        [
            .. SessionModifiersBatch4Catalog.Definitions
                .Where(d => d.Name.Contains("_Frigate_Overcast", StringComparison.Ordinal)),
        ];
        Assert.Equal(4, frigates.Length);
        Assert.All(frigates, f => Assert.Contains(".frigate.", f.IdentifierTag, StringComparison.Ordinal));
        Assert.Equal("Online.SessionMod.Weather.frigate.Riventides", frigates[0].IdentifierTag);
        Assert.Equal(-1529707516, frigates[0].AssetId);
    }

    [Fact]
    public void First_and_last_entries_match_extracted_asset_ids()
    {
        Assert.Equal("DA_Persistence_SessionMod_Weather_RivenTides_SandStorm", SessionModifiersBatch4Catalog.Definitions[0].Name);
        Assert.Equal(-2020484050, SessionModifiersBatch4Catalog.Definitions[0].AssetId);
        Assert.Equal("DA_Persistence_SessionMod_Weather_TheDam_GreyMorning", SessionModifiersBatch4Catalog.Definitions[^1].Name);
        Assert.Equal(-1500781565, SessionModifiersBatch4Catalog.Definitions[^1].AssetId);
    }
}
