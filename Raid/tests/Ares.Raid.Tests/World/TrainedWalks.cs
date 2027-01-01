using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>The ways of walking the Leaper learned, from the game data the real-data tests read.</summary>
internal static class TrainedLeaper
{
    private static readonly Lazy<ArcTrainedGaits?> s_gaits =
        new(() => new RaidGameData(RealGameData.Data, RealGameData.Dam, ShippedContent.Value, weights: RealGameData.Weights).ArcBuilds[Arcs.Leaper].Gaits, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>The ways of walking; skips the calling test when the game data does not hold them.</summary>
    public static ArcTrainedGaits Gaits
    {
        get
        {
            _ = RealGameData.Require();
            Assert.SkipWhen(s_gaits.Value is null, "The game data was extracted without an older copy of the game, which holds how ARCs learned to walk");
            return s_gaits.Value!;
        }
    }
}
