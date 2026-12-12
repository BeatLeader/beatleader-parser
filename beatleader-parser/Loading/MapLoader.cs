using Parser.Map;
using System;

namespace Parser.Loading;

/// <summary>Builds a map from its files, wherever they come from.</summary>
internal static class MapLoader
{
    /// <param name="files">The files of the map</param>
    /// <param name="selectDifficulties">Removes the difficulties that shouldn't be loaded from the info</param>
    public static BeatmapV3 Load(MapFiles files, Action<Info>? selectDifficulties = null)
    {
        var (info, audioData) = InfoReader.Read(files.ReadInfo(), files.ReadAudioData);
        selectDifficulties?.Invoke(info);

        BeatmapV3 map = new() { Info = info };
        foreach (var set in info._difficultyBeatmapSets)
        {
            foreach (var beatmap in set._difficultyBeatmaps)
            {
                if (files.ReadText(beatmap._beatmapFilename) is not { } difficultyJson) continue;

                var lightJson = files.ReadText(beatmap._lightshowDataFilename);
                var data = DifficultyReader.Read(difficultyJson, lightJson, audioData, info._beatsPerMinute, beatmap._noteJumpMovementSpeed);
                if (data != null) map.Difficulties.Add(new(beatmap._difficulty, set._beatmapCharacteristicName, data, beatmap));
            }
        }

        map.SongLength = files.ReadSongLength();
        return map;
    }
}
