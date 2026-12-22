using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The animations one ARC's clients are told to play (<see cref="ArcAnimationSet"/>): those its alertness plays, and the
/// ball of a rolling ARC, which folds while it is alerted.
/// </summary>
/// <param name="set">The animations of its class.</param>
public sealed class ArcAnimator(ArcAnimationSet set)
{
    // How long after it was alerted, or calmed down, a ball folds or unfolds (seconds).
    private const double FoldSeconds = 0.5;

    private readonly ArcAnimation[] _animations = [.. ArcAnimations.Unplayed(set.Count).Animations];
    private int _alertness = ArcAiState.Idle;
    private double _changedAt;

    /// <summary>The variable's slot in the ARC's blackboard.</summary>
    public int Slot => set.Slot;

    /// <summary>The variable's values now.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values() => new ArcAnimations(_animations).Values();

    /// <summary>Plays what the ARC's alertness calls for.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="alertness">Its alertness.</param>
    public void Update(double now, int alertness)
    {
        if (alertness != _alertness)
        {
            Change(alertness);
            if ((alertness == ArcAiState.Idle) != (_alertness == ArcAiState.Idle))
            {
                _changedAt = now;
            }

            _alertness = alertness;
        }

        if (set.Fold is { } fold && now - _changedAt >= FoldSeconds)
        {
            Fold(fold, alertness != ArcAiState.Idle);
        }
    }

    // An ARC that starts to fight at once was alert on its way there.
    private void Change(int alertness)
    {
        foreach (ArcAlertnessAnimation animation in set.OnAlertness)
        {
            bool reached = animation.Alertness == alertness || (animation.Alertness > _alertness && animation.Alertness < alertness);
            if (reached && (animation.From ?? _alertness) == _alertness)
            {
                Play(animation.Index, ArcAnimationPlayMode.Forward, animation.Restarts);
            }
            else if (animation.Reverts && animation.Alertness == _alertness)
            {
                Play(animation.Index, ArcAnimationPlayMode.Backward, animation.Restarts);
            }
        }
    }

    // A ball that never folded has nothing to unfold.
    private void Fold(int index, bool closed)
    {
        if (closed || _animations[index].PlayMode != ArcAnimationPlayMode.Stopped)
        {
            Play(index, closed ? ArcAnimationPlayMode.Forward : ArcAnimationPlayMode.Backward, false);
        }
    }

    private void Play(int index, ArcAnimationPlayMode mode, bool restart)
    {
        ArcAnimation played = _animations[index];
        if (played.PlayMode != mode)
        {
            _animations[index] = played with { PlayMode = mode };
        }
        else if (restart)
        {
            _animations[index] = played with { RestartCounter = unchecked((byte)(played.RestartCounter + 1)) };
        }
    }
}
