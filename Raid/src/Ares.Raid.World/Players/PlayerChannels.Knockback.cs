using Ares.Raid.Transport;
using Ares.Raid.World.Movement;

namespace Ares.Raid.World.Players;

/// <summary>
/// The pushes a player's character gets from others (<see cref="RaidPlayer.Shove"/>), which its movement plays as a knockback.
/// The client learns of one from its next frame. A knockback ends the interaction the character runs and calls its Snap Hook
/// back, and none starts while it runs. Nothing pushes a character in a pod of a MultiProbe capsule.
/// </summary>
public sealed partial class PlayerChannels
{
    // First tick of the latest knockback that interrupted the character.
    private uint? _interruptedBy;

    private bool KnockedBack => _frames.Movement?.Latest.Knockback is { Running: true };

    // Hands the hardest push since the last time to the character's next tick.
    private void FeedPush()
    {
        Push push = _member.TakePush();
        if (push.HasLevel && !_families.Of<PlayerMultiProbes>().InPod && _frames.Movement is { } movement)
        {
            movement.KnockBack(movement.Frame + 1, push);
        }
    }

    // Before the character's frames, which wait for an interaction and a Snap Hook: a knockback that runs ends both.
    private void ServiceKnockback(ReliableSender sender, double now)
    {
        if (_frames.Movement?.Latest.Knockback is not { Running: true, StartFrame: var start })
        {
            return;
        }

        _member.Weapons.CallHookBack(start);
        if (_interruptedBy == start)
        {
            return;
        }

        _interruptedBy = start;
        InterruptInteractions(sender, Interruption.Pushed, now);
    }
}
