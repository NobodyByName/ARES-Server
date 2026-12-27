using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

public sealed class PartialReloadsTests
{
    private static FirearmDefinition Firearm(
        double partialSeconds,
        double animationScale = 1.0,
        bool partialReload = true,
        IReadOnlyList<PartialReloadStep>? steps = null) =>
        new(
            ItemClass: "SyntheticRifle",
            ClipSize: 10,
            FireRate: 120,
            BaseReloadSeconds: 2.0,
            ZoomSeconds: 0.2,
            ZoomRetriggerSeconds: 0.0,
            PartialReloadSeconds: partialSeconds,
            ReloadGraceSeconds: 0.1,
            AutoReloadDelaySeconds: 0.2,
            InputBufferSeconds: 0.1,
            PartialReload: partialReload,
            PartialReloadSteps: steps ?? [new PartialReloadStep(0.1, 1.0, true, 1.0)],
            PartialReloadAnimationScale: animationScale,
            ModSlots: [],
            Damage: new FirearmDamage(10, 1.0, 1.0, 1.0, 1.0, false, [], []),
            AmmoType: null,
            ScriptClass: "SyntheticRifle",
            FiringMode: FiringMode.Single,
            BurstSize: 0,
            ProjectilesPerShot: 1,
            CooldownSeconds: 0.0,
            OneAmmoReloadsFullClip: false,
            LoopingReload: null,
            BurnRate: 0.0,
            BlocksSprint: false,
            Mechanism: null,
            Projectile: null,
            AiLoudness: "",
            BaseQuality: 0,
            Qualities: [],
            Upgrades: [],
            Spread: SpreadProfile.Default,
            Recoil: RecoilProfile.Default);

    [Theory]
    [InlineData(0.0, 2.0)]
    [InlineData(-1.0, 2.0)]
    [InlineData(0.0, -1.0)]
    [InlineData(2.0, 0.0)]
    [InlineData(2.0, -1.0)]
    public void Non_positive_timeline_or_reload_duration_falls_back_to_full_reload(double partialSeconds, double fullSeconds)
    {
        FirearmDefinition firearm = Firearm(partialSeconds);
        Assert.Equal(-1, PartialReloads.Step(firearm, fullSeconds, leftSeconds: 0.5));
        Assert.Equal(fullSeconds, PartialReloads.ResumeSeconds(firearm, fullSeconds, step: 0));
    }

    [Fact]
    public void Compresses_and_extends_partial_reload_timeline()
    {
        FirearmDefinition firearm = Firearm(
            partialSeconds: 2.0,
            animationScale: 1.0,
            steps:
            [
                new PartialReloadStep(0.1, 0.5, false, 0.0),
                new PartialReloadStep(0.2, 1.5, true, 1.0),
            ]);

        // Extended: full = 3.0s -> extra = 1.0s on step 1 -> step points at 0.5s and 2.5s.
        Assert.Equal(-1, PartialReloads.Step(firearm, fullSeconds: 3.0, leftSeconds: 2.6));
        Assert.Equal(0, PartialReloads.Step(firearm, fullSeconds: 3.0, leftSeconds: 2.0));
        Assert.Equal(1, PartialReloads.Step(firearm, fullSeconds: 3.0, leftSeconds: 0.4));
        Assert.Equal(0.7, PartialReloads.ResumeSeconds(firearm, fullSeconds: 3.0, step: 1), precision: 9);

        // Compressed: full = 1.0s -> scale = 0.5 -> step points at 0.25s and 0.75s.
        Assert.Equal(-1, PartialReloads.Step(firearm, fullSeconds: 1.0, leftSeconds: 0.8));
        Assert.Equal(0, PartialReloads.Step(firearm, fullSeconds: 1.0, leftSeconds: 0.5));
        Assert.Equal(1, PartialReloads.Step(firearm, fullSeconds: 1.0, leftSeconds: 0.1));
        Assert.Equal(0.45, PartialReloads.ResumeSeconds(firearm, fullSeconds: 1.0, step: 1), precision: 9);
    }

    [Fact]
    public void Out_of_range_step_returns_full_reload_duration()
    {
        FirearmDefinition firearm = Firearm(partialSeconds: 2.0);
        Assert.Equal(2.5, PartialReloads.ResumeSeconds(firearm, fullSeconds: 2.5, step: -1));
        Assert.Equal(2.5, PartialReloads.ResumeSeconds(firearm, fullSeconds: 2.5, step: 1));
    }
}
