using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Event;
using System;
using System.Collections.Generic;
using System.Linq;

namespace beatleader_parser.VNJS;

/// <summary>Note jump speed of maps with NJS events, which change it during the song.</summary>
public class VNJS
{
    private const float MinNjs = 0.01f;

    public float baseNjs { get; set; }
    public List<NjsEvent> njsEvents { get; set; }

    public VNJS(float baseNjs, List<NjsEvent> njsEvents)
    {
        this.baseNjs = baseNjs;
        this.njsEvents = njsEvents.OrderBy(x => x.Seconds).ToList();
    }

    /// <summary>The NJS goes from the last event to the next one with the easing of the next one. The map starts at the base NJS.</summary>
    public float NjsAtSeconds(float seconds)
    {
        var last = njsEvents.LastOrDefault(x => x.Seconds <= seconds);
        var next = njsEvents.FirstOrDefault(x => x.Seconds > seconds);
        float lastSeconds = last?.Seconds ?? 0;
        float lastDelta = last?.Delta ?? 0;

        bool isConstant = next is null || next.Easing == (int)BeatSaberEasingType.None || next.Seconds <= lastSeconds;
        if (isConstant) return Math.Max(baseNjs + lastDelta, MinNjs);

        float progress = (seconds - lastSeconds) / (next!.Seconds - lastSeconds);
        progress = Math.Min(Math.Max(progress, 0), 1);
        progress = (float)BeatSaberEasings.Ease(progress, (BeatSaberEasingType)next.Easing);
        float delta = lastDelta + progress * (next.Delta - lastDelta);
        return Math.Max(baseNjs + delta, MinNjs);
    }

    public void CalculateAllObjectNjs(List<BeatmapGridObject> objects)
    {
        foreach (var obj in objects) obj.njs = NjsAtSeconds(obj.Seconds);
    }
}
