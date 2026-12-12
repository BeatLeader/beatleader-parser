using Parser.Audio.V4;
using Parser.Json;
using Parser.Map;
using System;
using System.IO;
using System.Text.Json;

namespace Parser.Loading;

internal static class InfoReader
{
    /// <summary>
    /// The info file in its V2 form, with the audio data of V4 maps (older maps have their BPM changes in the difficulties).
    /// </summary>
    public static (Info Info, AudioData? AudioData) Read(string infoJson, Func<string?, AudioData?> readAudioData)
    {
        var info = JsonSerializer.Deserialize(infoJson, SerializeV3Context.Default.Info);
        if (info?._difficultyBeatmapSets != null) return (info, null);

        var v4Info = JsonSerializer.Deserialize(infoJson, SerializeV4Context.Default.InfoV4)
            ?? throw new InvalidDataException("Info.dat is empty");
        return (v4Info.ToV2(), readAudioData(v4Info.audio.audioDataFilename));
    }
}
