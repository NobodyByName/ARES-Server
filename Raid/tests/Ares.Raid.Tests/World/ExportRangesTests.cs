using System.Reflection;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The static ids under which families of objects name what clients load, such as class defaults and meshes. Each family counts
/// up from a constant of its own; a client that gets one id for two objects shows the wrong one.
/// </summary>
public sealed class ExportRangesTests
{
    // The room every family has at least: 512 objects, each with its package, and two ids for either.
    private const ulong LeastRoom = 0x800;

    /// <summary>The first ids of all families lie far enough apart that none reaches the next one's.</summary>
    [Fact]
    public void No_two_families_name_objects_with_the_same_ids()
    {
        (string Family, ulong First)[] ranges =
        [
            .. typeof(NamedExports).Assembly.GetTypes()
                .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                .Where(field => field.IsLiteral && field.FieldType == typeof(ulong) && field.Name.EndsWith("Guid", StringComparison.Ordinal))
                .Select(field => (Family: field.DeclaringType!.Name, First: (ulong)field.GetRawConstantValue()!))
                .Where(range => NetGuid.IsStatic(range.First))
                .OrderBy(range => range.First),
        ];
        Assert.Contains(nameof(HarvesterBoxCatalog), ranges.Select(range => range.Family));
        Assert.Contains(nameof(MineBunches), ranges.Select(range => range.Family));
        Assert.All(ranges.Zip(ranges.Skip(1)), pair =>
            Assert.True(pair.Second.First - pair.First.First >= LeastRoom, $"{pair.First.Family} at 0x{pair.First.First:x} reaches {pair.Second.Family} at 0x{pair.Second.First:x}"));
    }
}
