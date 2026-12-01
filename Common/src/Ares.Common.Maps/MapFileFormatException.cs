namespace Ares.Common.Maps;

/// <summary>Why a map data file (air navigation, visibility blockers) could not be read.</summary>
public enum MapFileError
{
    /// <summary>The data does not start with the format's magic.</summary>
    WrongFormat,

    /// <summary>The file uses another format version; it must be written again by the current extractor.</summary>
    UnsupportedFormatVersion,

    /// <summary>The file was written for another game build; it must be written again from the current game.</summary>
    GameBuildMismatch,

    /// <summary>The file ends early.</summary>
    Truncated,

    /// <summary>The file's content is inconsistent.</summary>
    Malformed,
}

/// <summary>A map data file could not be read; <see cref="Error"/> tells why.</summary>
public sealed class MapFileFormatException : IOException
{
    /// <summary>Creates the exception.</summary>
    public MapFileFormatException(MapFileError error, string message)
        : base(message)
    {
        Error = error;
    }

    /// <summary>Why the file could not be read.</summary>
    public MapFileError Error { get; }
}
