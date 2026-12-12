using System.IO;
using System.Linq;

namespace Parser.Loading;

internal class FolderMapFiles : MapFiles
{
    private readonly string folder;

    public FolderMapFiles(string folder) => this.folder = folder;

    // The name is "Info.dat" in most maps and "info.dat" in some, which matters on Linux
    public override string ReadInfo() => ReadText("Info.dat") ?? File.ReadAllText($"{folder}/info.dat");

    public override string? ReadText(string? fileName)
    {
        var path = $"{folder}/{fileName}";
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    /// <summary>0 without a song, map folders are often stored without it.</summary>
    public override double ReadSongLength()
    {
        var songPath = Directory.GetFiles(folder).FirstOrDefault(file => HasExtension(file, ".ogg", ".egg"));
        if (songPath == null) return 0;

        using var song = File.OpenRead(songPath);
        return VorbisLength(song);
    }
}
