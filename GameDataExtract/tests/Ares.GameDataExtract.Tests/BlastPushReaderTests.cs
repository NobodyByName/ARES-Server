using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Physics;

namespace Ares.GameDataExtract.Tests;

/// <summary>How hard blasts and landings push, from what an ability stores.</summary>
public sealed class BlastPushReaderTests
{
    private const string Curve = "ShockwaveForceMagnitudeCurve";
    private const string Steps = "NormalizedMaxDistanceToKnockbackForce";

    // A type without members falls back for any.
    private static readonly StructSchema s_any = new("Any", []);

    [Fact]
    public void A_curve_holds_each_strength_up_to_the_next_ones_distance()
    {
        BlastPush push = BlastPushReader.Curve(Bag((Curve, Entries(Entry(0.5, 1), Entry(null, 4)))), Curve, 300);
        Assert.Equal((ForceMagnitude.VeryHeavy, ForceMagnitude.Small, ForceMagnitude.Small), (push.At(149), push.At(151), push.At(300)));
        Assert.Equal(ForceMagnitude.Medium, BlastPushReader.Curve(Bag(), Curve, 300).At(300));
    }

    [Fact]
    public void A_curve_without_entries_or_with_two_for_one_distance_is_an_error()
    {
        Assert.Throws<InvalidDataException>(() => BlastPushReader.Curve(Bag((Curve, Entries())), Curve, 300));
        Assert.Throws<InvalidDataException>(() => BlastPushReader.Curve(Bag((Curve, Entries(Entry(null, 1), Entry(null, 4)))), Curve, 300));
    }

    [Fact]
    public void A_landing_without_strengths_or_with_one_for_no_distance_is_an_error()
    {
        Assert.Equal(ForceMagnitude.VeryHeavy, BlastPushReader.Landing(Bag(), 450).At(90));
        Assert.Equal(ForceMagnitude.Small, BlastPushReader.Landing(Bag((Steps, new object[] { Step(1, 1) })), 450).At(90));
        Assert.Throws<InvalidDataException>(() => BlastPushReader.Landing(Bag((Steps, Array.Empty<object>())), 450));
        Assert.Throws<InvalidDataException>(() => BlastPushReader.Landing(Bag((Steps, new object[] { Step(1, 1), Step(null, 4) })), 450));
    }

    private static PropertyBag Entries(params object[] entries) => Bag(("Entries", entries));

    private static PropertyBag Entry(double? value, byte strength) => At("Value", value, strength);

    private static PropertyBag Step(double? distance, byte strength) => At("Distance", distance, strength);

    private static PropertyBag At(string member, double? distance, byte strength) =>
        distance is { } from ? Bag((member, from), ("Magnitude", strength)) : Bag(("Magnitude", strength));

    private static PropertyBag Bag(params (string Name, object Value)[] members) => new(s_any, members.ToDictionary(member => member.Name, member => member.Value));
}
