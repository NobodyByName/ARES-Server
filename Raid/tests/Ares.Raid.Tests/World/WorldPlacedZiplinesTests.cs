using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Player-placed ziplines: span validation, cap eviction, ride line reuse, and replication bunches.</summary>
public sealed class WorldPlacedZiplinesTests
{
    private static readonly RoundShooter s_owner = new(1, 7, 0, default, false);

    [Fact]
    public void Span_length_must_be_within_definition_bounds()
    {
        WorldPlacedZiplines lines = new(maxCount: 10);
        DeployableZiplineDefinition def = DeployableZiplineDefaults.Create();

        Assert.Null(lines.TryPlace(s_owner, def, default, new Vector3D(50, 0, 0), 0)); // too short
        Assert.Null(lines.TryPlace(s_owner, def, default, new Vector3D(400, 0, 0), 0)); // below 500 min
        Assert.Null(lines.TryPlace(s_owner, def, default, new Vector3D(def.MaxLength + 100, 0, 0), 0)); // too long
        Assert.Empty(lines.All);

        Assert.Equal(500, def.MinLength);
        Assert.Equal(6000, def.MaxLength);
        Assert.Equal(6000, def.Placement.Range);
        Assert.Equal(3, def.ChargeTimerDuration);

        RaidPlacedZipline? placed = lines.TryPlace(s_owner, def, default, new Vector3D(1000, 0, 0), 1);
        Assert.NotNull(placed);
        Assert.Equal(1000, placed.Length, precision: 6);
        Assert.Equal(0, placed.Rotation.Yaw, precision: 6);
        Assert.True(placed.Stands);

        ZiplineLine ride = placed.ToRideLine();
        Assert.Equal(ZiplineClasses.LaunchedThresholdHome, ride.ForcedTravelDirectionThresholdHome);
        Assert.Equal(1000, ride.Length, precision: 6);
    }

    [Fact]
    public void Placing_past_the_cap_removes_the_oldest_and_explicit_removal_updates_live_set()
    {
        WorldPlacedZiplines lines = new(maxCount: 2);
        DeployableZiplineDefinition def = DeployableZiplineDefaults.Create();

        RaidPlacedZipline first = lines.TryPlace(s_owner, def, default, new Vector3D(500, 0, 0), 1)!;
        RaidPlacedZipline second = lines.TryPlace(s_owner, def, default, new Vector3D(600, 0, 0), 2)!;
        RaidPlacedZipline third = lines.TryPlace(s_owner, def, default, new Vector3D(700, 0, 0), 3)!;

        Assert.Equal(PlacedZiplinePhase.Removed, lines.All[first.Index].Phase);
        Assert.Equal(3, lines.All[first.Index].Since);
        Assert.Equal([second.Index, third.Index], lines.Live);

        Assert.True(lines.Remove(second.Index, 4));
        Assert.False(lines.Remove(second.Index, 5));
        Assert.Equal([third.Index], lines.Live);
    }

    [Fact]
    public void Placed_zipline_bunches_round_trip_ids_and_serialize_export_open_components_and_interaction()
    {
        ScriptedPlayer session = new();
        DeployableZiplineDefinition def = DeployableZiplineDefaults.Create();
        PlacedZiplineBunches bunches = new(session.Raid.State.Replication, [def]);
        WorldPlacedZiplines lines = new(maxCount: 10);
        RaidPlacedZipline line = lines.TryPlace(s_owner, def, new Vector3D(0, 0, 100), new Vector3D(1000, 0, 300), 1)!;

        ulong actorGuid = PlacedZiplineBunches.Guid(line.Index);
        ulong interactGuid = PlacedZiplineBunches.AttachInteraction(line.Index);
        Assert.Equal(line.Index, PlacedZiplineBunches.IndexOf(actorGuid, interaction: false));
        Assert.Equal(line.Index, PlacedZiplineBunches.IndexOf(interactGuid, interaction: true));
        Assert.Null(PlacedZiplineBunches.IndexOf(BarricadeBunches.Guid(0), interaction: false));
        Assert.Null(PlacedZiplineBunches.IndexOf(MineBunches.Guid(0), interaction: false));

        ulong archetype = bunches.Archetype(line);
        (_, IReadOnlyList<ulong> exportRoots) = ObjectExports.Read(new BitReader(bunches.ExportBunch(archetype).Payload, bunches.ExportBunch(archetype).PayloadBits));
        Assert.Equal([archetype], exportRoots);

        ChannelBunch open = bunches.OpenBunch(line, 120, 1);
        Assert.True(open.Opened);
        Assert.True(open.PayloadBits > 0);

        ChannelBunch components = PlacedZiplineBunches.ComponentExportBunch(line.Index);
        (_, IReadOnlyList<ulong> componentRoots) = ObjectExports.Read(new BitReader(components.Payload, components.PayloadBits));
        Assert.Equal([interactGuid, actorGuid + 4, actorGuid + 6], componentRoots);

        ChannelBunch interaction = bunches.InteractionBunch(line, 120);
        Assert.True(interaction.PayloadBits > 0);
    }
}
