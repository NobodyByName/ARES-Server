using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>What an ARC uses a walk of its own for.</summary>
public enum ArcWalkUse
{
    /// <summary>For walking over fairly even ground, and for what it has no other walk for.</summary>
    Walk = 0,

    /// <summary>For walking, standing and turning on rough ground.</summary>
    Rough = 1,

    /// <summary>For anything faster than its walk.</summary>
    Run = 2,

    /// <summary>For standing and turning on the spot.</summary>
    Stand = 3,

    /// <summary>For everything once it lost a leg or a part of one.</summary>
    LostLeg = 4,
}

/// <summary>A walk an ARC learned with ARES's own training.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Use">What it is for.</param>
/// <param name="Lesson">What was fixed while it was learned.</param>
/// <param name="WeightsFile">The file with the numbers of its network.</param>
public sealed record ArcOwnWalk(ArcClass Arc, ArcWalkUse Use, ArcWalkLesson Lesson, string WeightsFile);

/// <summary>
/// The walks ARCs learned with ARES's own training, in the content folder's <c>walks</c> folder: a folder for each ARC, and in it two
/// files for each use, <c>walk.json</c> and <c>walk.weights</c> and so on. No other content file is like them: a walk is taken or
/// replaced as a whole.
/// </summary>
public static class ArcOwnWalks
{
    /// <summary>The folder of the walks.</summary>
    public const string Folder = "walks";

    private const string LessonExtension = ".json";

    private static readonly IReadOnlyDictionary<string, ArcWalkUse> s_uses = new Dictionary<string, ArcWalkUse>(StringComparer.Ordinal)
    {
        ["walk"] = ArcWalkUse.Walk,
        ["rough"] = ArcWalkUse.Rough,
        ["run"] = ArcWalkUse.Run,
        ["stand"] = ArcWalkUse.Stand,
        ["lost-leg"] = ArcWalkUse.LostLeg,
    };

    /// <summary>What the files of a walk are called.</summary>
    /// <param name="use">What the walk is for.</param>
    /// <returns>Their name without the folder and the extension.</returns>
    public static string NameOf(ArcWalkUse use) => s_uses.First(pair => pair.Value == use).Key;

    /// <summary>Whether a file belongs to a walk.</summary>
    /// <param name="file">Its path in the content folder.</param>
    /// <returns>True for one in the folder of the walks.</returns>
    public static bool Holds(string file) => file.StartsWith($"{Folder}/", StringComparison.Ordinal);

    /// <summary>The files of the walks in a folder, two for each walk.</summary>
    /// <param name="directory">The content folder, or a folder of changes to it.</param>
    /// <param name="invalid">Makes the error for a file that can't be one of a walk.</param>
    /// <returns>Their paths in that folder.</returns>
    internal static List<string> FilesOf(string directory, Func<string, string, AresContentException> invalid)
    {
        string folder = Path.Combine(directory, Folder);
        if (!Directory.Exists(folder))
        {
            return [];
        }

        // Whatever else lies there, such as a note, does no harm.
        List<string> files =
        [
            .. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(path => Path.GetRelativePath(directory, path).Replace(Path.DirectorySeparatorChar, '/'))
                .Where(static file => file.EndsWith(LessonExtension, StringComparison.Ordinal) || file.EndsWith(ArcWalkLesson.WeightsExtension, StringComparison.Ordinal))
                .Order(StringComparer.Ordinal),
        ];
        foreach (string file in files)
        {
            if (Named(file) is null)
            {
                throw invalid(file, $"is not where the walk of an ARC goes. That is {Folder}/<arc>/<use>{LessonExtension} with a {ArcWalkLesson.WeightsExtension} file next to it, such as "
                    + $"{Folder}/leaper/walk{LessonExtension}. The uses are {string.Join(", ", s_uses.Keys)}");
            }

            string other = Path.ChangeExtension(file, file.EndsWith(LessonExtension, StringComparison.Ordinal) ? ArcWalkLesson.WeightsExtension : LessonExtension);
            if (!files.Contains(other, StringComparer.Ordinal))
            {
                throw invalid(file, $"needs {Path.GetFileName(other)} next to it: a walk is both files");
            }
        }

        return files;
    }

    /// <summary>Reads and checks the walks of a content folder.</summary>
    /// <param name="directory">The content folder.</param>
    /// <param name="profiles">How each ARC moves.</param>
    /// <param name="invalid">Makes the error for a problem with a file.</param>
    /// <returns>The walks.</returns>
    internal static IReadOnlyList<ArcOwnWalk> Read(string directory, IReadOnlyDictionary<ArcClass, ArcProfile> profiles, Func<string, string, AresContentException> invalid)
    {
        List<ArcOwnWalk> walks = [];
        foreach (string file in FilesOf(directory, invalid).Where(static file => file.EndsWith(LessonExtension, StringComparison.Ordinal)))
        {
            (ArcClass arc, ArcWalkUse use) = Named(file)!.Value;
            if (profiles[arc].Movement is not ArcWalkingProfile profile)
            {
                throw invalid(file, $"the {arc.Name} doesn't walk on legs");
            }

            string path = Path.Combine(directory, file);
            try
            {
                ArcWalkLesson lesson = ArcWalkLesson.Parse(File.ReadAllText(path));
                if (!string.Equals(lesson.Arc, arc.Name, StringComparison.OrdinalIgnoreCase))
                {
                    throw invalid(file, $"is a walk for the {lesson.Arc}");
                }

                ArcOwnWalk walk = new(arc, use, lesson, Path.ChangeExtension(path, ArcWalkLesson.WeightsExtension));
                _ = ArcWalkLesson.ReadWeights(lesson.Walk(arc, profile.Stance.Count, ArcTrainedGait.Walk), walk.WeightsFile);
                walks.Add(walk);
            }
            catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException)
            {
                throw invalid(file, error.Message);
            }
        }

        foreach (ArcOwnWalk rough in walks.Where(static walk => walk.Use == ArcWalkUse.Rough))
        {
            if (walks.Find(walk => walk.Arc == rough.Arc && walk.Use == ArcWalkUse.Walk && !walk.Lesson.GoesWith(rough.Lesson)) is { } other)
            {
                throw invalid(FileOf(rough), $"was learned with other settings than {FileOf(other)}. An ARC goes from one to the other in the middle of a step, so everything in both files but "
                    + "pointLayers, layers, pace and missing has to be the same");
            }
        }

        return walks;
    }

    private static string FileOf(ArcOwnWalk walk) => $"{Folder}/{walk.Arc.Name}/{NameOf(walk.Use)}{LessonExtension}";

    private static (ArcClass Arc, ArcWalkUse Use)? Named(string file) =>
        file.Split('/') is [Folder, var folder, var name] && Arcs.All.FirstOrDefault(known => known.Name == folder) is { } arc
            && s_uses.TryGetValue(Path.GetFileNameWithoutExtension(name), out ArcWalkUse use)
            ? (arc, use) : null;
}
