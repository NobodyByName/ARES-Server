using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The ARCs that hold on to the character, for its own client: the slow, the bites and the blocks while one does, then the
/// release in its active effects. While held the character's weapons neither fire, reload nor use anything; the slow goes
/// with the character's carried load (<see cref="ServiceCarriedLoad"/>).
/// </summary>
public sealed partial class PlayerChannels
{
    // The hold or release the client was shown: its phase, when it started, and the replication ids of its effects.
    private GrabbedPhase _grabbedShown;
    private double _grabbedShownAt;
    private int[] _grabbedEffects = [];

    // Whether the client was shown its character's life state as held.
    private bool _crabbedShown;

    // The last bunch of the change the client was sent.
    private ReliableKey? _grabbedChange;

    // The classes of the effects of an ARC's hold.
    private static string[] GrabbedEffectClasses =>
        [GrabbedEffects.Slow.EffectClass, GrabbedEffects.Damage.EffectClass, GrabbedEffects.Block.EffectClass, GrabbedEffects.Release.EffectClass];

    private bool Held(double now) => _member.Grabs.PhaseAt(_raid.WorldSeconds(now)) == GrabbedPhase.Held;

    // Shows the client each change of the hold: the effects of the phase that ended go, and those of the new one come with
    // the time they started at. A client that gets here late is shown the phase that runs then.
    private void ServiceGrabbed(ReliableSender sender, double now)
    {
        if (!_abilitiesGranted)
        {
            return;
        }

        PlayerGrabs grabs = _member.Grabs;
        GrabbedPhase phase = grabs.PhaseAt(_raid.WorldSeconds(now));
        double startedAt = phase == GrabbedPhase.None ? 0 : grabs.StartOf(phase);
        if (phase == _grabbedShown && startedAt.Equals(_grabbedShownAt))
        {
            return;
        }

        (_grabbedShown, _grabbedShownAt) = (phase, startedAt);
        _grabbedChange = _effects.Remove(sender, _grabbedEffects) ?? _grabbedChange;
        _grabbedEffects = [];
        SelfEffect[] effects = phase switch
        {
            GrabbedPhase.Held =>
            [
                Effect(GrabbedEffects.Slow) with { ModifierMagnitudes = [GrabbedEffects.SlowMaxSpeedModifier] },
                Effect(GrabbedEffects.Damage),
                Effect(GrabbedEffects.Block),
            ],
            GrabbedPhase.Released => [Effect(GrabbedEffects.Release)],
            _ => [],
        };
        if (effects.Length > 0)
        {
            (_grabbedEffects, _grabbedChange) = _effects.Add(sender, effects, startedAt);
        }
    }

    // A held raider has a life state of its own (PlayerStateStatus.Crabbed) on the character and the player state: the client
    // then offers no interaction but the one that pulls the ARCs off. One who goes down meanwhile is shown as downed
    // instead, before this.
    private void ServiceCrabbed(ReliableSender sender)
    {
        bool up = LifeShown == PlayerStateStatus.Alive && _member.Vitals.Status == PlayerStateStatus.Alive;
        bool crabbed = up && _grabbedShown == GrabbedPhase.Held;
        if (crabbed == _crabbedShown)
        {
            return;
        }

        _crabbedShown = crabbed;
        if (!up)
        {
            return;
        }

        PlayerStateStatus status = crabbed ? PlayerStateStatus.Crabbed : PlayerStateStatus.Alive;
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, _raid.State.PawnStatusContent(status)));
        sender.Queue(Bunches.Actor(ChannelLayout.PlayerState, _raid.State.PlayerStateStatusContent(status)));
    }
}
