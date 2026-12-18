using Ares.Common.Game.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The gun in hand's trigger, as the client's weapon update runs it once the gun's timer has run out
/// (<c>UWeaponItem.PendulumUpdate</c>): a press fires a single, burst, automatic or bolt-action shot, or dry fires an
/// empty gun into a reload; a shot spends one round, whatever the projectiles it fires.
/// </summary>
public sealed partial class RaidWeapons
{
    /// <summary>Most shots the weapon state counts in a row (<c>ConsecutiveShots</c> is a byte).</summary>
    private const int MaximumConsecutiveShots = byte.MaxValue;

    /// <summary>What the gun does once its timer has run out: a reload step, a shot, the end of a cycle, or a press.</summary>
    private void Dispatch(Gun gun, WeaponInput input, uint frame)
    {
        ContainerItem current = Loaded(gun);
        FirearmStats stats = Stats(gun);
        bool pressed = input.FireDown && (!_fireDown || input.FirePressed);
        bool trigger = pressed && input is { AllowPrimary: true, FireBlocked: false };
        switch (gun.State)
        {
            case WeaponProtocol.ReloadingState when stats.Firearm.LoopingReload is { } looping:
                LoadRounds(gun, frame, looping);
                break;
            case WeaponProtocol.ReloadingState:
                CompleteReload(gun);
                break;
            case FirearmProtocol.ReloadEnterState:
                // The looping reload's entry ends: its first load starts.
                gun.State = WeaponProtocol.ReloadingState;
                SetTimer(gun, frame, (long)Units(stats.Firearm.LoopingReload!.LoopSeconds), beforeStep: false);
                Version++;
                break;
            case FirearmProtocol.ReloadExitState or FirearmProtocol.BoltActionState:
                gun.State = WeaponProtocol.IdleState;
                Version++;
                break;
            case WeaponProtocol.FiringState:
                KeepFiring(gun, input, frame, stats, current);
                break;
            case FirearmProtocol.WaitForBoltActionState:
                // The bolt cycles once the character stops aiming, or on a press.
                if (!input.SecondaryDown || pressed)
                {
                    gun.State = FirearmProtocol.BoltActionState;
                    SetTimer(gun, frame, (long)Units(stats.Firearm.CooldownSeconds), beforeStep: false);
                    Version++;
                }

                break;
            case WeaponProtocol.DryFireState:
                // The reload a dry fire asks for; it starts after this tick's timer step.
                if ((current.AmmoInClip >= stats.ClipSize && gun.ReloadStep == NoReloadStep) || !StartReload(gun, frame, pressed: false))
                {
                    gun.State = WeaponProtocol.IdleState;
                    Version++;
                }

                break;
            case var _ when trigger && current is { Durability: > 0, AmmoInClip: > 0 } && gun.ReloadStep == NoReloadStep:
                StartFire(gun, frame, stats);
                break;
            case var _ when trigger && current.Durability > 0:
                // An empty gun, or one with an interrupted reload, dry fires; the reload follows after the auto-reload delay.
                gun.State = WeaponProtocol.DryFireState;
                SetTimer(gun, frame, (long)Units(stats.Firearm.AutoReloadDelaySeconds), beforeStep: false);
                Version++;
                break;
        }
    }

    /// <summary>
    /// A press starts firing unless the last shot's cooldown still runs: the burst count restarts and the first shot
    /// goes. A bolt-action gun then waits for its bolt cycle.
    /// </summary>
    private void StartFire(Gun gun, uint frame, FirearmStats stats)
    {
        if (FireCooldown(gun, frame) > 0)
        {
            return;
        }

        gun.State = WeaponProtocol.FiringState;
        gun.ConsecutiveShots = 0;
        gun.BurstSize = stats.Firearm.BurstSize;
        Shoot(gun, frame, stats);
        if (stats.Firearm.FiringMode == FiringMode.BoltAction)
        {
            gun.State = FirearmProtocol.WaitForBoltActionState;
            SetTimer(gun, frame, 0, beforeStep: false);
        }

        Version++;
    }

