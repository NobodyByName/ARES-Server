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
            HashSet<string> levels = [map.MapPackage, .. map.StreamingCells, .. map.PlacedLevels.Keys, .. map.LevelChoices.SelectMany(choice => choice.Levels).Select(level => level.Package)];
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

    [Fact]
    public void Every_launcher_is_held_to_shoot_its_line_from_above_it_to_its_anchor()
    {
        ActivatableZiplinePlacement[] launchers = [.. RealGameData.Require().Maps.SelectMany(map => map.ZiplineLaunchers)];
        Assert.NotEmpty(launchers);
        Assert.All(launchers, launcher =>
        {
            Assert.Equal((StandardInteractionType.Hold, 3.0, 0.5), (launcher.Activation.Type, launcher.Activation.HoldSeconds, launcher.Activation.AlignmentSeconds));
            Assert.InRange(launcher.LineStart.Z - launcher.Location.Z, 250, 330);
            Assert.InRange(launcher.Interaction.Z - launcher.Location.Z, 120, 180);
            Vector3D turned = launcher.Rotation.Rotate(launcher.AnchorLocation);
            Vector3D anchor = new(launcher.Location.X + turned.X, launcher.Location.Y + turned.Y, launcher.Location.Z + turned.Z);
            Assert.InRange(Math.Abs(launcher.LineEnd.X - anchor.X) + Math.Abs(launcher.LineEnd.Y - anchor.Y) + Math.Abs(launcher.LineEnd.Z - anchor.Z), 0, 500);
        });
    }
}
