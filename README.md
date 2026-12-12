# beatleader-parser

Loads Beat Saber maps into C# objects. V2, V3 and V4 maps all end up in the same V3 classes, with the time in seconds and the
note jump speed (NJS) of every object filled in.

```csharp
var parser = new Parse();
BeatmapV3? map = parser.TryLoadPath("path/to/extracted/map");
if (map == null) Console.WriteLine(parser.LastError);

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

The library targets netstandard2.0, netstandard2.1 and .NET Framework 4.8, as it is also used inside ChroMapper.
