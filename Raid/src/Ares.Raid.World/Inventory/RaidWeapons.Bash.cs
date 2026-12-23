using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The bash of the gun in hand (<see cref="WeaponBash"/>): it runs after the gun's own update while the gun is settled in
/// the hand of a character with the skill for it, and everyone gets it with the gun's node.
/// </summary>
public sealed partial class RaidWeapons
{
    private static readonly PendulumQuaternionField s_bashDirection =
        (PendulumQuaternionField)PendulumRegistry.Descriptors[FirearmNodes.Plain.Descriptor].Fields[WeaponBashProtocol.DirectionField];

    private readonly Dictionary<uint, (Guid Gun, WeaponBash Bash)> _bashByFrame = [];
    private BashStroke? _bashStroke;
    private uint _bashedFrame;

    // Stamina of the bashes that started since a tick of the movement last took it.
    private double _bashCost;

    /// <summary>Whether the character has the skill to bash with its guns.</summary>
    public bool CanBash { get; init; }

    /// <summary>What the gun in hand can hit with the latest applied input, once: a repeated input hits nothing again.</summary>
    /// <returns>The stroke, or null when the gun does not hit or its stroke was taken.</returns>
    public BashStroke? TakeBash()
    {
        BashStroke? stroke = _bashStroke;
        _bashStroke = null;
        return stroke;
    }

    /// <summary>The stroke of the latest applied input hit something, so that the bash of the gun in hand hits nothing else.</summary>
    public void LandBash()
    {
        if (_active is not { } active || !_guns.TryGetValue(active, out HeldFirearm? gun))
        {
            return;
        }

        gun.Bash = gun.Bash.Land(SnapHookUse.Time(_frame + 1));
        _bashByFrame[_frame] = (gun.Id, gun.Bash);
        Version++;
    }

    // What the bash does to its holder's movement: nothing while the gun does not update.
    private BashMovement? BashEffect(HeldFirearm gun) => _bashedFrame != 0 && _bashedFrame == _frame
        ? new BashMovement(gun.Bash.Available, gun.Bash.Running, gun.Bash.BlocksSprint, _bashCost)
        : null;

    /// <summary>The bash of a gun, or null when its holder has no skill for it or its class has none.</summary>
    private MeleeAttackDefinition? Bash(ContainerItem gun) => CanBash ? _items.Bashes.GetValueOrDefault(gun.AssetIndex) : null;

    /// <summary>One tick of the bash of the gun in hand; a gun that is not settled in it has none.</summary>
    private void UpdateBash(HeldFirearm gun, ContainerItem item, WeaponInput input, uint frame, HandState hand, MoodInput mood, Vector3D? aim)
    {
        if (Bash(item) is not { } attack)
        {
            return;
        }

        if (!ItemUpdates(frame, hand))
        {
            EndBash(gun, frame);
            return;
        }

        WeaponBash before = gun.Bash;
        bool blocked = input.FireBlocked || mood.FireBlocked || gun.State is WeaponProtocol.FiringState or FirearmProtocol.ChargeEnterState or FirearmProtocol.ChargeState;
        gun.Bash = before.Step(new BashInput(SnapHookUse.Time(frame + 1), input.SkillPressed, blocked, aim), attack);
        if (gun.Bash.StartedAt != before.StartedAt && (gun.Reloading || gun.State == WeaponProtocol.DryFireState))
        {
            CancelReload(gun, frame, gun.Remaining(frame), beforeStep: false);
        }

        _bashCost += gun.Bash.StaminaCost;
        _bashedFrame = frame;
        _bashStroke = gun.Bash.Stroke(attack);
        KeepBash(gun, frame, before);
    }

    /// <summary>The gun has left the hand, or is on its way: its bash ends.</summary>
    private void EndBash(HeldFirearm gun, uint frame)
    {
        WeaponBash before = gun.Bash;
        gun.Bash = before.PutAway();
        KeepBash(gun, frame, before);
    }

    // Keeps the bash of a frame for its node. A bash that starts, goes on to its next phase or ends gets a frame.
    private void KeepBash(HeldFirearm gun, uint frame, WeaponBash before)
    {
        _bashByFrame[frame] = (gun.Id, gun.Bash);
        _bashByFrame.Remove(frame - 64);
        if ((gun.Bash.Phase, gun.Bash.StartedAt) != (before.Phase, before.StartedAt))
        {
            Version++;
        }
    }

    /// <summary>The bash in a gun's node at a frame, by the fields of the plain weapon node; nothing before the first one.</summary>
    private IEnumerable<PendulumValue> BashValues(HeldFirearm gun, uint frame)
    {
        WeaponBash bash = _bashByFrame.TryGetValue(frame, out (Guid Gun, WeaponBash Bash) kept) && kept.Gun == gun.Id ? kept.Bash : gun.Bash;
        if (bash is { Running: false, StartedAt: WeaponBashProtocol.NoTime, HitAt: WeaponBashProtocol.NoTime, Direction: null })
        {
            yield break;
        }

        if (bash.Direction is { } direction)
        {
            yield return new PendulumQuaternionValue(WeaponBashProtocol.DirectionField, PendulumRotations.FromDirection(direction.X, direction.Y, direction.Z, s_bashDirection));
        }

        yield return new PendulumIntegerValue(WeaponBashProtocol.StartTimeField, checked((ulong)((long)PawnSlideState.TimeBias + bash.StartedAt)));
        yield return new PendulumIntegerValue(WeaponBashProtocol.HitTimeField, checked((ulong)((long)PawnSlideState.TimeBias + bash.HitAt)));
        yield return new PendulumIntegerValue(WeaponBashProtocol.PhaseField, (ulong)bash.Phase);
    }
}
