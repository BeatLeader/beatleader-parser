using Parser.Audio.V4;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Parser.Loading;

/// <summary>A zipped map. Files are found by name, whatever folder of the zip they are in.</summary>
internal class ZipMapFiles : MapFiles
{
    private readonly ZipArchive archive;

    public ZipMapFiles(ZipArchive archive) => this.archive = archive;

    public override string ReadInfo() =>
        Read(archive.Entries.FirstOrDefault(entry => IsInfo(entry.Name)) ?? throw new InvalidDataException("The zip has no Info.dat"));

    public override string? ReadText(string? fileName) =>
        archive.Entries.FirstOrDefault(entry => entry.Name == fileName) is { } entry ? Read(entry) : null;

    /// <summary>A broken audio data file only loses the BPM changes, the map still loads.</summary>
    public override AudioData? ReadAudioData(string? fileName)
    {
        try
        {
            return base.ReadAudioData(fileName);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>0 when the song isn't a readable Vorbis file, such as .wav songs.</summary>
    public override double ReadSongLength()
    {
        var song = archive.Entries.FirstOrDefault(entry => HasExtension(entry.Name, ".ogg", ".egg", ".wav"))
            ?? throw new InvalidDataException("The zip has no song");
        try
        {
            return VorbisLength(song.Open());
        }
        catch
        {
            return 0;
        }
    }

    private static string Read(ZipArchiveEntry entry)
    {
        using var reader = new StreamReader(entry.Open());
        return reader.ReadToEnd();
    }
}
