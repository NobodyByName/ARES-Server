using Ares.Common.Game.Content;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Movement.Trained;

namespace Ares.WalkTraining.Learning;

/// <summary>Turns lessons into ways of walking. One network learns to walk and to stand, so it is used for both.</summary>
public static class WalkLessons
{
    extension(ArcWalkLesson lesson)
    {
        /// <summary>The ways of walking before anything was learned: every weight is 0, so every joint stays as it is at rest.</summary>
        /// <param name="subject">The ARC.</param>
        /// <returns>The ways of walking.</returns>
        public ArcTrainedGaits Unlearned(WalkSubject subject)
        {
            ArcTrainedWalk walk = lesson.Walk(subject);
            return Gaits(subject, walk, new float[walk.WeightCount()]);
        }

        /// <summary>The way an ARC walks that learns this.</summary>
        /// <param name="subject">The ARC.</param>
        /// <returns>The way of walking.</returns>
        public ArcTrainedWalk Walk(WalkSubject subject)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(subject);
            return lesson.Walk(subject.Arc, subject.Frame.Limbs.Length, ArcTrainedGait.Walk);
        }
    }

    /// <summary>Loads a walk that was learned: the lesson, and next to it the weights as plain numbers.</summary>
    /// <param name="subject">The ARC that learned it.</param>
    /// <param name="file">The lesson's file; the weights are in the file of the same name that ends in <c>.weights</c>.</param>
    /// <returns>The ways of walking.</returns>
    /// <exception cref="ArgumentException">The lesson makes no sense, or the weights are not as many as its network has, or no numbers.</exception>
    public static ArcTrainedGaits Load(WalkSubject subject, string file)
    {
        ArcTrainedWalk walk = ArcWalkLesson.Parse(File.ReadAllText(file)).Walk(subject);
        return Gaits(subject, walk, ArcWalkLesson.ReadWeights(walk, Path.ChangeExtension(file, ArcWalkLesson.WeightsExtension)));
    }

    private static ArcTrainedGaits Gaits(WalkSubject subject, ArcTrainedWalk walk, float[] weights)
    {
        ArcWalkNetwork network = new(walk, weights);
        return ArcTrainedGaits.Of(subject.Walker, [new ArcTrainedStep(walk, network), new ArcTrainedStep(walk with { Gait = ArcTrainedGait.Stand }, network)])
            ?? throw new ArgumentException($"The walk does not fit the body of the {subject.Arc.Name}", nameof(subject));
    }
}
