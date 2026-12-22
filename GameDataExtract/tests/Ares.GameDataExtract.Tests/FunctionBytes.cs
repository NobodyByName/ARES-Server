using Ares.GameDataExtract.Blueprints;

namespace Ares.GameDataExtract.Tests;

/// <summary>
/// Part of a synthetic compiled Blueprint function: its bytes in the package, and how many bytes it takes in memory, which
/// jumps count in.
/// </summary>
internal sealed record FunctionBytes(byte[] Stored, int InMemory)
{
    /// <summary>What a cooked function stores after its script: its flags, event graph function and offset.</summary>
    private static readonly byte[] s_trailer = [0x00, 0x04, 0x02, 0x14, .. new byte[8]];

    /// <summary>The end of a function that returns: a return without a value of its own, then the end of the script.</summary>
    public static FunctionBytes[] End { get; } = [Of(ScriptToken.Return, Of(ScriptToken.Nothing)), Of(ScriptToken.EndOfScript)];

    /// <summary>An expression: its token, then its parts.</summary>
    public static FunctionBytes Of(ScriptToken token, params FunctionBytes[] parts) =>
        new([(byte)token, .. parts.SelectMany(part => part.Stored)], 1 + parts.Sum(part => part.InMemory));

    /// <summary>A field: the names of its path (name-map indices), from the field up, and the object that holds it.</summary>
    public static FunctionBytes Field(params int[] names) =>
        new([.. BitConverter.GetBytes(names.Length), .. names.SelectMany(PropertyBlocks.Name), .. BitConverter.GetBytes(1)], 8);

    /// <summary>An object reference.</summary>
    public static FunctionBytes Object(int reference) => new(BitConverter.GetBytes(reference), 8);

    /// <summary>A name, by its index in the name map.</summary>
    public static FunctionBytes Name(int index) => new(PropertyBlocks.Name(index), 12);

    /// <summary>A number: an integer, a jump target or a size.</summary>
    public static FunctionBytes Int32(int value) => new(BitConverter.GetBytes(value), 4);

    /// <summary>A single-precision constant.</summary>
    public static FunctionBytes Float(float value) => Of(ScriptToken.FloatConstant, new FunctionBytes(BitConverter.GetBytes(value), 4));

    /// <summary>A double-precision constant.</summary>
    public static FunctionBytes Double(double value) => Of(ScriptToken.DoubleConstant, new FunctionBytes(BitConverter.GetBytes(value), 8));

    /// <summary>A local variable, by the name-map index of its name.</summary>
    public static FunctionBytes Local(int name) => Of(ScriptToken.LocalVariable, Field(name));

    /// <summary>A member of the struct in the local variable <paramref name="owner"/>, both by name-map index.</summary>
    public static FunctionBytes Member(int owner, int member) => Of(ScriptToken.StructMember, Field(member), Local(owner));

    /// <summary>A call of the function <paramref name="reference"/> refers to.</summary>
    public static FunctionBytes Call(int reference, params FunctionBytes[] arguments) =>
        Of(ScriptToken.CallMath, [Object(reference), .. arguments, Of(ScriptToken.EndFunctionParameters)]);

    /// <summary>The bytes of a function export: its variables, the sizes of its script, the script and the trailer.</summary>
    public static byte[] Export(byte[] variables, params FunctionBytes[] statements) =>
        Export(variables, statements, statements.Sum(statement => statement.InMemory), statements.Sum(statement => statement.Stored.Length));

    /// <summary>The bytes of a function export that gives its script the sizes <paramref name="inMemory"/> and <paramref name="stored"/>.</summary>
    public static byte[] Export(byte[] variables, FunctionBytes[] statements, int inMemory, int stored) =>
        [.. variables, .. BitConverter.GetBytes(inMemory), .. BitConverter.GetBytes(stored), .. statements.SelectMany(statement => statement.Stored), .. s_trailer];
}
