# beatleader-parser

Loads Beat Saber maps into C# objects. V2, V3 and V4 maps all end up in the same V3 classes, with the time in seconds and the
note jump speed (NJS) of every object filled in.

## Usage

Reference `beatleader-parser/Parser.csproj`, or build it with `dotnet build -c Release`.

```csharp
using beatleader_parser;
using Parser.Map;
using Parser.Utils;

var parser = new Parse();
BeatmapV3? map = parser.TryLoadPath("path/to/extracted/map");
if (map == null)
{
    Console.WriteLine(parser.LastError);
    return;
}

foreach (DifficultySet difficulty in map.Difficulties)
    Console.WriteLine($"{difficulty.Characteristic} {difficulty.Difficulty}: {difficulty.Data.Notes.Count} notes, max score {difficulty.MaxScore()}");
```

| Method | Source |
|---|---|
| `TryLoadPath` | Extracted folder, all difficulties or one |
| `TryLoadZip`, `TryDownloadLink` | Zipped map, which must contain the song |
| `TryLoadString` | Content of the files |
| `TryLoadDifficulty` | Content of the files of one difficulty |

They return null when the map can't be loaded, and `LastError` says why.

| In the map | |
|---|---|
| `Info` | `Info.dat`, in its V2 form |
| `SongLength` | Seconds, 0 for a folder without the song |
| `Difficulties` | Each one's `Characteristic`, `Difficulty`, `BeatMap` (its part of `Info.dat`) and `Data` |
| `Data` | `Notes`, `Bombs`, `Walls`, `Arcs`, `Chains`, `Lights`, BPM, NJS and rotation events... |

Every object has its time in `Beats` (as in the file), `Seconds`, and `BpmTime` (beats at the song's BPM, without the BPM changes).

Other tools: `difficulty.MaxScore()` and `MaxScoreGraph()`, `map.Mirror()` for left handed players, `Timescale.Create(...)` to convert
other beats and seconds.

## Structure

| Folder | Content |
|---|---|
| `Loading` | Where the files come from (`MapFiles` and its folder, zip and text versions), then `MapLoader`, `InfoReader` and `DifficultyReader` |
| `Conversion` | V2 and V4 files to V3, V4 lightshows, and the times and NJS of the objects (`ObjectTiming`) |
| `Map` | The classes of the map files. Names follow the files, so they can be short: the light events have their meaning in comments |
| `Timescale` | Beats to seconds and back, with BPM changes |
| `VNJS` | NJS at a given time, with NJS events and their easings |
| `Scoring` | Max score, and what each note is worth with its arcs and chains |
| `Utils` | Mirrored maps: in place (`MapExtensions`) or as a copy (`ChiralitySupport`) |

## Good to know

- `DifficultyV3.Version` is 3.0.0 for converted maps, `SourceVersion` is the version of the file.
- Wall and note positions from 1000 or -1000 are Mapping Extensions positions, in thousandths of a column or row.
- V4 spawn rotations aren't converted.

The library targets netstandard2.0, netstandard2.1 and .NET Framework 4.8, as it is also used inside ChroMapper: newer C# and .NET features aren't available.
