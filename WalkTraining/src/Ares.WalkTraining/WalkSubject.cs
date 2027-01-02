using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Game.Enemies;

namespace Ares.WalkTraining;

/// <summary>The ARC whose walk is looked at: how it is built, from the game data, and how it is to walk, from ARES's content.</summary>
public sealed class WalkSubject
{
    private WalkSubject(ArcClass arc, ArcWalker walker, ArcWalkingProfile profile, ArcWalkerFrame frame) => (Arc, Walker, Profile, Frame) = (arc, walker, profile, frame);

    /// <summary>Its class.</summary>
    public ArcClass Arc { get; }

    /// <summary>Its bodies and joints.</summary>
    public ArcWalker Walker { get; }

    /// <summary>How it is to walk.</summary>
    public ArcWalkingProfile Profile { get; }

    /// <summary>How fast it is told to go while it is measured, in centimetres per second: as while nothing happens, unless something else is said.</summary>
    public double Pace { get; private init; }

    /// <summary>Its body as physics moves it.</summary>
    internal ArcWalkerFrame Frame { get; }

    /// <summary>Finds an ARC.</summary>
    /// <param name="arc">Its class.</param>
    /// <param name="data">The game data, which holds its body.</param>
    /// <param name="content">ARES's content, which holds how it is to walk.</param>
    /// <returns>The ARC.</returns>
    /// <exception cref="GameDataException">It doesn't walk on legs, or the game data doesn't hold its body.</exception>
    public static WalkSubject Of(ArcClass arc, GameDataSet data, AresContent content)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(content);
        return content.ArcProfiles[arc].Movement is ArcWalkingProfile profile
            && data.ArcWalkers.ByClass.GetValueOrDefault(arc.Class.Class) is { } walker && ArcWalkerFrame.Of(walker) is { } frame
            ? new WalkSubject(arc, walker, profile, frame) { Pace = profile.IdleSpeed }
            : throw new GameDataException($"The game data holds no body of the {arc.Name} that physics can move. Extract it again with the ARES-GameDataExtract of this version.");
    }

    /// <summary>The same ARC at another speed.</summary>
    /// <param name="pace">How fast it is told to go while it is measured, in centimetres per second; its own calm speed when that is not above 0.</param>
    /// <returns>The ARC.</returns>
    public WalkSubject At(double pace) => pace > 0 ? new WalkSubject(Arc, Walker, Profile, Frame) { Pace = pace } : this;
}
