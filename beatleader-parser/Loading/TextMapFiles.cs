using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Parser.Loading;

/// <summary>Files that are already in memory, with a known song length.</summary>
internal class TextMapFiles : MapFiles
{
    private readonly List<(string Name, string Text)> files;
    private readonly float songLength;

    public TextMapFiles(List<(string Name, string Text)> files, float songLength)
    {
        this.files = files;
        this.songLength = songLength;
    }

    public override string ReadInfo() =>
        files.FirstOrDefault(file => IsInfo(file.Name)).Text ?? throw new InvalidDataException("There is no Info.dat");

    public override string? ReadText(string? fileName) => files.FirstOrDefault(file => file.Name == fileName).Text;

    public override double ReadSongLength() => songLength;
}
