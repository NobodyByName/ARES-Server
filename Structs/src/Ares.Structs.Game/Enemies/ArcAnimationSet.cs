namespace Ares.Structs.Game.Enemies;

/// <summary>An animation that plays when its ARC becomes idle, alert or fights.</summary>
/// <param name="Index">Its place among the ARC's animations.</param>
/// <param name="Alertness">It plays when the ARC reaches this alertness (<see cref="ArcAiState.Alertness"/>).</param>
/// <param name="From">It plays only when the ARC comes from this alertness; null for any.</param>
/// <param name="Reverts">Whether it plays backward once the ARC leaves the alertness; otherwise it stays played.</param>
/// <param name="Restarts">Whether it plays again each time, from its start; otherwise one that is played already stays so.</param>
public sealed record ArcAlertnessAnimation(int Index, int Alertness, int? From = null, bool Reverts = false, bool Restarts = false);

/// <summary>
/// The animations of an ARC's class that the server tells clients to play (<see cref="ArcAnimations"/>), and what plays
/// each one. An animation that nothing here plays stays unplayed.
/// </summary>
/// <param name="Slot">Slot of its animations variable.</param>
/// <param name="Count">How many animations its class has.</param>
/// <param name="OnAlertness">The animations its alertness plays.</param>
public sealed record ArcAnimationSet(int Slot, int Count, IReadOnlyList<ArcAlertnessAnimation> OnAlertness)
{
    /// <summary>The animation that closes a rolling ARC's ball, and played backward opens it again; null for an ARC that has none.</summary>
    public int? Fold { get; init; }
}
