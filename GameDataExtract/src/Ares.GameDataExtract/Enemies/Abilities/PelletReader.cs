using Ares.Common.GameData;
using Ares.GameDataExtract.Properties;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>Reads the pellets of an ability that derives from the shotgun ability script; what it does not set is <see cref="ArcPelletDefaults"/>.</summary>
internal static class PelletReader
{
    /// <summary>The script such an ability derives from.</summary>
    public const string ShotgunAbility = "UShotgunTraceProjectileAbility";

    /// <summary>The pellets of a shotgun.</summary>
    /// <param name="ability">What its ability's class default sets.</param>
    /// <param name="where">The ability, for the message.</param>
    /// <returns>The pellets.</returns>
    /// <exception cref="UnsupportedCapabilityException">It spreads them at random.</exception>
    public static ArcPellets Read(PropertyBag ability, string where)
    {
        if (!ability.Get("bGuaranteeSpread", true))
        {
            throw new UnsupportedCapabilityException($"{where} spreads its pellets at random");
        }

        double[] rise = ability.Get<double[]>("VerticalAngularOffsetInterpolation", [0, 0]);
        return new ArcPellets(
            ability.Get("NumProjectilesTotal", ArcPelletDefaults.Count),
            Number("ActivationDelay", ArcPelletDefaults.DelaySeconds),
            Number("ShotDelay", ArcPelletDefaults.ShotSeconds),
            Number("MaxAngleSpreadDegrees", ArcPelletDefaults.MaxDegrees),
            Number("HorizontalSpreadMultiplier", ArcPelletDefaults.Factor),
            Number("VerticalSpreadMultiplier", ArcPelletDefaults.Factor),
            rise[0],
            rise[1],
            Number("MaxMissDegreesOutsideEllipse", ArcPelletDefaults.MissDegrees),
            ability.Get("MinDesiredHitsPerTarget", ArcPelletDefaults.MinHits),
            ability.Get("MaxDesiredHitsPerTarget", ArcPelletDefaults.MaxHits),
            Number("RemoveDesiredHitEveryDistance", ArcPelletDefaults.HitDistance),
            ability.Get("NumExtraMinHitsOnMainTarget", ArcPelletDefaults.TargetHits));

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(ability, member, otherwise);
    }
}
