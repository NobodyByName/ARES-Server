using Ares.Common.Game.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The gun in hand's reload, as the client's weapon update runs it each tick (<c>UWeaponItem.PendulumUpdate</c>): a reload
/// press, else an interruption when reloading is blocked, then what the gun's timer ends. A magazine reload loads every
/// round it can at its end; a looping reload loads a few rounds per loop until the magazine is full, the reserve is out
/// or a shot or aim press asks it to stop.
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

    /// <summary>
    /// A bolt cycle put away with at least this much left is done again on the next draw (a literal of
    /// <c>HandleUndeploy</c>), in seconds.
    /// </summary>
    private const double BoltRestartSeconds = 0.4;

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
            if (!IsReloading(gun.State) && !blocked && CanReload(gun))
            {
                StartReload(gun, frame, pressed: true);
            }
        }
        else if (IsReloading(gun.State) && blocked)
        {
            if (Stats(gun).Firearm.LoopingReload is not null)
            {
                // A blocked looping reload stops at once, with the lockout of a cancelled reload.
                gun.State = WeaponProtocol.IdleState;
                SetTimer(gun, frame, (long)Units(ReloadCancelLockoutSeconds), beforeStep: true);
                _reloadLog.Add($"cancel@{frame}");
                Version++;
            }
            else
            {
                Interrupt(gun, frame, Remaining(gun, frame - 1));
            }
        }

        // A shot or aim press during a looping reload's entry or loads stops it after its current load.
        if (gun.State is not (WeaponProtocol.ReloadingState or FirearmProtocol.ReloadEnterState) || Stats(gun).Firearm.LoopingReload is null
            || gun.WantExitReload || !((input is { FireDown: true, FireBlocked: false } && (!_fireDown || input.FirePressed)) || input.SecondaryPressed))
        {
            return;
        }

        gun.WantExitReload = true;
        Version++;
    }

    /// <summary>Whether a reload may start: an interrupted one resumes, or the magazine has room and reserve ammo is carried.</summary>
    private bool CanReload(Gun gun) =>
        gun.ReloadStep != NoReloadStep || (inventory.Reserve(Loaded(gun)) > 0 && Loaded(gun).AmmoInClip < Stats(gun).ClipSize);

    /// <summary>
    /// Starts a reload: from the interrupted reload's step when one is kept, else a full one. A press starts it before the
    /// tick's timer step (it shows one tick less on the press tick); a dry fire or a draw starts it after.
    /// </summary>
    /// <returns>False when nothing could be loaded.</returns>
    private bool StartReload(Gun gun, uint frame, bool pressed)
    {
        if (inventory.Reserve(Loaded(gun)) <= 0 && gun.ReloadStep == NoReloadStep)
        {
            return false;
        }

        FirearmStats stats = Stats(gun);
        ulong units = stats.Firearm.LoopingReload is { } looping ? Units(looping.EntrySeconds)
            : gun.ReloadStep != NoReloadStep && stats.Firearm.PartialReload
                ? Units(PartialReloads.ResumeSeconds(stats.Firearm, stats.ReloadSeconds, gun.ReloadStep))
                : Units(stats.ReloadSeconds);
        gun.State = stats.Firearm.LoopingReload is null ? WeaponProtocol.ReloadingState : FirearmProtocol.ReloadEnterState;
        SetTimer(gun, frame, (long)units, beforeStep: pressed);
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
        (FirearmDefinition firearm, _, _, double reloadSeconds) = Stats(gun);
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
            gun.ReloadStep = PartialReloads.Step(firearm, reloadSeconds, left);
            gun.ReadyAt = frame;
            _reloadLog.Add($"interrupt@{frame} left={leftUnits} step={gun.ReloadStep}");
        }
        else
        {
            SetTimer(gun, frame, (long)Units(ReloadCancelLockoutSeconds), beforeStep: true);
        }

        Version++;
    }

    /// <summary>
    /// Loads the magazine from the reserve; the kept step is spent. A firearm whose one round fills the magazine takes one
    /// round from the reserve.
    /// </summary>
    private void CompleteReload(Gun gun)
    {
        if (Load(gun, Stats(gun).ClipSize - Loaded(gun).AmmoInClip) > 0)
        {
            ReloadsCompleted++;
        }

        gun.ReloadStep = NoReloadStep;
        gun.State = WeaponProtocol.IdleState;
        _reloadLog.Add($"done@{_frame}");
        Version++;
    }

    /// <summary>
    /// One load of a looping reload: up to its rounds per load into the magazine. The reload goes on with another load, or
    /// exits once the magazine is full, nothing was loaded or a press asked it to stop.
    /// </summary>
    private void LoadRounds(Gun gun, uint frame, LoopingReload looping)
    {
        int room = Stats(gun).ClipSize - Loaded(gun).AmmoInClip;
        int loaded = Load(gun, room > 0 ? Math.Clamp(looping.BaseAmount, 1, room) : 0);
        gun.ReloadStep = NoReloadStep;
        if (Loaded(gun).AmmoInClip >= Stats(gun).ClipSize || loaded == 0 || gun.WantExitReload)
        {
            gun.WantExitReload = false;
            gun.State = FirearmProtocol.ReloadExitState;
            SetTimer(gun, frame, (long)Units(looping.ExitSeconds), beforeStep: false);
            ReloadsCompleted++;
            _reloadLog.Add($"exit@{frame} loaded={loaded}");
        }
        else
        {
            gun.State = WeaponProtocol.ReloadingState;
            SetTimer(gun, frame, (long)Units(looping.LoopSeconds), beforeStep: false);
            _reloadLog.Add($"load@{frame} loaded={loaded}");
        }

        Version++;
    }

    /// <summary>
    /// Moves up to <paramref name="wanted"/> rounds from the reserve into the gun's magazine: as many as the reserve holds,
    /// or all of them for one reserve round when one round fills the magazine.
    /// </summary>
    /// <returns>The rounds loaded.</returns>
    private int Load(Gun gun, int wanted)
    {
        ContainerItem loading = Loaded(gun);
        int reserve = inventory.Reserve(loading);
        bool oneFills = Stats(gun).Firearm.OneAmmoReloadsFullClip;
        int loaded = oneFills ? (reserve > 0 ? Math.Max(0, wanted) : 0) : Math.Clamp(wanted, 0, reserve);
        return loaded > 0 && inventory.SetChamber(gun.Id, loading.AmmoInClip + loaded, consumeReserve: true, reserveTaken: oneFills ? 1 : null) ? loaded : 0;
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
            case WeaponProtocol.ReloadingState when Equipped().Any(item => item?.Id == gun.Id) && Stats(gun).Firearm.PartialReload:
                Interrupt(gun, frame, left);
                gun.ResumeReload = gun.ReloadStep != NoReloadStep;
                break;
            case var state when IsReloading(state):
                gun.ReloadStep = NoReloadStep;
                break;
            case FirearmProtocol.BoltActionState or FirearmProtocol.WaitForBoltActionState:
                // A bolt cycle with most of its time left is to be done again on the next draw.
                gun.State = gun.State == FirearmProtocol.BoltActionState && left < Units(BoltRestartSeconds)
                    ? WeaponProtocol.IdleState
                    : FirearmProtocol.WaitForBoltActionState;
                gun.ReadyAt = Math.Min(gun.ReadyAt, frame);
                return;
        }

        gun.State = WeaponProtocol.IdleState;
        gun.ReadyAt = Math.Min(gun.ReadyAt, frame);
    }

    /// <summary>The gun's time until ready at a tick, in time units: frozen while it is put away mid-reload.</summary>
    private static ulong Remaining(Gun gun, uint frame)
    {
        ulong ticks = gun.ReadyAt > frame ? (ulong)(gun.ReadyAt - frame) * PawnBlackboard.TimePerTick : 0;
        return gun.FrozenUnits ?? (ticks > gun.SlackUnits ? ticks - gun.SlackUnits : 0);
    }

    private ContainerItem Loaded(Gun gun) => Equipped().First(item => item?.Id == gun.Id)!;

    /// <summary>The values a gun in the loadout fires and reloads with.</summary>
    private FirearmStats Stats(Gun gun) => Stats(Loaded(gun));

    private FirearmStats Stats(ContainerItem gun) => inventory.Firearm(gun) ?? throw new InvalidOperationException("The equipped item is no firearm");

    /// <summary>Time units as the client reads them back in seconds (a single-precision value).</summary>
    private static double ClientSeconds(ulong units) => (float)(units * PawnBlackboard.TickSeconds / PawnBlackboard.TimePerTick);
}
