using beatleader_parser.Timescale;
using beatleader_parser.VNJS;
using Parser.Map.Difficulty.V3.Base;
using System.Collections.Generic;
using System.Linq;

namespace Parser.Conversion;

/// <summary>Fills the values that aren't in the map files: the time and the note jump speed of every object.</summary>
internal static class ObjectTiming
{
    public static void SetTimes(DifficultyV3 difficulty, float bpm)
    {
        var timescale = Timescale.Create(bpm, difficulty.bpmEvents, 0);

        foreach (var obj in TimedObjects(difficulty))
        {
            obj.Seconds = timescale.ToRealTime(obj.Beats);
            obj.BpmTime = timescale.ToBeatTime(obj.Seconds);
        }
        foreach (var obj in difficulty.Arcs.Concat<BeatmapColorGridObjectWithTail>(difficulty.Chains))
        {
            obj.TailInSeconds = timescale.ToRealTime(obj.TailInBeats);
            obj.TailBpmTime = timescale.ToBeatTime(obj.TailInSeconds);
        }
        foreach (var wall in difficulty.Walls)
        {
            // The BPM is the one at the wall, so the duration can't be converted on its own
            wall.DurationInSeconds = timescale.ToRealTime(wall.Beats + wall.DurationInBeats) - timescale.ToRealTime(wall.Beats);
        }
    }

    public static void SetNjs(DifficultyV3 difficulty, float baseNjs) =>
        new VNJS(baseNjs, difficulty.njsEvents).CalculateAllObjectNjs(GridObjects(difficulty).ToList());

    private static IEnumerable<BeatmapObject> TimedObjects(DifficultyV3 difficulty) => GridObjects(difficulty)
        .Concat<BeatmapObject>(difficulty.Lights)
        .Concat(difficulty.bpmEvents)
        .Concat(difficulty.njsEvents)
        .Concat(difficulty.Rotations)
        .Concat(difficulty.colorBoostBeatmapEvents)
        .Concat(difficulty.lightColorEventBoxGroups)
        .Concat(difficulty.lightRotationEventBoxGroups)
        .Concat(difficulty.lightTranslationEventBoxGroups);

    private static IEnumerable<BeatmapGridObject> GridObjects(DifficultyV3 difficulty) => difficulty.Notes
        .Concat<BeatmapGridObject>(difficulty.Bombs)
        .Concat(difficulty.Walls)
        .Concat(difficulty.Arcs)
        .Concat(difficulty.Chains);
}
