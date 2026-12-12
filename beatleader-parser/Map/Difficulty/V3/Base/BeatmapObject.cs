using System;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Base;

public class BeatmapObject : IComparable<BeatmapObject>
{
    [JsonPropertyName("b")]
    public float Beats { get; set; }
    [JsonIgnore]
    public float Seconds { get; set; } = 0f;
    [JsonIgnore]
    public float BpmTime { get; set; } = 0f;
    [JsonIgnore]
    public float BpmChangeStartTime { get; set; } = 0f;

    public override bool Equals(object? obj) => obj is BeatmapObject other && Beats == other.Beats;

    public override int GetHashCode() => Beats.GetHashCode();

    int IComparable<BeatmapObject>.CompareTo(BeatmapObject? other) => other == null ? 1 : Beats.CompareTo(other.Beats);

    internal BeatmapObject ShallowCopy() => (BeatmapObject)MemberwiseClone();
}
