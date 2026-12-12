using Parser.Audio.V4;
using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Event;
using Parser.Map.Difficulty.V3.Grid;
using Parser.Map.Difficulty.V4.Base;
using System.Collections.Generic;
using System.Linq;

namespace Parser.Conversion;

/// <summary>
/// V4 files store each object as a beat and the index of its values in a shared list. An index past the end of the list means
/// default values. Spawn rotations aren't converted.
/// </summary>
internal static class V4Converter
{
    public static DifficultyV3 ToV3(DifficultyV4 v4, AudioData? audioData, Lighting? lighting) => new()
    {
        Version = "3.0.0",
        SourceVersion = v4.Version,
        Notes = OrEmpty(v4.colorNotes).Select(note => ToNote(note, v4)).ToList(),
        Bombs = OrEmpty(v4.bombNotes).Select(bomb => ToBomb(bomb, v4)).ToList(),
        Walls = OrEmpty(v4.obstacles).Select(wall => ToWall(wall, v4)).ToList(),
        Arcs = OrEmpty(v4.arcs).Select(arc => ToArc(arc, v4)).ToList(),
        Chains = OrEmpty(v4.chains).Select(chain => ToChain(chain, v4)).ToList(),
        bpmEvents = OrEmpty(audioData?.bpmData).Select(region => ToBpmEvent(region, audioData!.songFrequency)).ToList(),
        njsEvents = ToNjsEvents(v4),
        Lights = V4LightingConverter.BasicEvents(lighting),
        colorBoostBeatmapEvents = V4LightingConverter.ColorBoosts(lighting),
        lightColorEventBoxGroups = V4LightingConverter.ColorGroups(lighting),
        lightRotationEventBoxGroups = V4LightingConverter.RotationGroups(lighting),
        lightTranslationEventBoxGroups = V4LightingConverter.TranslationGroups(lighting)
    };

    internal static T At<T>(List<T>? values, int index) where T : new() =>
        values != null && index < values.Count ? values[index] : new T();

    internal static IEnumerable<T> OrEmpty<T>(List<T>? values) => values ?? Enumerable.Empty<T>();

    private static Note ToNote(BaseNote note, DifficultyV4 v4)
    {
        var data = At(v4.colorNotesData, note.Index);
        return new()
        {
            Beats = note.Beat,
            x = data.X,
            y = data.Y,
            Color = data.Color,
            CutDirection = data.Direction,
            AngleOffset = data.AngleOffset,
            customData = data.customData
        };
    }

    private static Bomb ToBomb(BaseNote bomb, DifficultyV4 v4)
    {
        var data = At(v4.bombNotesData, bomb.Index);
        return new() { Beats = bomb.Beat, x = data.X, y = data.Y, customData = data.customData };
    }

    private static Wall ToWall(BaseNote wall, DifficultyV4 v4)
    {
        var data = At(v4.obstaclesData, wall.Index);
        return new()
        {
            Beats = wall.Beat,
            DurationInBeats = data.Duration,
            x = data.X,
            y = data.Y,
            Width = data.Width,
            Height = data.Height
        };
    }

    private static Arc ToArc(ArcNote arc, DifficultyV4 v4)
    {
        var data = At(v4.arcsData, arc.ArcIndex);
        var head = At(v4.colorNotesData, arc.HeadIndex);
        var tail = At(v4.colorNotesData, arc.TailIndex);
        return new()
        {
            Color = head.Color,
            Beats = arc.HeadBeat,
            x = head.X,
            y = head.Y,
            CutDirection = head.Direction,
            Multiplier = data.HeadControlPointLengthMultiplier,
            TailInBeats = arc.TailBeat,
            tx = tail.X,
            ty = tail.Y,
            TailCutDirection = tail.Direction,
            TailMultiplier = data.TailControlPointLengthMultiplier,
            AnchorMode = data.MidAnchorMode,
            customData = head.customData == null && tail.customData == null ? null : new()
            {
                coordinates = head.customData?.coordinates,
                tailCoordinates = tail.customData?.coordinates
            }
        };
    }

    private static Chain ToChain(ChainNote chain, DifficultyV4 v4)
    {
        var data = At(v4.chainsData, chain.ChainIndex);
        var head = At(v4.colorNotesData, chain.Index);
        return new()
        {
            Color = head.Color,
            Beats = chain.HeadBeat,
            x = head.X,
            y = head.Y,
            CutDirection = head.Direction,
            TailInBeats = chain.TailBeat,
            tx = data.TailX,
            ty = data.TailY,
            SliceCount = data.SliceCount,
            Squish = data.SquishFactor
        };
    }

    /// <summary>V4 has the first and last beat and audio sample of every constant BPM region instead of BPM changes.</summary>
    private static BpmEvent ToBpmEvent(BpmData region, int songFrequency)
    {
        float samples = region.endSampleIndex - region.startSampleIndex;
        return new()
        {
            Beats = region.startBeat,
            Bpm = (region.endBeat - region.startBeat) / (samples / songFrequency) * 60.0f,
            BpmChangeStartTime = (float)region.startSampleIndex / songFrequency
        };
    }

    private static List<NjsEvent> ToNjsEvents(DifficultyV4 v4)
    {
        List<NjsEvent> events = new();
        float delta = 0;
        foreach (var njsEvent in OrEmpty(v4.njsEvents).OrderBy(e => e.Beat))
        {
            var data = At(v4.njsEventData, njsEvent.Index);
            if (data.UsePrevious != 1) delta = data.Delta;
            events.Add(new() { Beats = njsEvent.Beat, Delta = delta, Easing = data.Easing });
        }
        return events;
    }
}
