using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The barricades raiders put down: placement cap, damage and friendly fire, line blocking, and replication bunches.</summary>
public sealed class WorldBarricadesTests
{
    private const long Owner = 1;
    private const long Mate = 2;
    private const long Stranger = 3;

    private static readonly RoundShooter s_owner = new(Owner, 7, 0, default, false);
    private static readonly RoundShooter s_mate = new(Mate, 8, 0, default, false);
    private static readonly RoundShooter s_stranger = new(Stranger, 9, 0, default, false);

    [Fact]
    public void Placing_past_the_cap_removes_the_oldest_standing_barricade()
    {
        WorldBarricades barricades = Create(maxCount: 2);
        BarricadeDefinition def = BarricadeDefaults.Create();

        RaidBarricade first = barricades.Place(s_owner, def, new DeployPlacement(default, default), 1);
        RaidBarricade second = barricades.Place(s_owner, def, new DeployPlacement(new Vector3D(500, 0, 0), default), 2);
        RaidBarricade third = barricades.Place(s_owner, def, new DeployPlacement(new Vector3D(1000, 0, 0), default), 3);

        Assert.Equal(BarricadePhase.Removed, barricades.All[first.Index].Phase);
        Assert.Equal(3, barricades.All[first.Index].Since);
        Assert.True(barricades.All[first.Index].Gone);
        Assert.Equal([second.Index, third.Index], barricades.Live);
    }

    [Fact]
    public void Barricade_defaults_match_extracted_game_assets()
    {
        BarricadeDefinition def = BarricadeDefaults.Create();
        Assert.Equal(500, def.Placement.Range);
        Assert.Equal(1, def.HoldDuration);
        Assert.True(def.WalkOnPrimaryUse);
        Assert.Equal(350, def.Placement.GroundTrace);
        Assert.Equal(100, def.MinimumLedgeDistance);
        Assert.Equal(500, def.Health);
        Assert.True(def.FriendlyFire);
        Assert.Equal(5, def.FoldHoldDuration);
    }

    [Fact]
    public void Friendly_fire_is_blocked_unless_enabled_and_zero_health_breaks_the_barricade()
    {
        WorldBarricades barricades = Create();
        BarricadeDefinition def = BarricadeDefaults.Create() with { Health = 100, FriendlyFire = false };
        barricades.Place(s_owner, def, new DeployPlacement(default, default), 0);

        Assert.False(barricades.Hit(0, 50, s_owner, 1));
        Assert.False(barricades.Hit(0, 50, s_mate, 1));
        Assert.Equal(100, barricades.All[0].Health);

        Assert.True(barricades.Hit(0, 60, s_stranger, 2));
        Assert.Equal(40, barricades.All[0].Health);
        Assert.True(barricades.All[0].Stands);

        Assert.True(barricades.Hit(0, 50, s_stranger, 3));
        Assert.Equal(0, barricades.All[0].Health);
        Assert.Equal(BarricadePhase.Broken, barricades.All[0].Phase);
        Assert.Equal(3, barricades.All[0].Since);
        Assert.Empty(barricades.Live);
        Assert.False(barricades.Hit(0, 10, s_stranger, 4));
    }

    [Fact]
    public void Standing_barricade_blocks_lines_through_its_oriented_box_until_broken_or_removed()
    {
        WorldBarricades barricades = Create();
        BarricadeDefinition def = BarricadeDefaults.Create(); // 40 thick (X), 240 wide (Y), 120 tall (Z)
        barricades.Place(s_owner, def, new DeployPlacement(default, new Rotator(0, 0, 0)), 0);

        Assert.Equal(0, barricades.BlocksLine(new Vector3D(-200, 0, 60), new Vector3D(200, 0, 60)));
        Assert.Null(barricades.BlocksLine(new Vector3D(-200, 0, 150), new Vector3D(200, 0, 150))); // over top
        Assert.Null(barricades.BlocksLine(new Vector3D(-200, 200, 60), new Vector3D(200, 200, 60))); // past side

        barricades.Hit(0, def.Health, s_stranger, 1);
        Assert.Null(barricades.BlocksLine(new Vector3D(-200, 0, 60), new Vector3D(200, 0, 60)));
    }

    [Fact]
    public void Barricade_bunches_round_trip_ids_and_serialize_export_open_component_and_end_bunches()
    {
        ScriptedPlayer session = new();
        BarricadeDefinition def = BarricadeDefaults.Create();
        BarricadeBunches bunches = new(session.Raid.State.Replication, session.Raid.State, [def]);
        WorldBarricades barricades = Create();
        RaidBarricade placed = barricades.Place(s_owner, def, new DeployPlacement(new Vector3D(10, 20, 30), new Rotator(0, 90, 0)), 1);

        ulong actorGuid = BarricadeBunches.Guid(placed.Index);
        Assert.Equal(placed.Index, BarricadeBunches.IndexOf(actorGuid));
        Assert.Null(BarricadeBunches.IndexOf(MineBunches.Guid(0)));

        ulong archetype = bunches.Archetype(placed);
        (_, IReadOnlyList<ulong> exportRoots) = ObjectExports.Read(new BitReader(bunches.ExportBunch(archetype).Payload, bunches.ExportBunch(archetype).PayloadBits));
        Assert.Equal([archetype], exportRoots);

        ChannelBunch open = bunches.OpenBunch(placed, 100, 1, named: false);
        Assert.True(open.Opened);
        Assert.True(open.PayloadBits > 0);

        ChannelBunch components = BarricadeBunches.ComponentExportBunch(placed.Index);
        (_, IReadOnlyList<ulong> componentRoots) = ObjectExports.Read(new BitReader(components.Payload, components.PayloadBits));
        Assert.Equal([actorGuid + 2], componentRoots);

        barricades.Hit(placed.Index, def.Health, s_stranger, 2);
        ChannelBunch end = bunches.EndBunch(barricades.All[placed.Index], 100);
        Assert.True(end.PayloadBits > 0);
    }

    private static WorldBarricades Create(int maxCount = 10) => new(
        maxCount,
        (owner, other) => owner == other || (owner is Owner or Mate && other is Owner or Mate));
}
