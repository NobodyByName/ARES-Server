using Ares.Raid.Transport;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// What the raid's map condition or a flash freeze does to the character, for its own client: an entry of its active effects from when it
/// starts to freeze until it finds shelter, dies or leaves, and one for a moment after lightning struck close to it. The
/// client shows each by the entry's class.
/// </summary>
public sealed partial class PlayerChannels
{
    // The freezing and the lightning the client was shown: when each started and its replication id.
    private (double Since, int Id)? _freezingShown;
    private (double Since, int Id)? _lightningShown;

    // The classes of the effects the raid's map condition can have.
    private string[] ConditionEffectClasses =>
    [
        .. _member.Cold is { } cold ? [cold.Effect.Definition.EffectClass] : Array.Empty<string>(),
        .. _raid.Lightning is null ? Array.Empty<string>() : [LightningEffect.Definition.EffectClass],
        .. _raid.CoreFire is null ? Array.Empty<string>() : [BurningEffects.HarvesterVenting.Definition.EffectClass],
    ];

    // Shows the client that the character started or stopped freezing since the last call.
    private void ServiceFreezing(ReliableSender sender)
    {
        if (_member.Cold is { } cold)
        {
            ShowSince(sender, cold.Effect.Definition, cold.FreezingSince, ref _freezingShown);
        }
    }

    // Shows the client that lightning struck close to the character, for as long as the effect lasts and the character is up.
    private void ServiceLightningEffect(ReliableSender sender, double now)
    {
        double struckAt = _member.StruckAt;
        bool shows = _raid.WorldSeconds(now) - struckAt < LightningEffect.Definition.Duration
            && _member is { Left: false, Departed: false, Vitals.Status: PlayerStateStatus.Alive };
        ShowSince(sender, LightningEffect.Definition, shows ? struckAt : null, ref _lightningShown);
    }

    // Has the client's active effects hold an effect from a time on, or not at all.
    private void ShowSince(ReliableSender sender, GameplayEffectDefinition effect, double? since, ref (double Since, int Id)? shown)
    {
        if (!_abilitiesGranted || Nullable.Equals(since, shown?.Since))
        {
            return;
        }

        if (shown is { } ended)
        {
            _effects.Remove(sender, ended.Id);
        }

        shown = since is { } start ? (start, _effects.Add(sender, Effect(effect), start)) : null;
    }
}
