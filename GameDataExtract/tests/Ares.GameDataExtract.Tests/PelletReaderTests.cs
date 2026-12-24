using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Tests;

/// <summary>The pellets of a shotgun, from what its ability sets and the defaults of its script.</summary>
public sealed class PelletReaderTests
{
    private const string Where = "/Game/GA_Shotgun.GA_Shotgun_C";

    [Fact]
    public void What_an_ability_does_not_set_comes_from_the_defaults_of_its_script()
    {
        Assert.Equal(new ArcPellets(6, 0.4, 0.05, 10, 1, 1, 0, 0, 10, 1, 4, 1000, 1), PelletReader.Read(Ability(), Where));

        ArcPellets set = PelletReader.Read(Ability(("NumProjectilesTotal", 25), ("ShotDelay", 0.01), ("HorizontalSpreadMultiplier", 3.0), ("VerticalAngularOffsetInterpolation", new[] { -5.0, 0.0 })), Where);
        Assert.Equal(new ArcPellets(25, 0.4, 0.01, 10, 3, 1, -5, 0, 10, 1, 4, 1000, 1), set);
    }

    [Fact]
    public void A_shotgun_that_spreads_its_pellets_at_random_is_not_supported() =>
        Assert.Contains("at random", Assert.Throws<UnsupportedCapabilityException>(() => PelletReader.Read(Ability(("bGuaranteeSpread", false)), Where)).Message, StringComparison.Ordinal);

    private static PropertyBag Ability(params (string Member, object Value)[] set) =>
        new(ScriptLayouts.Current.Schemas(ItemAssetSchemas.Natives).ForPath("/Script/Angelscript.ShotgunTraceProjectileAbility")!, set.ToDictionary(member => member.Member, member => member.Value));
}
