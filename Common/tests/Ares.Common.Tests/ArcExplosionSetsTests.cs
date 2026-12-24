using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary>The checks of the ARC explosion table against the damage models, on made-up data.</summary>
public sealed class ArcExplosionSetsTests
{
    private static readonly ArcDamageModel s_model = ArcDamageCalculatorTests.Wasp;

    private static readonly ArcExplosion s_blast = new(0, "Explode", [0], 1, true, "/Game/CSM.CSM_C", 0.5, 3, "/Game/GA.GA_C", 0.1, "/Game/GE.GE_C",
        [new ArcAttackDamage(ArcDamageType.Explosive, 60)],
        new BlastArea("/Game/GETT.GETT_C", 300, [new FloatCurveKey(0, 1, CurveInterpolation.Linear, 0, 0), new FloatCurveKey(1, 0.8f, CurveInterpolation.Linear, 0, 0)], true),
        [0]);

    [Fact]
    public void Explosions_are_found_by_class()
    {
        ArcExplosionSets explosions = Build(s_blast);
        Assert.Same(s_blast, Assert.Single(explosions.ByClass[s_model.ArcClass].Explosions));
        Assert.Single(explosions.All);
    }

    [Theory]
    [InlineData("class")]
    [InlineData("none")]
    [InlineData("twice")]
    [InlineData("id")]
    [InlineData("part")]
    [InlineData("destroyed part")]
    [InlineData("intactness")]
    [InlineData("timer")]
    [InlineData("no damage")]
    [InlineData("damage")]
    [InlineData("radius")]
    [InlineData("falloff")]
    [InlineData("stomp without a leg")]
    [InlineData("stomp with another's leg")]
    [InlineData("stomp in no time")]
    public void Explosions_that_cannot_belong_to_their_arc_are_refused(string fault)
    {
        ArcExplosion[] faulty = fault switch
        {
            "none" => [],
            "twice" => [s_blast, s_blast],
            "id" => [s_blast with { CapabilityId = 256 }],
            "part" => [s_blast with { PartIds = [s_model.Parts.Count] }],
            "destroyed part" => [s_blast with { DestroyedPartIds = [-1] }],
            "intactness" => [s_blast with { RequiredIntactness = 1.1 }],
            "timer" => [s_blast with { TimerSeconds = double.NaN }],
            "no damage" => [s_blast with { Damage = [] }],
            "damage" => [s_blast with { Damage = [new ArcAttackDamage(ArcDamageType.Explosive, -1)] }],
            "radius" => [s_blast with { Area = s_blast.Area with { Radius = 0 } }],
            "falloff" => [s_blast with { Area = s_blast.Area with { Falloff = [.. s_blast.Area.Falloff.Reverse()] } }],
            "stomp without a leg" => [s_blast with { TimerSeconds = 2, Stomp = new ArcStomp([], 1.7, 2, 50) }],
            "stomp with another's leg" => [s_blast with { TimerSeconds = 2, Stomp = new ArcStomp([s_model.Parts.Count], 1.7, 2, 50) }],
            "stomp in no time" => [s_blast with { TimerSeconds = 0, Stomp = new ArcStomp([0], 1.7, 2, 50) }],
            _ => [s_blast],
        };
        ArcExplosionSet set = new(fault == "class" ? "/Game/Other.Other_C" : s_model.ArcClass, faulty);
        Assert.Throws<GameDataException>(() => new ArcExplosionSets([set], Models()));
    }

    private static ArcExplosionSets Build(params ArcExplosion[] explosions) => new([new ArcExplosionSet(s_model.ArcClass, explosions)], Models());

    private static ArcDamageModels Models() => new SyntheticGameData().With(content => content with { ArcDamageModels = [s_model] }).Build().ArcDamage;
}