    /// <summary>
    /// The time between shots has passed: a burst fires its next shot until it has fired its size, then waits its cooldown;
    /// an automatic gun fires while the trigger is held; a bolt-action gun waits for its bolt cycle; any gun is idle once
    /// empty, broken or released.
    /// </summary>
    private void KeepFiring(Gun gun, WeaponInput input, uint frame, FirearmStats stats, ContainerItem current)
    {
        FiringMode mode = stats.Firearm.FiringMode;
        bool more = current.Durability > 0 && mode switch
        {
            FiringMode.Burst => current.AmmoInClip > 0 && gun.ConsecutiveShots < gun.BurstSize,
            FiringMode.Auto => current.AmmoInClip > 0 && input is { FireDown: true, FireBlocked: false },
            _ => false,
        };
        switch (mode)
        {
            case var _ when more:
                Shoot(gun, frame, stats);
                break;
            case FiringMode.Burst when current is { Durability: > 0, AmmoInClip: > 0 }:
                gun.State = WeaponProtocol.IdleState;
                SetTimer(gun, frame, (long)Units(stats.Firearm.CooldownSeconds), beforeStep: false);
                break;
            case FiringMode.BoltAction when current.Durability > 0:
                gun.State = FirearmProtocol.WaitForBoltActionState;
                SetTimer(gun, frame, 0, beforeStep: false);
                break;
            default:
                gun.State = WeaponProtocol.IdleState;
                break;
        }

        Version++;
    }

    /// <summary>
    /// One shot: it spends a round and adds the time between shots to what is left of the gun's timer, which also sets the
    /// fire cooldown (a bolt-action gun's cooldown is its bolt cycle).
    /// </summary>
    private void Shoot(Gun gun, uint frame, FirearmStats stats)
    {
        long left = Carry(gun, frame) + (long)Units(60 / stats.FireRate);
        SetTimer(gun, frame, left, beforeStep: false);
        gun.FireCooldownFrom = frame;
        gun.FireCooldownUnits = stats.Firearm.FiringMode == FiringMode.BoltAction ? Units(stats.Firearm.CooldownSeconds) : (ulong)Math.Max(0, left);
        inventory.SetChamber(gun.Id, Loaded(gun).AmmoInClip - 1);
        gun.Shots++;
        gun.ConsecutiveShots = Math.Min(MaximumConsecutiveShots, gun.ConsecutiveShots + 1);
        gun.State = WeaponProtocol.FiringState;
        _firedFrame = frame;
        ShotsFired++;
    }

    /// <summary>
    /// Sets the gun's timer to <paramref name="units"/> on <paramref name="frame"/>. A timer set before the tick's timer step
    /// (a press, an interruption) counts that tick down too and may run out on it; one set after runs out on a later tick.
    /// The client keeps no negative time on a tick that sets nothing new.
    /// </summary>
    private static void SetTimer(Gun gun, uint frame, long units, bool beforeStep)
    {
        const long Tick = PawnBlackboard.TimePerTick;
        long left = beforeStep ? units - Tick : Math.Max(0, units);
        long ticks = left <= 0 ? (beforeStep ? 0 : 1) : (left + Tick - 1) / Tick;
        gun.ReadyAt = frame + checked((uint)ticks);
        gun.SlackUnits = checked((ulong)((ticks * Tick) - left));
    }

    /// <summary>
    /// The gun's time until ready after the timer step of <paramref name="frame"/>, which a shot adds to: below zero by the
    /// slack on the tick the timer ran out, one tick below zero on a later tick.
    /// </summary>
    private static long Carry(Gun gun, uint frame) => frame == gun.ReadyAt ? -(long)gun.SlackUnits : -PawnBlackboard.TimePerTick;

    /// <summary>The fire cooldown at a tick, in time units (<see cref="WeaponProtocol.WeaponFireCooldownField"/>).</summary>
    private static ulong FireCooldown(Gun gun, uint frame)
    {
        ulong spent = frame > gun.FireCooldownFrom ? (ulong)(frame - gun.FireCooldownFrom) * PawnBlackboard.TimePerTick : 0;
        return gun.FireCooldownUnits > spent ? gun.FireCooldownUnits - spent : 0;
    }

    /// <summary>The position of a gun's ammunition in the inventory state's ammunition list.</summary>
    private int AmmoIndex(ContainerItem gun) =>
        _items.Traits.Of(gun.AssetIndex).Ammunition is { } ammo && _items.AmmoIndices.TryGetValue(checked((ushort)ammo), out int index)
            ? index
            : throw new InvalidOperationException("The gun's ammunition is not in the inventory state's list");

    /// <summary>Whether a weapon state is part of a reload: a magazine reload, or a looping reload's entry, loads or exit.</summary>
    private static bool IsReloading(int state) =>
        state is WeaponProtocol.ReloadingState or FirearmProtocol.ReloadEnterState or FirearmProtocol.ReloadExitState;
}
