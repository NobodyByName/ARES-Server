using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Tests;

/// <summary>Property bags for tests that care about the values, not the type they are stored in: a member not given takes its default.</summary>
internal static class UntypedBag
{
    private static readonly StructSchema s_schema = new("Untyped", []);

    public static PropertyBag Of(Dictionary<string, object> values) => new(s_schema, values);
}
