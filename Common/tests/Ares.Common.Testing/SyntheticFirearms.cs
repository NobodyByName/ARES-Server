using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Testing;

/// <summary>Firearm classes for tests that need one without the game data.</summary>
public static class SyntheticFirearms
{
    /// <summary>
    /// A firearm with the Ferro's damage: 40, x1.2 up to 5 m, x1.001 from 15 m to 180 m, x0.6 at 200 m, one and a half
    /// times through armor, double on a critical bone. It loads one round, fires 50 a minute and reloads in 2.5 s.
    /// </summary>
    public static FirearmDefinition Ferro { get; } = new(
        ItemClass: "/Game/Items/BP_Item_Ferro.BP_Item_Ferro_C",
        ClipSize: 1,
        FireRate: 50,
        BaseReloadSeconds: 2.5,
        ZoomSeconds: 1,
        ZoomRetriggerSeconds: 0,
        PartialReloadSeconds: 1.5,
        ReloadGraceSeconds: 0.2,
        AutoReloadDelaySeconds: 0,
        InputBufferSeconds: WeaponItemDefaults.InputBufferSeconds,
        PartialReload: false,
        PartialReloadSteps: [],
        PartialReloadAnimationScale: 1,
        ModSlots: [],
        Damage: new FirearmDamage(40, 2, 1.5, 1, 1, SparesHealthWhileShielded: false,
        [
            new FloatCurveKey(0, 1.2f, CurveInterpolation.Linear, 0, 0),
            new FloatCurveKey(500, 1.2f, CurveInterpolation.Linear, 0, 0),
            new FloatCurveKey(1500, 1.001f, CurveInterpolation.Linear, 0, 0),
            new FloatCurveKey(18000, 1.001f, CurveInterpolation.Linear, 0, 0),
            new FloatCurveKey(20000, 0.6f, CurveInterpolation.Linear, 0, 0),
        ], []),
        AmmoType: "DA_Item_HeavyAmmo",
        ScriptClass: FirearmNodes.FirearmScriptClass,
        FiringMode: FiringMode.Single,
        BurstSize: 1,
        ProjectilesPerShot: 1,
        CooldownSeconds: 0,
        OneAmmoReloadsFullClip: false,
        LoopingReload: null,
        BurnRate: WeaponItemDefaults.BurnRate,
        BlocksSprint: true,
        Mechanism: null,
        Projectile: null,
        AiLoudness: WeaponItemDefaults.AiLoudness,
        BaseQuality: 0,
        Qualities: [],
        Upgrades: [],
        Spread: SpreadProfile.Default,
        Recoil: RecoilProfile.Default);
}
