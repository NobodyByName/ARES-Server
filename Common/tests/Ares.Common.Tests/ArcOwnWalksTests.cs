using Ares.Common.Game.Content;
using Ares.Common.Testing;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Tests;

/// <summary>Walks of ARES's own training in the content folder and in the folders of changes.</summary>
public sealed class ArcOwnWalksTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-walks-" + Guid.NewGuid().ToString("N"));

    private string Mine => Path.Combine(_directory, "mine");

    private string Shared => Path.Combine(_directory, "shared");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_last_layer_that_has_a_walk_gives_both_of_its_files()
    {
        _ = OwnWalkFiles.Write(Shared, ArcWalkUse.Walk, 1);
        _ = OwnWalkFiles.Write(Shared, ArcWalkUse.Run, 2, """{"pointLayers": [4], "layers": [8], "mostSpeed": 900, "pace": 800}""");
        ArcOwnWalk mine = OwnWalkFiles.Write(Mine, ArcWalkUse.Walk, 3, """{"pointLayers": [4], "layers": [16]}""");
        File.WriteAllText(Path.Combine(Mine, ArcOwnWalks.Folder, "notes.txt"), "Nobody reads this.");
        ContentLayers layers = Layers();

        ArcOwnWalk[] walks = [.. layers.Load().OwnWalks[Arcs.Leaper].OrderBy(walk => walk.Use)];

        Assert.Equal([ArcWalkUse.Walk, ArcWalkUse.Run], walks.Select(walk => walk.Use));
        Assert.Equal([16], walks[0].Lesson.Layers);
        Assert.Equal(File.ReadAllBytes(mine.WeightsFile), File.ReadAllBytes(walks[0].WeightsFile));
        Assert.Equal((400, 800), (walks[0].Lesson.Fastest, walks[1].Lesson.Fastest));
        Assert.Contains(new ContentLayerFile("mine", "walks/leaper/walk.json", 1), layers.Files);
        Assert.Empty(ShippedContent.Value.OwnWalks[Arcs.Bastion]);
    }

    [Fact]
    public void A_walk_that_is_not_where_it_belongs_or_lacks_a_file_is_refused()
    {
        ArcOwnWalk walk = OwnWalkFiles.Write(Mine, ArcWalkUse.Walk);
        string other = Path.Combine(Path.GetDirectoryName(walk.WeightsFile)!, "gallop.weights");

        File.Copy(walk.WeightsFile, other);
        Refused("gallop.weights", "lost-leg");
        File.Delete(other);

        File.Delete(walk.WeightsFile);
        Refused("walk.json", "walk.weights");
    }

    [Theory]
    [InlineData("""{"pointLayers": [4], "layers": [8], "arc": "Bastion"}""", "for the Bastion")]
    [InlineData("""{"pointLayers": [4], "layers": [8], "stiffness": -1}""", "out of range")]
    [InlineData("""{"pointLayers": [4], "layers": [8], "weights": "state.pt"}""", "weights")]
    [InlineData("""{"pointLayers": [4], "layers": [9]}""", "weights of 4 bytes")]
    [InlineData("""{"pointLayers": [4], """, "no lesson")]
    public void A_walk_with_a_lesson_that_does_not_fit_is_refused(string lesson, string problem)
    {
        ArcOwnWalk walk = OwnWalkFiles.Write(Mine, ArcWalkUse.Walk);
        File.WriteAllText(Path.ChangeExtension(walk.WeightsFile, ".json"), lesson);

        Refused("walks/leaper/walk.json", problem);
    }

    [Fact]
    public void Weights_that_are_no_numbers_are_refused()
    {
        _ = OwnWalkFiles.Write(Mine, ArcWalkUse.Walk, float.NaN);

        Refused("walks/leaper/walk.json", "no number");
    }

    [Fact]
    public void Only_an_ARC_on_legs_has_walks()
    {
        _ = OwnWalkFiles.Write(Mine, ArcWalkUse.Walk, arc: Arcs.Wasp);

        Refused("walks/wasp/walk.json", "legs");
    }

    [Fact]
    public void The_walk_for_rough_ground_has_to_go_with_the_one_for_even_ground()
    {
        _ = OwnWalkFiles.Write(Mine, ArcWalkUse.Walk);
        _ = OwnWalkFiles.Write(Mine, ArcWalkUse.Rough, lesson: """{"pointLayers": [8], "layers": [16, 8], "points": 32, "rays": 16, "missing": -1}""");
        Assert.Equal(2, Layers().Load().OwnWalks[Arcs.Leaper].Count());

        _ = OwnWalkFiles.Write(Mine, ArcWalkUse.Rough, lesson: """{"pointLayers": [4], "layers": [8], "points": 32, "rays": 8}""");
        Refused("walks/leaper/rough.json", "walks/leaper/walk.json");
    }

    // The message names the folder of changes, the file and the problem.
    private void Refused(string file, string problem)
    {
        string message = Assert.Throws<AresContentException>(() => Layers().Load()).Message;
        Assert.StartsWith("mine: ", message, StringComparison.Ordinal);
        Assert.Contains(file.Replace('/', Path.DirectorySeparatorChar), message.Replace('/', Path.DirectorySeparatorChar), StringComparison.Ordinal);
        Assert.Contains(problem.Replace('/', Path.DirectorySeparatorChar), message.Replace('/', Path.DirectorySeparatorChar), StringComparison.Ordinal);
    }

    private ContentLayers Layers() => new(ShippedContent.Directory, [new ContentLayer("shared", Shared), new ContentLayer("mine", Mine)], Path.Combine(_directory, "merged"));
}
