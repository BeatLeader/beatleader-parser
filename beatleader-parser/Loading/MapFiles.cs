using Parser.Audio.V4;
using Parser.Json;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Parser.Loading;

/// <summary>The files of one map: a folder, a zip or texts in memory.</summary>
internal abstract class MapFiles
{
    public abstract string ReadInfo();

    /// <summary>Content of a file, null when the map doesn't have it.</summary>
    public abstract string? ReadText(string? fileName);

    /// <summary>The BPM changes of V4 maps.</summary>
    public virtual AudioData? ReadAudioData(string? fileName) =>
        ReadText(fileName) is { } json ? JsonSerializer.Deserialize(json, SerializeV4Context.Default.AudioData) : null;

    /// <summary>Length of the song in seconds.</summary>
    public abstract double ReadSongLength();

    protected static bool IsInfo(string fileName) => fileName.Equals("info.dat", StringComparison.OrdinalIgnoreCase);

    protected static bool HasExtension(string fileName, params string[] extensions) =>
        extensions.Any(extension => fileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase));

    protected static double VorbisLength(Stream song)
    {
        using var vorbis = new NVorbis.VorbisReader(song);
        return (double)vorbis.TotalSamples / vorbis.SampleRate;
    }
}
