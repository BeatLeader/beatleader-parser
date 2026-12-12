using Parser.Json;
using Parser.Loading;
using Parser.Map;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text.Json;

namespace beatleader_parser;

/// <summary>
/// Loads Beat Saber maps of any format version into a <see cref="BeatmapV3"/>. Every method returns null when the map can't be
/// loaded, and <see cref="LastError"/> then says why.
/// </summary>
public class Parse
{
    public Exception? LastError { get; private set; }

    /// <summary>Every difficulty of an extracted map folder.</summary>
    public BeatmapV3? TryLoadPath(string folderPath) =>
        Try(() => MapLoader.Load(new FolderMapFiles(folderPath)));

    /// <summary>One difficulty of an extracted map folder.</summary>
    public BeatmapV3? TryLoadPath(string folderPath, string characteristic, string difficulty) =>
        Try(() => MapLoader.Load(new FolderMapFiles(folderPath), info => KeepOnly(info, characteristic, difficulty)));

    /// <summary>A zipped map, which must contain the song.</summary>
    public BeatmapV3? TryLoadZip(MemoryStream data) => Try(() => LoadZip(data));

    /// <summary>A zipped map from a web address.</summary>
    public BeatmapV3? TryDownloadLink(string downloadLink) => Try(() =>
    {
        using var response = WebRequest.Create(downloadLink).GetResponse();
        using var zip = response.GetResponseStream();
        return LoadZip(zip);
    });

    /// <summary>A map from the content of its files.</summary>
    public BeatmapV3? TryLoadString(List<(string filename, string json)> jsonStrings, float songLength) =>
        Try(() => MapLoader.Load(new TextMapFiles(jsonStrings, songLength)));

    /// <summary>One difficulty from the content of its files. The audio and light files are only used by V4 maps.</summary>
    public BeatmapV3? TryLoadDifficulty(string infoJson, string diffJson, string audioJson, string lightJson, float bpm, float njs, string characteristic, string difficulty) => Try(() =>
    {
        var (info, audioData) = InfoReader.Read(infoJson, _ => string.IsNullOrEmpty(audioJson)
            ? null
            : JsonSerializer.Deserialize(audioJson, SerializeV4Context.Default.AudioData));

        BeatmapV3 map = new() { Info = info };
        if (DifficultyReader.Read(diffJson, lightJson, audioData, bpm, njs) is { } data)
            map.Difficulties.Add(new(difficulty, characteristic, data, new() { _noteJumpMovementSpeed = njs }));
        return map;
    });

    private BeatmapV3? Try(Func<BeatmapV3> load)
    {
        LastError = null;
        try
        {
            return load();
        }
        catch (Exception e)
        {
            LastError = e;
            return null;
        }
    }

    private static BeatmapV3 LoadZip(Stream zip)
    {
        using var archive = new ZipArchive(zip, ZipArchiveMode.Read, leaveOpen: true);
        return MapLoader.Load(new ZipMapFiles(archive));
    }

    private static void KeepOnly(Info info, string characteristic, string difficulty)
    {
        info._difficultyBeatmapSets.RemoveAll(set => set._beatmapCharacteristicName != characteristic);
        if (!info._difficultyBeatmapSets.Any()) throw new InvalidDataException($"The map has no {characteristic} difficulty");
        foreach (var set in info._difficultyBeatmapSets) set._difficultyBeatmaps.RemoveAll(x => x._difficulty != difficulty);
    }
}
