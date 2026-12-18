using Ares.Raid.World.Players;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The gun in hand's fire and reload, as the client's weapon update runs them each tick (<c>UWeaponItem.PendulumUpdate</c>):
/// a reload press, else an interruption when reloading is blocked, then what the gun's timer ends.
/// </summary>
public sealed partial class RaidWeapons
{
    /// <summary>The weapon's reload step while no interrupted reload is kept.</summary>
    private const int NoReloadStep = -1;

    /// <summary>
    /// Lockout after an interrupted reload of a firearm without partial reloads (a literal of
    /// <c>PendulumHandleReloadCancel</c>), in seconds.
    /// </summary>
    private const double ReloadCancelLockoutSeconds = 0.4;

    private readonly BoundedLog _reloadLog = new(12);
    private uint? _interactionBlocksReloadAt;

    /// <summary>The latest reload starts, interruptions and completions, with their frames, steps and times (diagnostics).</summary>
    public IReadOnlyList<string> ReloadLog => _reloadLog;

    /// <summary>
    /// The character started an interaction that blocks reloading (it immobilizes: a loot search, a breach, an elevator's
    /// descend switch). A reload of the gun in hand running at that input frame is interrupted; a tap (pickup, door or
    /// call button) does not interrupt it, as in the client.
    /// </summary>
    /// <param name="frame">The input frame of the press.</param>
    public void InteractionBlocksReload(uint frame) => _interactionBlocksReloadAt = Math.Min(frame, _interactionBlocksReloadAt ?? frame);

    /// <summary>The reload press, or the interruption of a blocked reload, and the reload a draw resumes.</summary>
    private void Reload(Gun gun, WeaponInput input, uint frame, bool blocked)
    {
        if (gun.ResumeReload)
        {
            gun.ResumeReload = false;
            if (gun.State == WeaponProtocol.IdleState && gun.ReloadStep != NoReloadStep)
            {
                StartReload(gun, frame, pressed: false);
            }
        }

        if (input.ReloadDown && !_reloadDown)
        {
            // A press starts a reload in any state but reloading, also while the shot's cooldown runs.
            if (gun.State != WeaponProtocol.ReloadingState && !blocked && CanReload(gun))
            {
                StartReload(gun, frame, pressed: true);
            }
        }
        else if (gun.State == WeaponProtocol.ReloadingState && blocked)
        {
            Interrupt(gun, frame, Remaining(gun, frame - 1));
        }
    }

    /// <summary>What the gun does once its timer has run out: finish a reload, fire, or dry fire into a reload.</summary>
    private void Dispatch(Gun gun, WeaponInput input, uint frame)
    {
        ContainerItem current = Loaded(gun);
        bool trigger = input is { AllowPrimary: true, FireBlocked: false, FireDown: true } && (!_fireDown || input.FirePressed);
        switch (gun.State)
        {
            case WeaponProtocol.ReloadingState:
                CompleteReload(gun);
                break;
            case WeaponProtocol.FiringState:
                // The shot's cooldown ends: the gun is idle, and may fire again from the next tick.
                gun.State = WeaponProtocol.IdleState;
                Version++;
                break;
            case WeaponProtocol.DryFireState:
                // The reload a dry fire asks for; it starts after this tick's timer step.
                if ((current.AmmoInClip >= SpecOf(gun).ClipSize && gun.ReloadStep == NoReloadStep) || !StartReload(gun, frame, pressed: false))
                {
                    gun.State = WeaponProtocol.IdleState;
                    Version++;
                }

                break;
            case var _ when trigger && current is { Durability: > 0, AmmoInClip: > 0 } && gun.ReloadStep == NoReloadStep:
                // The shot tick already counts down one tick of the time between shots.
                inventory.SetChamber(gun.Id, 0);
                gun.ReadyAt = frame + Frames(60 / SpecOf(gun).Firearm.FireRate) - 1;
                gun.FireCooldownEnd = gun.ReadyAt;
                gun.Shots++;
                gun.State = WeaponProtocol.FiringState;
                _firedFrame = frame;
                ShotsFired++;
                Version++;
                break;
            case var _ when trigger && current.Durability > 0:
                // An empty gun, or one with an interrupted reload, dry fires; the reload follows after the auto-reload delay.
                gun.State = WeaponProtocol.DryFireState;
                gun.ReadyAt = frame + Whole(Units(SpecOf(gun).Firearm.AutoReloadDelaySeconds));
                Version++;
                break;
        }
    }

    /// <summary>Whether a reload may start: an interrupted one resumes, or the magazine has room and reserve ammo is carried.</summary>
    private bool CanReload(Gun gun) =>
        gun.ReloadStep != NoReloadStep || (inventory.RoundsOf(SpecOf(gun).AmmoUsableIndex) > 0 && Loaded(gun).AmmoInClip < SpecOf(gun).ClipSize);

