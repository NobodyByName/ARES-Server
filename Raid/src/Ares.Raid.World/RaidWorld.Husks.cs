using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The wrecks of ARCs: those the map places, those its spawners bring, crashed Couriers and Probes among them, and the Probes that land.</content>
public sealed partial class RaidWorld
{
    // Keep what the probes draw for the ARCs they call apart from the extractors'.
    private const int CrashedProbeSalt = 0x1000;
    private const int LandedProbeSalt = 0x2000;

    /// <summary>The wrecks of ARCs raiders can search, or null in a raid without any. Used on the game loop only.</summary>
    public HuskStates? Husks { get; }

    /// <summary>How clients get the wrecks, or null on a map without any.</summary>
    public HuskCatalog? HuskCatalog { get; }

    /// <summary>The Couriers, Probes, Rocketeers and Wasps that spawners put on the map, or null in a raid without any. Used on the game loop only.</summary>
    public CrashedArcs? CrashedArcs { get; }

    /// <summary>How clients get those, or null in a raid without any.</summary>
    public CrashedArcCatalog? CrashedArcCatalog { get; }

    /// <summary>The ARC Probes that land during the raid, or null in a raid without any. Used on the game loop only.</summary>
    public LandedProbes? LandedProbes { get; }

    /// <summary>How clients get those, or null in a raid without any.</summary>
    public LandedProbeCatalog? LandedProbeCatalog { get; }

    private readonly Dictionary<int, double> _unlockedWrecks = [];
    private readonly List<(int Wreck, Vector3D Place, HuskShock Shock, double Start, bool Opened)> _discharges = [];

    /// <summary>Starts a wreck once, even if the opener leaves before the loot appears.</summary>
    /// <param name="wreck">Spawned wreck index.</param>
    /// <param name="at">End of the hold on the raid clock.</param>
    /// <returns>When the loot becomes available on the same clock.</returns>
    internal double UnlockWreck(int wreck, double at)
    {
        if (_unlockedWrecks.TryGetValue(wreck, out double opens))
        {
            return opens;
        }

        DynamicLootPlacement place = CrashedArcs!.Place(wreck);
        HuskShock shock = GameData.Data.CrashedArcs[place.Class].Shock!;
        _discharges.Add((wreck, place.Location, shock, WorldSeconds(at), false));
        _unlockedWrecks.Add(wreck, at + shock.Opens);
        return at + shock.Opens;
    }

    private void AdvanceDischarges(double world)
    {
        for (int i = _discharges.Count - 1; i >= 0; i--)
        {
            (int wreck, Vector3D place, HuskShock shock, double start, bool opened) = _discharges[i];
            double elapsed = world - start;
            if (elapsed >= shock.Opens && !opened)
            {
                int count = CrashedArcs!.States.Model(wreck).Containers.Length;
                for (int container = 0; container < count; container++)
                {
                    CrashedArcs.States.OpenUnlocked(wreck, container, world);
                }

                _discharges[i] = (wreck, place, shock, start, true);
            }

            if (elapsed >= shock.Opens && elapsed <= shock.Ends && Arcs.Around(place, shock.Radius, throughWalls: false) is { } stun)
            {
                Stun(stun, world, shock.Stun);
            }

            if (elapsed < shock.Pushes)
            {
                continue;
            }

            if (Arcs.Around(place, shock.Radius, throughWalls: false) is { } push)
            {
                Shove(push, new BlastPush(shock.Radius, [new BlastPushStep(double.PositiveInfinity, shock.Force)]));
            }

            _discharges.RemoveAt(i);
        }
    }

    // Moves the wrecks on that came down before the raid or come down during it. A probe someone breaches is loud, and may call ARCs.
    private void AdvanceFallenArcs(double now, double world)
    {
        if (CrashedArcs is not null)
        {
            CrashedArcs.Advance(world);
            AdvanceDischarges(world);
            Raise("crashed probe", CrashedArcs.Alarms, CrashedProbeSalt, now);
        }

        if (LandedProbes is null)
        {
            return;
        }

        LandedProbes.Advance(world, Timer.Elapsed(now));
        Raise("landed probe", LandedProbes.Alarms, LandedProbeSalt, now);
    }

    private void Raise(string sender, ProbeAlarms alarms, int salt, double now)
    {
        while (alarms.TryTakeNoise(out Vector3D place))
        {
            if (GameData.ArcProbes.Noise)
            {
                Arcs.HearWorldNoise(ArcWorldNoise.DoorBreach, place, now);
            }
        }

        while (alarms.TryTakeCall(out ProbeCall call))
        {
            // They arrive beside the probe, not on it.
            int seed = unchecked((((Seed * 397) ^ (salt + call.Wreck)) * 397) ^ call.Number);
            Random random = new(seed);
            (double sin, double cos) = Math.SinCos(random.NextDouble() * 2 * Math.PI);
            double away = GameData.ArcProbes.MinWaveDistance + (random.NextDouble() * (GameData.ArcProbes.MaxWaveDistance - GameData.ArcProbes.MinWaveDistance));
            ProbeAlarm alarm = call.Alarm;
            SendArcs($"{sender} {call.Wreck}", GameData.ArcProbes.Waves, alarm.EnemyTable, alarm.Waves, alarm.WaveSeconds,
                new Vector3D(call.Location.X + (cos * away), call.Location.Y + (sin * away), call.Location.Z + ArrivalClearance), call.Player, now, seed);
        }
    }
}
