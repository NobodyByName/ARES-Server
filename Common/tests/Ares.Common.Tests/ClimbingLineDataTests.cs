using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary>The ladder and zipline rows of the map tables.</summary>
public sealed class ClimbingLineDataTests
{
    private static readonly LadderPlacement s_upright = new("/Game/Synthetic/Cell", "Ladder_1", 396, new Vector3D(1, 2, 3), -420);

    [Fact]
    public void Only_a_ladder_that_leans_or_names_its_own_logic_class_stores_so()
    {
        LadderPlacement special = s_upright with { Pitch = 1.5, Roll = -2, Logic = new ArchetypeClass("/Game/Synthetic/BP_Logic.BP_Logic_C", "/Game/Synthetic/BP_Logic.Default__BP_Logic_C") };

        string plain = JsonSerializer.Serialize(s_upright, GameDataJsonContext.Default.LadderPlacement);
        string json = JsonSerializer.Serialize(special, GameDataJsonContext.Default.LadderPlacement);

        using JsonDocument document = JsonDocument.Parse(plain);
        Assert.Equal(["cell", "actor", "splineTop", "location", "yaw"], document.RootElement.EnumerateObject().Select(member => member.Name));
        Assert.Equal(s_upright, JsonSerializer.Deserialize(plain, GameDataJsonContext.Default.LadderPlacement));
        Assert.Equal(special, JsonSerializer.Deserialize(json, GameDataJsonContext.Default.LadderPlacement));
        Assert.Equal(new Rotator(1.5, -420, -2), special.Rotation);
    }

    [Fact]
    public void Every_ladder_and_zipline_of_every_map_is_in_a_level_clients_load_and_has_usable_values()
    {
        Assert.All(RealGameData.Require().Maps, map =>
        {
            HashSet<string> levels = [map.MapPackage, .. map.StreamingCells];
            Assert.All(map.Ladders, ladder =>
            {
                Assert.Contains(ladder.Cell, levels);
                Assert.True(LadderParameters.TopExitHeight(LadderLogic.LadderHeight(ladder.SplineTop, LadderLogic.CycleHeight, LadderLogic.EndInteractionDistance)) > 0, ladder.Actor);
                Assert.InRange(Math.Abs(ladder.Pitch) + Math.Abs(ladder.Roll), 0, 45);
                Assert.NotEqual(map.LadderLogic, ladder.Logic);
            });
            Assert.All(map.ZiplineLines, line =>
            {
                Assert.Contains(line.Cell, levels);
                Assert.NotEqual(default, line.EndAttachPosition);
            });
            Assert.All(map.ZiplineLaunchers, launcher => Assert.Contains(launcher.Cell, levels));
        });
    }
}
