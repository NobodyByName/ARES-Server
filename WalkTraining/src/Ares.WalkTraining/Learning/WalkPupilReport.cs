using System.Runtime.CompilerServices;

namespace Ares.WalkTraining.Learning;

/// <summary>What is reported about an ARC that learns, for who rewards it. Only what it doesn't feel itself.</summary>
internal enum WalkPupilNumber
{
    /// <summary>How fast it is to go, in centimetres per second; 0 to stand.</summary>
    Wanted = 0,

    /// <summary>How fast it gets nearer to where it is to go; over the ground at all while it is to stand.</summary>
    Along = 1,

    /// <summary>How fast it goes aside from that.</summary>
    Aside = 2,

    /// <summary>How fast its body goes up, in centimetres per second.</summary>
    Rise = 3,

    /// <summary>The cosine of how far it is turned off the way it should face.</summary>
    Facing = 4,

    /// <summary>How fast its body turns about the vertical, in radians per second.</summary>
    Turn = 5,

    /// <summary>How fast it tips over, forward or aside.</summary>
    Sway = 6,

    /// <summary>How far it is off its way, in centimetres.</summary>
    Off = 7,

    /// <summary>How hard the drives of its joints pull: one is its weight at the end of a lever as long as it stands high.</summary>
    Pull = 8,

    /// <summary>The work of its joints: how fast it could climb with it, in centimetres per second.</summary>
    Work = 9,

    /// <summary>How hard its feet hit the ground: for each foot the square of what it carries beyond its whole weight.</summary>
    Landing = 10,

    /// <summary>How fast feet slide that touch the ground, all together, in centimetres per second.</summary>
    Slide = 11,

    /// <summary>Whether its body or the upper part of a leg touches something.</summary>
    Scrape = 12,

    /// <summary>How high its body is over the feet that carry it, as a share of how high it stands.</summary>
    Height = 13,

    /// <summary>How much higher than a metre its feet are over the highest one that carries it: for each foot the square of the metres beyond that.</summary>
    Lift = 14,

    /// <summary>How hard the drives pull in the legs whose feet are in the air, as <see cref="Pull"/>, with the knees counted twice: a leg that swings by its weight needs little.</summary>
    Swing = 15,

    /// <summary>
    /// How hard the feet were stabbed into the ground that just landed: for each the square of how much faster than a dropped one it came down
    /// right before, in metres per second. 0 while none lands.
    /// </summary>
    Stomp = 16,

    /// <summary>What the first foot carries, one being its whole weight. The others follow; an ARC with fewer than six has 0 in the rest.</summary>
    FirstFoot = 17,

    /// <summary>
    /// How much of a full stride the first foot made that it just landed from: what it got on through the air the way it is to go,
    /// as a share of the way at the speed it was told in <see cref="WalkExercise.StrideSeconds"/>. 0 while it lands from none. The others follow.
    /// </summary>
    FirstStride = FirstFoot + WalkPupilReport.MostFeet,
}

/// <summary>The numbers by <see cref="WalkPupilNumber"/>.</summary>
[InlineArray(Count)]
internal struct WalkPupilReport
{
    /// <summary>The most feet an ARC has.</summary>
    public const int MostFeet = 6;

    /// <summary>How many numbers there are.</summary>
    public const int Count = (int)WalkPupilNumber.FirstStride + MostFeet;

    private float _first;

    /// <summary>A number.</summary>
    /// <param name="number">Which one.</param>
    public float this[WalkPupilNumber number]
    {
        readonly get => this[(int)number];
        set => this[(int)number] = value;
    }

    /// <summary>Makes a mean of a sum.</summary>
    /// <param name="count">How many were summed up.</param>
    public void Share(int count)
    {
        foreach (ref float value in this)
        {
            value /= count;
        }
    }
}
