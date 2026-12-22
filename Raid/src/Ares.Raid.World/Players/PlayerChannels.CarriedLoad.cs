using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The character's carried load for its own client: from the carrying limit on, the heavy effect and the speed attribute
/// it lowers; far above it, the super-heavy effect too, which forces a walk and blocks jumping. The load follows the
/// weight the client was last shown, and the character's simulation takes it once the client has it.
/// </summary>
public sealed partial class PlayerChannels
{
    // The load the client was shown, the replication ids of its effects, and the last bunch of the change while the client
    // has not acknowledged it.
    private CarriedMovement _loadShown = CarriedMovement.None;
    private int[] _loadEffects = [];
    private ReliableKey? _loadChange;

    // The speed attribute the client has.
    private float _maxSpeedShown = 1;

    // The classes of the effects of carrying too much.
    private static string[] CarriedLoadEffectClasses => [CarriedLoadEffects.Heavy.EffectClass, CarriedLoadEffects.SuperHeavy.EffectClass];

    /// <summary>What the character's simulation takes its carried load for on its next frame.</summary>
    public CarriedMovement MovementLoad => _frames.Movement is { } movement ? movement.LoadAt(movement.Frame + 1) : CarriedMovement.None;

    private void ServiceCarriedLoad(ReliableSender sender, double now)
    {
        if (!_abilitiesGranted)
        {
            return;
        }

        if (_loadChange is { } change)
        {
            if (sender.Pending(change) || _frames.Movement is not { } movement)
            {
                return;
            }

            movement.SetLoad(movement.Frame + 1, _loadShown);
            _loadChange = null;
        }

        CarriedMovement load = CarriedLoad();
        if (load == _loadShown)
        {
            return;
        }

        ReliableKey? last = null;
        if (_loadEffects.Length > 0)
        {
            (StableSubobjectContent removal, _effectKeys) = _raid.State.EffectsRemoved(_player, _loadEffects, _effectKeys);
            last = sender.Queue(Bunches.Actor(ChannelLayout.Pawn, removal.Write));
            _loadEffects = [];
        }

        bool changesSpeed = !load.SpeedMultiplier.Equals(_loadShown.SpeedMultiplier);
        _loadShown = load;
        if (changesSpeed)
        {
            last = ShowMaxSpeed(sender) ?? last;
        }

        if (load.Load != Movement.CarriedLoad.Normal)
        {
            SelfEffect heavy = Effect(CarriedLoadEffects.Heavy) with { ModifierMagnitudes = [load.SpeedMultiplier] };
            SelfEffect[] effects = load.Load == Movement.CarriedLoad.SuperHeavy ? [heavy, Effect(CarriedLoadEffects.SuperHeavy)] : [heavy];
            (StableSubobjectContent addition, _effectKeys, _loadEffects) = _raid.State.SelfEffectsAdded(_player, effects, _raid.WorldSeconds(now), _effectKeys);
            last = sender.Queue(Bunches.Actor(ChannelLayout.Pawn, addition.Write));
        }

        _loadChange = last;
    }

    // What the weight the client was shown does to the character; a dead one carries nothing.
    private CarriedMovement CarriedLoad()
    {
        int slowdown = _raid.GameData.Settings.OverweightSlowdownPercent;
        WeightAttributes weight = _frames.ShownWeight;
        return slowdown == 0 || _member.Vitals.Status == PlayerStateStatus.Dead
            ? CarriedMovement.None
            : CarriedMovement.Of(weight.Weight, weight.MaxWeight, slowdown);
    }

    // Sends the speed attribute when it changed: an electric shock's slow replaces the load's.
    private ReliableKey? ShowMaxSpeed(ReliableSender sender)
    {
        float speed = _loadShown.Input(_electrifiedShown == ElectrifiedPhase.Stunned).Attributes.MaxSpeed;
        if (speed.Equals(_maxSpeedShown))
        {
            return null;
        }

        _maxSpeedShown = speed;
        return sender.Queue(Bunches.Actor(ChannelLayout.Pawn, _raid.State.MaxSpeedContent(_player, speed).Write));
    }
}
