namespace Ares.Common.Game.Raids;

/// <summary>The operator's choices for the extractors ARCs bring down (<c>landed-extractors.json</c>), which the game files do not hold.</summary>
/// <param name="Waves">How the ARCs arrive that an extractor calls for whoever breaches it.</param>
/// <param name="WaveDistance">How far from the extractor they arrive, in centimetres.</param>
/// <param name="ShutdownSeconds">Seconds an extractor takes to shut down once every rocket is disabled or gone.</param>
public sealed record LandedExtractorRules(ArcWaveRules Waves, double WaveDistance, double ShutdownSeconds);
