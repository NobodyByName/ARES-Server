using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Enemies;

/// <summary>A change of one part's health.</summary>
/// <param name="PartId">The part.</param>
/// <param name="Health">Its health after the change.</param>
/// <param name="Change">The health it lost, as a negative number: at most what it had.</param>
/// <param name="Taken">The damage it took, which may exceed what it had; zero for a part broken by its group.</param>
/// <param name="Reason">Why it changed.</param>
/// <param name="Severity">How the change looks to the shooter: the hit's severity on the hit part, else normal.</param>
/// <param name="Propagated">Whether the change came indirectly: damage passed on from the hit part, or the part's health group breaking.</param>
public sealed record ArcPartChange(int PartId, double Health, double Change, double Taken, ArcDamageReason Reason, ArcDamageSeverity Severity, bool Propagated)
{
    /// <summary>Whether the change broke the part.</summary>
    public bool Destroyed => Reason != ArcDamageReason.Damaged;
}

/// <summary>What one hit or one dose of frame damage did to an ARC.</summary>
/// <param name="RawDamage">The damage before the hit part's resistance (the damage itself for frame damage).</param>
/// <param name="TakenDamage">The damage the hit part (or the frame) took after resistance.</param>
/// <param name="Severity">How the hit looks to the shooter.</param>
/// <param name="Changes">The parts whose health changed, in the order the game applies them.</param>
/// <param name="FrameDestroyed">Whether the frame broke, which destroys the ARC.</param>
public sealed record ArcDamageOutcome(double RawDamage, double TakenDamage, ArcDamageSeverity Severity, IReadOnlyList<ArcPartChange> Changes, bool FrameDestroyed)
{
    /// <summary>A hit that changed nothing: it struck a broken part or a destroyed ARC.</summary>
    public static ArcDamageOutcome None { get; } = new(0, 0, ArcDamageSeverity.Normal, [], false);

    /// <summary>Writes the new health of every changed part into <paramref name="health"/> (by part id).</summary>
    public void ApplyTo(Span<double> health)
    {
        foreach (ArcPartChange change in Changes)
        {
            health[change.PartId] = change.Health;
        }
    }
}
