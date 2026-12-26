using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>Reads the settings of an actor that brings cold (<see cref="ColdExposure"/>): a map condition's or a map's own.</summary>
internal static class ColdExposureReader
{
    /// <summary>The cold of an actor of <see cref="ColdExposureMembers.ActorClass"/>.</summary>
    /// <param name="sources">The packages and script layouts.</param>
    /// <param name="actor">The actor, placed in a level or a class default.</param>
    /// <exception cref="InvalidDataException">It names no settings, or a time is not above zero.</exception>
    public static ColdExposure Read(MapRuleSources sources, ExportRef actor)
    {
        ExportRef settings = sources.Asset(actor, ColdExposureMembers.Config);
        PropertyBag bag = sources.Members(settings, ColdExposureMembers.Settings);
        ColdExposure defaults = new();
        return new ColdExposure(
            Positive(ColdExposureMembers.CoolDuration, defaults.CoolSeconds),
            Positive(ColdExposureMembers.WarmupDuration, defaults.WarmSeconds),
            Positive(ColdExposureMembers.CoveredInSnowDuration, defaults.SnowSeconds),
            Positive(ColdExposureMembers.SnowMeltDuration, defaults.SnowMeltSeconds),
            Positive(ColdExposureMembers.SnowWetnessReductionPoint, defaults.SnowWetnessPoint),
            bag.Get(ColdExposureMembers.SpawnGracePeriod, defaults.GraceSeconds),
            bag.Get(ColdExposureMembers.MinTemperatureForDamage, defaults.FreezingTemperature));

        double Positive(string member, double scriptDefault) => bag.Get(member, scriptDefault) is > 0 and < double.PositiveInfinity and var value
            ? value
            : throw new InvalidDataException($"{settings.Path}: {member} is {bag.Get(member, scriptDefault)}");
    }
}
