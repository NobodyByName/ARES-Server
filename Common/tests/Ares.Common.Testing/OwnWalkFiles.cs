using System.Runtime.InteropServices;
using Ares.Common.Game.Content;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Testing;

/// <summary>Writes walks as ARES's own training does, whose networks always decide the same.</summary>
public static class OwnWalkFiles
{
    /// <summary>A lesson with a small network.</summary>
    public const string Lesson = """{"pointLayers": [4], "layers": [8], "points": 32, "rays": 16}""";

    /// <summary>Writes both files of a walk.</summary>
    /// <param name="content">The content folder, or one with changes to it.</param>
    /// <param name="use">What the walk is for.</param>
    /// <param name="decides">What every joint is always told, before it is cut.</param>
    /// <param name="lesson">The lesson, for an ARC on four legs.</param>
    /// <param name="arc">The ARC whose walk it is to be; the Leaper by default.</param>
    /// <returns>The walk.</returns>
    public static ArcOwnWalk Write(string content, ArcWalkUse use, float decides = 0, string lesson = Lesson, ArcClass? arc = null)
    {
        arc ??= Arcs.Leaper;
        string file = Path.Combine(content, ArcOwnWalks.Folder, arc.Name, $"{ArcOwnWalks.NameOf(use)}.json");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, lesson);
        ArcWalkLesson read = ArcWalkLesson.Parse(lesson);
        ArcTrainedWalk walk = read.Walk(arc, 4, ArcTrainedGait.Walk);

        // Every weight is 0, so the numbers the last layer adds are what comes out.
        float[] weights = new float[walk.WeightCount()];
        weights.AsSpan(weights.Length - walk.Actions).Fill(decides);
        string numbers = Path.ChangeExtension(file, ArcWalkLesson.WeightsExtension);
        File.WriteAllBytes(numbers, [.. MemoryMarshal.AsBytes(weights.AsSpan())]);
        return new ArcOwnWalk(arc, use, read, numbers);
    }
}
