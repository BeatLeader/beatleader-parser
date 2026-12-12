using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Grid;

public class Chain : BeatmapColorGridObjectWithTail
{
    [JsonPropertyName("sc")]
    public int SliceCount { get; set; } = 8;
    [JsonPropertyName("s")]
    public float Squish { get; set; } = 1f;

    public override bool Equals(object? obj) =>
        obj is Chain other && base.Equals(obj) &&
        (Color, CutDirection, TailInBeats, tx, ty, SliceCount, Squish) ==
        (other.Color, other.CutDirection, other.TailInBeats, other.tx, other.ty, other.SliceCount, other.Squish);

    public override int GetHashCode() => (base.GetHashCode(), Color, CutDirection, TailInBeats, tx, ty, SliceCount, Squish).GetHashCode();
}
