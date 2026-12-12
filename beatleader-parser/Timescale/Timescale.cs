using Parser.Map.Difficulty.V3.Event;
using System;
using System.Collections.Generic;
using System.Linq;

namespace beatleader_parser.Timescale;

/// <summary>
/// Converts between beats and seconds in maps with BPM changes. There are three kinds of beats: the ones of the map file, which
/// follow the BPM changes ("json time"), beats at the song's constant BPM ("beat time"), and the ones of the old editor, where
/// every BPM change starts on a whole beat ("adjusted time").
/// Based on https://github.com/KivalEvan/BeatSaber-MapCheck/blob/main/src/ts/beatmap/shared/bpm.ts
/// </summary>
public class Timescale
{
    /// <summary>This timescale, for callers that use the names of the original code.</summary>
    public Timescale BPM => this;

    private readonly float songBpm;
    private readonly float songOffset;
    private readonly List<BpmChange> changes = new();

    private Timescale(float songBpm, IEnumerable<BpmEvent> bpmEvents, float songOffset)
    {
        this.songBpm = songBpm;
        this.songOffset = songOffset;

        BpmChange? previous = null;
        foreach (var bpmEvent in bpmEvents.OrderBy(e => e.Beats))
        {
            float beat = bpmEvent.Beats;
            double adjustedBeat = previous == null
                ? beat - (songOffset * songBpm) / 60 - 0.01
                : ((beat - previous.Beat) / songBpm) * previous.Bpm + previous.AdjustedBeat - 0.01;
            previous = new(beat, bpmEvent.Bpm, (float)Math.Ceiling(adjustedBeat), songBpm / bpmEvent.Bpm);
            changes.Add(previous);
        }
    }

    public static Timescale Create(float bpm, List<BpmEvent> bpmChange, float offset) => new(bpm, bpmChange, offset);

    /// <summary>Seconds of a beat.</summary>
    /// <param name="beat">The beat to convert</param>
    /// <param name="timescale">Whether the beat follows the BPM changes, false for a beat at the song's BPM</param>
    public float ToRealTime(float beat, bool timescale = true)
    {
        if (!timescale) return (beat / songBpm) * 60;

        // From the last BPM change to the first one, the beats since each change are replaced by beats at the song's BPM
        float songBeats = 0;
        for (int i = changes.Count - 1; i >= 0; i--)
        {
            var change = changes[i];
            if (beat > change.Beat)
            {
                songBeats += (beat - change.Beat) * change.Scale;
                beat = change.Beat;
            }
        }
        return ((beat + songBeats) / songBpm) * 60;
    }

    /// <summary>Beat at a time in seconds.</summary>
    /// <param name="seconds">The time to convert</param>
    /// <param name="timescale">Whether the beat should follow the BPM changes, false for a beat at the song's BPM</param>
    public float ToBeatTime(float seconds, bool timescale = false)
    {
        if (!timescale) return (seconds * songBpm) / 60;

        float scaledSeconds = 0;
        for (int i = changes.Count - 1; i >= 0; i--)
        {
            var change = changes[i];
            var changeSeconds = ToRealTime(change.Beat);
            if (seconds > changeSeconds)
            {
                scaledSeconds += (seconds - changeSeconds) / change.Scale;
                seconds = changeSeconds;
            }
        }
        return ToBeatTime(seconds + scaledSeconds);
    }

    /// <summary>Map file beat of an adjusted beat.</summary>
    public float ToJsonTime(float beat)
    {
        var change = changes.LastOrDefault(c => beat > c.AdjustedBeat);
        return change == null
            ? ToBeatTime(ToRealTime(beat, false) + songOffset)
            : ((beat - change.AdjustedBeat) / change.Bpm) * songBpm + change.Beat;
    }

    /// <summary>Adjusted beat of a map file beat.</summary>
    public float AdjustTime(float beat)
    {
        var change = changes.LastOrDefault(c => beat > c.Beat);
        return change == null ? OffsetBegone(beat) : ((beat - change.Beat) / songBpm) * change.Bpm + change.AdjustedBeat;
    }

    /// <summary>Removes the song offset from a beat.</summary>
    public float OffsetBegone(float beat) => ToBeatTime(ToRealTime(beat, false) - songOffset);

    private class BpmChange
    {
        public readonly float Beat;
        public readonly float Bpm;
        public readonly float AdjustedBeat;

        /// <summary>Beats at the song's BPM in one beat after this change.</summary>
        public readonly float Scale;

        public BpmChange(float beat, float bpm, float adjustedBeat, float scale)
        {
            Beat = beat;
            Bpm = bpm;
            AdjustedBeat = adjustedBeat;
            Scale = scale;
        }
    }
}
