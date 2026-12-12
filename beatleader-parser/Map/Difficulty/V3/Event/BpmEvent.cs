using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Event;

public class BpmEvent : BeatmapObject
{
    [JsonPropertyName("m")]
    public float Bpm { get; set; }

    public override bool Equals(object? obj) => obj is BpmEvent other && base.Equals(obj) && Bpm == other.Bpm;

    public override int GetHashCode() => (base.GetHashCode(), Bpm).GetHashCode();
}