    /// <summary>
    /// Starts a reload: from the interrupted reload's step when one is kept, else a full one. A press starts it before the
    /// tick's timer step (it shows one tick less on the press tick); a dry fire or a draw starts it after.
    /// </summary>
    /// <returns>False when nothing could be loaded.</returns>
    private bool StartReload(Gun gun, uint frame, bool pressed)
    {
        FirearmSpec spec = SpecOf(gun);
        if (inventory.RoundsOf(spec.AmmoUsableIndex) <= 0 && gun.ReloadStep == NoReloadStep)
        {
            return false;
        }

        FirearmDefinition firearm = spec.Firearm;
        ulong units = gun.ReloadStep != NoReloadStep && firearm.PartialReload
            ? Units(PartialReloads.ResumeSeconds(firearm, spec.ReloadSeconds, gun.ReloadStep))
            : Units(spec.ReloadSeconds);
        gun.State = WeaponProtocol.ReloadingState;
        gun.ReadyAt = frame + Whole(units) - (pressed && units > 0 ? 1U : 0);
        gun.ReloadSlackUnits = ((ulong)Whole(units) * PawnBlackboard.TimePerTick) - units;
        _reloadLog.Add($"start@{frame} step={gun.ReloadStep} units={units}{(pressed ? " press" : "")}");
        Version++;
        return true;
    }

    /// <summary>
    /// Interrupts a running reload with <paramref name="leftUnits"/> of it left: within the grace time it completes,
    /// otherwise a partial reload keeps the last step it passed and the gun is idle at once.
    /// </summary>
    private void Interrupt(Gun gun, uint frame, ulong leftUnits)
    {
        FirearmSpec spec = SpecOf(gun);
        FirearmDefinition firearm = spec.Firearm;
        double left = ClientSeconds(leftUnits);
        if (left < firearm.ReloadGraceSeconds)
        {
            _reloadLog.Add($"grace@{frame} left={leftUnits}");
            CompleteReload(gun);
            return;
        }

        gun.State = WeaponProtocol.IdleState;
        if (firearm.PartialReload)
        {
            gun.ReloadStep = PartialReloads.Step(firearm, spec.ReloadSeconds, left);
            gun.ReadyAt = frame;
            _reloadLog.Add($"interrupt@{frame} left={leftUnits} step={gun.ReloadStep}");
        }
        else
        {
            gun.ReadyAt = frame + Whole(Units(ReloadCancelLockoutSeconds)) - 1;
        }

        Version++;
    }

    /// <summary>Loads the magazine from the reserve; the kept step is spent.</summary>
    private void CompleteReload(Gun gun)
    {
        ContainerItem loading = Loaded(gun);
        FirearmSpec spec = SpecOf(gun);
        if (inventory.SetChamber(gun.Id, Math.Min(spec.ClipSize, loading.AmmoInClip + inventory.RoundsOf(spec.AmmoUsableIndex)), consumeReserve: true))
        {
            ReloadsCompleted++;
        }

        gun.ReloadStep = NoReloadStep;
        gun.State = WeaponProtocol.IdleState;
        _reloadLog.Add($"done@{_frame}");
        Version++;
    }

    /// <summary>
    /// The gun's put-away ended, or it left the hand: it is idle with no time until ready while holstered. Put away
    /// mid-reload, its reload is interrupted with the time it had left when the put-away started, and its next draw
    /// resumes it; a gun that left the loadout loses its reload.
    /// </summary>
    private void PutAway(Gun gun, uint frame)
    {
        ulong left = Remaining(gun, frame - 1);
        gun.FrozenUnits = null;
        gun.PutAwayAt = null;
        switch (gun.State)
        {
            case WeaponProtocol.ReloadingState when Equipped().Any(item => item?.Id == gun.Id) && SpecOf(gun).Firearm.PartialReload:
                Interrupt(gun, frame, left);
                gun.ResumeReload = gun.ReloadStep != NoReloadStep;
                break;
            case WeaponProtocol.ReloadingState:
                gun.ReloadStep = NoReloadStep;
                break;
        }

        gun.State = WeaponProtocol.IdleState;
        gun.ReadyAt = Math.Min(gun.ReadyAt, frame);
    }

    /// <summary>The gun's time until ready at a tick, in time units: frozen while it is put away mid-reload.</summary>
    private static ulong Remaining(Gun gun, uint frame)
    {
        ulong ticks = gun.ReadyAt > frame ? (ulong)(gun.ReadyAt - frame) * PawnBlackboard.TimePerTick : 0;
        ulong slack = gun.State == WeaponProtocol.ReloadingState ? gun.ReloadSlackUnits : 0;
        return gun.FrozenUnits ?? (ticks > slack ? ticks - slack : 0);
    }

    private ContainerItem Loaded(Gun gun) => Equipped().First(item => item?.Id == gun.Id)!;

    /// <summary>Time units as the client reads them back in seconds (a single-precision value).</summary>
    private static double ClientSeconds(ulong units) => (float)(units * PawnBlackboard.TickSeconds / PawnBlackboard.TimePerTick);

    /// <summary>Ticks a time spans, rounded up; zero for none.</summary>
    private static uint Whole(ulong units) => checked((uint)((units + PawnBlackboard.TimePerTick - 1) / PawnBlackboard.TimePerTick));
}
