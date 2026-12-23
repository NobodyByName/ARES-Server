using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>A raid from its start to the ways out, on every extracted map.</summary>
public sealed class MapRaidTests
{
    // Longer than any extraction point takes from the call until it has left.
    private const double LongestExtraction = 300;

    // Farthest a player start stands above the ground, in centimetres.
    private const double GreatestStartHeight = 300;

    /// <summary>The extracted maps; one empty name, which every test skips, without real game data.</summary>
    public static TheoryData<string> Maps => RealGameData.IsConfigured ? [.. RealGameData.Data.Maps.Select(map => map.WorldName)] : [""];

    [Theory]
    [MemberData(nameof(Maps))]
    public void A_player_starts_on_the_ground_inside_the_playable_area(string name)
    {
        RaidGameData data = Load(name);
        MapCollision collision = MapCollisionLoader.Load(RealGameData.Directory, name, out string? problem) ?? throw new InvalidOperationException(problem);

        // The raid's own world: many starts stand in tunnels of a data layer.
        CollisionWorld world = new ScriptedPlayer(gameData: data, collision: collision).Raid.Collision!;
        PlayableAreaPlacement area = Assert.Single(data.Map.PlayableAreas);
        IReadOnlyList<PlayerStart> starts = Spawns.Eligible(data.Map, data.Map.Rounds[0]);

        Assert.True(starts.Count >= 5, $"{starts.Count} player starts");
        List<string> outside = [];
        List<string> floating = [];
        foreach (PlayerStart start in starts)
        {
            for (int slot = 0; slot < start.SpawnPoints.Count; slot++)
            {
                Vector3D location = Spawns.Place(start, slot).Location;
                if (!Encloses(area.Points, location))
                {
                    outside.Add($"{start.Actor}/{slot}");
                }

                if (world.GroundHeight(location.X, location.Y, location.Z, GreatestStartHeight, PlacementFlags.BlocksPawn) is null)
                {
                    floating.Add($"{start.Actor}/{slot}");
                }
            }
        }

        Assert.True(outside.Count == 0, $"Outside the playable area: {string.Join(", ", outside)}");
        Assert.True(floating.Count == 0, $"Without ground: {string.Join(", ", floating)}");
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void Raids_draw_among_the_weathers_of_their_map_by_weight(string name)
    {
        RaidGameData data = Load(name);
        Assert.NotEmpty(data.Map.RaidLightings);

        double weights = data.Map.RaidLightings.Sum(row => row.Weight);
        double before = 0;
        foreach (LightingScenario weather in data.Map.RaidLightings)
        {
            // A draw just inside each end of the weather's share of the weights.
            foreach (double share in (double[])[before + (0.01 * weather.Weight), before + (0.99 * weather.Weight)])
            {
                RaidWorlds worlds = new(data, () => 0, random: () => (int)(int.MaxValue * share / weights));
                worlds.Prepare(Guid.NewGuid().ToString(), [1]);
                Assert.Equal(weather.Tag, worlds.Current!.Lighting);
            }

            before += weather.Weight;
        }
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void The_client_gets_every_way_out_once_its_levels_are_visible(string name)
    {
        ScriptedPlayer session = Playing(name);
        MapData map = session.Raid.GameData.Map;

        Assert.NotEmpty(map.ExtractionPoints);
        Assert.Equal(map.ExtractionPoints.Length, session.Channels.ExtractionPointsReady);
        Assert.Equal(map.Hatches.Length, session.Channels.HatchesReady);
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void Every_extraction_point_takes_the_player_who_calls_it_out(string name)
    {
        RaidGameData data = Load(name);
        for (int index = 0; index < data.Map.ExtractionPoints.Length; index++)
        {
            int number = index;
            ScriptedPlayer session = Playing(name, raid => Inside(raid.Extraction.Points[number]));
            ExtractionPoint point = session.Raid.Extraction.Points[index];
            int button = point.Model.Buttons.ToList().FindIndex(candidate => candidate.Role == ExtractionButtonRole.Summon);
            Assert.Equal([session.Principal.UserId], session.Raid.PlayersInside(index));
            Assert.NotNull(session.Raid.ExtractionStates.Call(index, button, session.Principal.UserId, session.Raid.WorldSeconds(session.Raid.Clock())));

            double called = session.Raid.Clock();
            for (double at = called; at < called + LongestExtraction && !session.Member.Departed; at += 0.5)
            {
                session.Service(at);
            }

            Assert.True(session.Member.Departed, $"{point.Name} never left: {session.Raid.ExtractionStates.Get(index)}");
            Assert.StartsWith($"{index}@", session.Channels.Departure, StringComparison.Ordinal);
        }
    }

    // A player of a raid on the map who has every level with a way out, standing where they spawned or at a given place.
    private static ScriptedPlayer Playing(string name, Func<RaidWorld, Vector3D>? position = null)
    {
        ScriptedPlayer session = new(gameData: Load(name));
        MapData map = session.Raid.GameData.Map;
        session.Possess();
        string[] levels = [.. map.ExtractionPoints.Select(point => point.Cell).Concat(map.Hatches.Select(hatch => hatch.Cell).OfType<string>()).Distinct()];
        session.ReportVisible([.. levels.Where(level => level != map.MapPackage && level != session.Door.Cell).Select(level => (level, true, false))]);
        for (double at = 100; at < 125; at += 0.5)
        {
            session.Service(at);
        }

        session.Settle(30, 125, position?.Invoke(session.Raid));
        return session;
    }

    private static Vector3D Inside(ExtractionPoint point)
    {
        Vector3D offset = point.Placement.Rotation.Rotate(point.Model.ZoneLocation);
        return new Vector3D(point.Placement.Location.X + offset.X, point.Placement.Location.Y + offset.Y, point.Placement.Location.Z + offset.Z);
    }

    // Whether a location is inside an outline seen from above: a line from it crosses the outline an odd number of times.
    private static bool Encloses(IReadOnlyList<Vector3D> outline, Vector3D location)
    {
        bool inside = false;
        for (int index = 0; index < outline.Count; index++)
        {
            Vector3D from = outline[index];
            Vector3D to = outline[(index + 1) % outline.Count];
            if ((from.Y > location.Y) != (to.Y > location.Y)
                && location.X < from.X + ((to.X - from.X) * (location.Y - from.Y) / (to.Y - from.Y)))
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private static RaidGameData Load(string name)
    {
        GameDataSet data = RealGameData.Require();
        return new RaidGameData(data, data.Map(name), ShippedContent.Value);
    }
}
