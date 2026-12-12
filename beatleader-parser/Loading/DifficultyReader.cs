using Parser.Audio.V4;
using Parser.Conversion;
using Parser.Json;
using Parser.Map.Difficulty.V3.Base;
using System.Text.Json;

namespace Parser.Loading;

internal static class DifficultyReader
{
    /// <summary>A difficulty file of any format as V3, null when it has no notes list.</summary>
    public static DifficultyV3? Read(string difficultyJson, string? lightJson, AudioData? audioData, float bpm, float njs)
    {
        var difficulty = FormatVersion(difficultyJson) switch
        {
            2 => ReadV2(difficultyJson),
            4 => ReadV4(difficultyJson, lightJson, audioData),
            _ => ReadV3(difficultyJson)
        };
        if (difficulty == null) return null;

        ObjectTiming.SetTimes(difficulty, bpm);
        ObjectTiming.SetNjs(difficulty, njs);
        return difficulty;
    }

    private static DifficultyV3? ReadV2(string json) =>
        JsonSerializer.Deserialize(json, SerializeV2Context.Default.DifficultyV2) is { } difficulty ? V2Converter.ToV3(difficulty) : null;

    private static DifficultyV3? ReadV3(string json)
    {
        var difficulty = JsonSerializer.Deserialize(json, SerializeV3Context.Default.DifficultyV3);
        if (difficulty?.Notes == null) return null;

        difficulty.SourceVersion = difficulty.Version;
        return difficulty;
    }

    private static DifficultyV3? ReadV4(string json, string? lightJson, AudioData? audioData)
    {
        var difficulty = JsonSerializer.Deserialize(json, SerializeV4Context.Default.DifficultyV4);
        if (difficulty?.colorNotes == null) return null;

        var lighting = string.IsNullOrEmpty(lightJson) ? null : JsonSerializer.Deserialize(lightJson!, SerializeV4Context.Default.Lighting);
        return V4Converter.ToV3(difficulty, audioData, lighting);
    }

    /// <summary>Major format version, from the version of the file, or from its keys when it has none.</summary>
    private static int FormatVersion(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) return 3;

        if (root.TryGetProperty("version", out var version) && version.ValueKind == JsonValueKind.String && version.GetString() is { Length: > 0 } text)
            return text[0] == '4' ? 4 : 3;

        foreach (var key in new[] { "_version", "_notes", "_events", "_obstacles" })
        {
            if (root.TryGetProperty(key, out _)) return 2;
        }
        return root.TryGetProperty("colorNotesData", out _) ? 4 : 3;
    }
}
