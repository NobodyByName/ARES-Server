using System.Text;
using Ares.GameDataExtract.Archives;
using Ares.Structs.Net.GameplayTags;

namespace Ares.GameDataExtract.Profiles;

/// <summary>
/// Reads the game's network tag list: the tags its native code declares (<see cref="NativeGameplayTags"/>), those its
/// settings file declares and those of every tag list file in the config pak (<see cref="GameplayTagConfig"/>), in the
/// order the engine numbers them (<see cref="GameplayTagNetwork"/>).
/// </summary>
/// <remarks>
/// The engine also takes tags from tag tables and restricted tag files, which the game's settings must not name. Array
/// lines apply in order: an add appends, a remove drops each equal element, a clear empties the array. Native tags come
/// first, then the settings file, then the tag list files, ordered by path (ordinal).
/// </remarks>
internal static class GameplayTagReader
{
    /// <summary>Reads the network tag list from the config pak.</summary>
    /// <exception cref="InvalidDataException">The settings file is missing, or the tag config is malformed or unsupported.</exception>
    public static IReadOnlyList<string> Read(PakFile pak)
    {
        ArgumentNullException.ThrowIfNull(pak);
        if (!pak.Contains(GameplayTagConfig.SettingsFile))
        {
            throw new InvalidDataException($"The config pak has no {GameplayTagConfig.SettingsFile}");
        }

        return Parse(NativeGameplayTags.Declared, Text(pak, GameplayTagConfig.SettingsFile),
            pak.Paths.Where(IsTagFile).Order(StringComparer.Ordinal).Select(path => (path, Text(pak, path))));
    }

    /// <summary>The network tag list of native tags, a settings file and tag list files.</summary>
    /// <param name="native">The tags native code declares.</param>
    /// <param name="settings">Text of <see cref="GameplayTagConfig.SettingsFile"/>.</param>
    /// <param name="tagFiles">Each tag list file's path and text, in the order the engine reads them.</param>
    /// <exception cref="InvalidDataException">
    /// The settings turn off importing tags from config files or sending tags by network index, name tag tables or
    /// restricted tag files, a declared tag is malformed, or the config declares no tag.
    /// </exception>
    public static IReadOnlyList<string> Parse(IEnumerable<string> native, string settings, IEnumerable<(string Path, string Text)> tagFiles)
    {
        ArgumentNullException.ThrowIfNull(native);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(tagFiles);
        IReadOnlyList<ConfigLine> lines = ConfigSection.Read(settings, GameplayTagConfig.SettingsSection);
        if (!Flag(lines, GameplayTagConfig.ImportTagsFromConfigKey, true))
        {
            throw new InvalidDataException($"{GameplayTagConfig.SettingsFile} turns off {GameplayTagConfig.ImportTagsFromConfigKey}");
        }

        if (!Flag(lines, GameplayTagConfig.FastReplicationKey, false))
        {
            throw new InvalidDataException($"{GameplayTagConfig.SettingsFile} does not turn on {GameplayTagConfig.FastReplicationKey}: tags are not sent by network index");
        }

        string[] unsupported = [GameplayTagConfig.TagTableListKey, GameplayTagConfig.RestrictedConfigFilesKey];
        foreach (string key in unsupported)
        {
            if (Values(lines, key).Count > 0)
            {
                throw new InvalidDataException($"{GameplayTagConfig.SettingsFile} names {key}, which ARES-GameDataExtract does not read");
            }
        }

        List<string> declared = [.. Tags(Values(lines, GameplayTagConfig.TagListKey), GameplayTagConfig.SettingsFile)];
        foreach ((string path, string text) in tagFiles)
        {
            declared.AddRange(Tags(Values(ConfigSection.Read(text, GameplayTagConfig.ListSection), GameplayTagConfig.TagListKey), path));
        }

        return declared.Count == 0
            ? throw new InvalidDataException("The tag config declares no gameplay tag")
            : GameplayTagNetwork.Order(native.Concat(declared), Values(lines, GameplayTagConfig.CommonlyReplicatedTagsKey).Select(name => name.Trim('"')));
    }

    /// <summary>Whether a pak path is a tag list file: an <c>.ini</c> file directly in a <c>Config/Tags</c> folder.</summary>
    internal static bool IsTagFile(string path)
    {
        int folder = path.LastIndexOf(GameplayTagConfig.TagFolder, StringComparison.OrdinalIgnoreCase);
        return folder > 0 && path.EndsWith(GameplayTagConfig.TagFileExtension, StringComparison.OrdinalIgnoreCase)
            && path.IndexOf('/', folder + GameplayTagConfig.TagFolder.Length) < 0;
    }

    private static string Text(PakFile pak, string path) => Encoding.UTF8.GetString(pak.Read(path));

    /// <summary>The names of declared tags (struct literals with a tag member).</summary>
    private static IEnumerable<string> Tags(IReadOnlyList<string> entries, string path) => entries.Select(entry =>
        ConfigSection.Members(entry).TryGetValue(GameplayTagConfig.TagMember, out string? tag) && tag.Length > 0
            ? tag
            : throw new InvalidDataException($"{path}: declared tag without a name: {entry}"));

    /// <summary>The elements of an array key after applying its lines in order.</summary>
    private static List<string> Values(IReadOnlyList<ConfigLine> lines, string key)
    {
        List<string> values = [];
        foreach (ConfigLine line in lines.Where(line => string.Equals(line.Key, key, StringComparison.OrdinalIgnoreCase)))
        {
            switch (line.Operation)
            {
                case ConfigOperation.Add:
                    values.Add(line.Value);
                    break;
                case ConfigOperation.Remove:
                    values.RemoveAll(value => value == line.Value);
                    break;
                case ConfigOperation.Clear:
                    values.Clear();
                    break;
            }
        }

        return values;
    }

    /// <summary>A boolean setting: its last line, or <paramref name="fallback"/> without one.</summary>
    private static bool Flag(IReadOnlyList<ConfigLine> lines, string key, bool fallback)
    {
        ConfigLine? line = lines.LastOrDefault(line => string.Equals(line.Key, key, StringComparison.OrdinalIgnoreCase));
        return line is null || line.Operation == ConfigOperation.Clear ? fallback
            : bool.TryParse(line.Value, out bool value) ? value
            : throw new InvalidDataException($"{GameplayTagConfig.SettingsFile}: {key} is not a boolean: {line.Value}");
    }
}
