using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>
/// What is fixed while an ARC learns a walk with ARES's own training (<c>WalkTraining/</c>): how large its network is and how strong
/// the joints are. It is the <c>.json</c> file of a walk that was learned; the <c>.weights</c> file next to it holds the numbers of
/// the network. Everything here is a choice of ours; where a number comes from is said at each.
/// </summary>
public sealed record ArcWalkLesson
{
    /// <summary>What the name of the file with the numbers of the network ends in.</summary>
    public const string WeightsExtension = ".weights";

    // What counts as one for the network, in centimetres and seconds. Only the scale of what it reads, so that most of it is between -1 and 1.
    private const double BodyLength = 500;
    private const double BodySpeed = 500;
    private const double PartSpeed = 1000;
    private const double FootHeight = 100;
    private const double TurnSpeed = 90;

    // It faces where it goes when it is this near to it, in degrees.
    private const double Facing = 5;

    // It looks around itself this far, from where it will be in so many seconds.
    private const double SightLengths = 2;
    private const double SightLead = 0.25;

    // A leg has a knee and the three ways a hip turns.
    private const int LegActions = 4;

    // No network that is worth running on a server is larger than this, and no file is read that says it is.
    private const int MostValues = 4096;
    private const int MostLayers = 8;

    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
    };

    /// <summary>The ARC that learns, by its name: one on legs.</summary>
    public string Arc { get; init; } = "Leaper";

    /// <summary>Whether it is also told what to face while it walks, so that it can go one way and look another.</summary>
    public bool Faces { get; init; }

    /// <summary>
    /// How fast it is told to go when the walk is measured or filmed, in centimetres per second; 0 for the ARC's calm speed. A run needs its
    /// own, which is also as fast as it goes in a raid.
    /// </summary>
    public double Pace { get; init; }

    /// <summary>What it feels of a part that broke off, in place of every number. With 0 it can't tell a lost foot from one in the air.</summary>
    public double Missing { get; init; }

    /// <summary>How many values each layer gives that looks at one point of the ground at a time.</summary>
    public ImmutableArray<int> PointLayers { get; init; } = [32, 64];

    /// <summary>How many values each layer after those gives, without the last one that gives the actions.</summary>
    public ImmutableArray<int> Layers { get; init; } = [512, 256, 128];

    /// <summary>How many points of the ground it remembers.</summary>
    public int Points { get; init; } = 64;

    /// <summary>How many new points it looks at in each step of the physics: it knows the ground around it anew three times a second.</summary>
    public int Rays { get; init; } = 6;

    /// <summary>How often it decides in a second. Legged robots that learned to walk decide 20 to 50 times a second; a body this large moves slower.</summary>
    public double DecisionsPerSecond { get; init; } = 15;

    /// <summary>
    /// How hard a joint pulls to where it is to be. A spring that swings 4 times a second under its load, as the joints of legged
    /// robots do. The physics counts it for the weight of the leg, and the load of a standing leg turns about 50 times as hard.
    /// </summary>
    public double Stiffness { get; init; } = 30000;

    /// <summary>How hard it brakes: so that the same spring does not swing on.</summary>
    public double Damping { get; init; } = 2500;

    /// <summary>The most a joint gives in a step of the physics: twice what holds the weight on two legs, with the feet two metres aside.</summary>
    public double MostForce { get; init; } = 6.5e6;

    /// <summary>How much of what a joint can turn an action of one is.</summary>
    public double Range { get; init; } = 1;

    /// <summary>How long a joint takes to get where a decision wants it, in seconds: a little longer than until the next decision, so that it moves without a stop.</summary>
    public double Seconds { get; init; } = 0.1;

    /// <summary>What counts as one of the speed it is told, in centimetres per second: a little more than the fastest the recipes here ask for.</summary>
    public double MostSpeed { get; init; } = 400;

    /// <summary>The fastest it is told to go in a raid, in centimetres per second: what it is measured at when that is said, as it is for a run.</summary>
    [JsonIgnore]
    public double Fastest => Pace > 0 ? Pace : MostSpeed;

    /// <summary>Reads a lesson.</summary>
    /// <param name="json">The lesson as JSON.</param>
    /// <returns>The lesson.</returns>
    /// <exception cref="ArgumentException">It is no lesson, or has a value that makes no sense.</exception>
    public static ArcWalkLesson Parse(string json)
    {
        try
        {
            ArcWalkLesson lesson = JsonSerializer.Deserialize<ArcWalkLesson>(json, s_json) ?? throw new ArgumentException("There is no lesson", nameof(json));
            return lesson.IsSound() ? lesson : throw new ArgumentException("The lesson has a value out of range", nameof(json));
        }
        catch (JsonException error)
        {
            throw new ArgumentException($"This is no lesson: {error.Message}", nameof(json), error);
        }
    }

    /// <summary>Reads the numbers of a network that learned this.</summary>
    /// <param name="walk">The way of walking.</param>
    /// <param name="file">The file with its numbers: little-endian 32-bit floats and nothing else.</param>
    /// <returns>The numbers.</returns>
    /// <exception cref="ArgumentException">They are not as many as the network has, or something in it is no number.</exception>
    public static float[] ReadWeights(ArcTrainedWalk walk, string file)
    {
        ArgumentNullException.ThrowIfNull(walk);
        float[] weights = new float[walk.WeightCount()];
        using FileStream stream = File.OpenRead(file);
        if (stream.Length != (long)weights.Length * sizeof(float))
        {
            throw new ArgumentException($"{file} has {stream.Length} bytes, but the network has {weights.Length} weights of 4 bytes", nameof(file));
        }

        stream.ReadExactly(MemoryMarshal.AsBytes(weights.AsSpan()));
        return Array.TrueForAll(weights, float.IsFinite) ? weights : throw new ArgumentException($"{file} holds something that is no number", nameof(file));
    }

    /// <summary>The way of walking as a raid reads it.</summary>
    /// <param name="arc">The ARC that learns it.</param>
    /// <param name="limbs">How many legs it has.</param>
    /// <param name="gait">When it walks that way.</param>
    /// <returns>The way of walking.</returns>
    public ArcTrainedWalk Walk(ArcClass arc, int limbs, ArcTrainedGait gait)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArcTrainedWalk walk = new(
            $"ares_{arc.Name.ToLowerInvariant()}", arc.Class.Class, gait, Maimed: false, PointLayers, Layers.Add(limbs * LegActions), Features: 1, BodyLength, DecisionsPerSecond,
            new ArcWalkAhead(Least: BodyLength, Most: BodyLength, Arrival: null),
            [new ArcMotionSense(BodySpeed, PartSpeed, FootHeight, Touches: true, Missing), new ArcPaceSense(MostSpeed, Way: true, Facing: Faces), new ArcTurnPaceSense(TurnSpeed, Facing), new ArcActionSense()],
            new ArcWalkSight(Points, Rays, BodyLength * SightLengths, SightLengths, SightLead,
                [new ArcWalkCone(default, default, -180, 180, 95, 175), new ArcWalkCone(default, default, -50, 50, 92, 150)]),
            new ArcWalkDrives(Stiffness, Damping, MostForce, Range, Mirrored: true, Seconds, Twist: 0));
        return walk with { Features = walk.FeaturesFor(limbs) };
    }

    /// <summary>Whether a network that learned this and one that learned the other can take turns in the middle of a stride, and decide together.</summary>
    /// <param name="other">The other lesson.</param>
    /// <returns>True when they read the same and their joints are as strong; their layers may differ.</returns>
    public bool GoesWith(ArcWalkLesson other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Plain(this) == Plain(other);

        // Without what makes no difference to an ARC on all its legs.
        static string Plain(ArcWalkLesson lesson) => JsonSerializer.Serialize(lesson with { Arc = "", PointLayers = [], Layers = [], Pace = 0, Missing = 0 }, s_json);
    }

    private bool IsSound() =>
        !string.IsNullOrWhiteSpace(Arc) && !PointLayers.IsDefaultOrEmpty && !Layers.IsDefaultOrEmpty && PointLayers.Length <= MostLayers && Layers.Length <= MostLayers
        && PointLayers.Concat(Layers).Append(Points).Append(Rays).All(static count => count is > 0 and <= MostValues)
        && DecisionsPerSecond is >= 1 and <= 30 && Stiffness is > 0 and < 1e9 && Damping is > 0 and < 1e9 && MostForce is > 0 and < 1e12
        && Range is > 0 and <= 10 && Seconds is > 0.01 and < 10 && MostSpeed is > 0 and < 10000 && Pace is >= 0 and < 10000 && double.IsFinite(Missing);
}
