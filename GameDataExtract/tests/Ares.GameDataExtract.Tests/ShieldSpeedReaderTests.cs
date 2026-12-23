using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game;

namespace Ares.GameDataExtract.Tests;

public sealed class ShieldSpeedReaderTests
{
    [Fact]
    public void Each_effect_gives_its_speed_and_a_missing_one_leaves_it()
    {
        Assert.Equal(new ShieldSpeeds(0.9, 0.95), ShieldSpeedReader.Speeds("Set", [(GameNames.ShieldSpeedEffects.Sprint, 0.95), (GameNames.ShieldSpeedEffects.Run, 0.9)]));
        Assert.Equal(new ShieldSpeeds(1, 0.95), ShieldSpeedReader.Speeds("Set", [(GameNames.ShieldSpeedEffects.Sprint, 0.95)]));
        Assert.Equal(ShieldSpeeds.Unchanged, ShieldSpeedReader.Speeds("Set", []));
    }

    [Fact]
    public void An_effect_on_something_else_or_a_second_one_on_the_same_speed_is_refused()
    {
        Assert.Contains("/Script/Other", Assert.Throws<InvalidDataException>(() => ShieldSpeedReader.Speeds("Set", [("/Script/Other", 1)])).Message, StringComparison.Ordinal);
        Assert.Throws<InvalidDataException>(() => ShieldSpeedReader.Speeds("Set", [(null, 1)]));
        Assert.Throws<InvalidDataException>(() =>
            ShieldSpeedReader.Speeds("Set", [(GameNames.ShieldSpeedEffects.Run, 0.9), (GameNames.ShieldSpeedEffects.Run, 0.9)]));
    }

    [Fact]
    public void The_magnitude_is_that_of_the_first_quality_level()
    {
        Assert.Equal(0.9, ShieldSpeedReader.Magnitude("Set", Effect([0.9, 0.8])));
        Assert.Throws<InvalidDataException>(() => ShieldSpeedReader.Magnitude("Set", Effect([])));
        Assert.Throws<InvalidDataException>(() => ShieldSpeedReader.Magnitude("Set", Bag([])));
    }

    private static PropertyBag Effect(object[] levels) => Bag(new Dictionary<string, object> { ["Modifiers"] = new object[] { Bag(new Dictionary<string, object> { ["Modifier"] = levels }) } });

    private static PropertyBag Bag(Dictionary<string, object> values) => new(EngineStructs.GameplayTag, values);
}
