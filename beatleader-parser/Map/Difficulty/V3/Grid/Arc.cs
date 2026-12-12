using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Grid;

public class Arc : BeatmapColorGridObjectWithTail
{
    [JsonPropertyName("mu")]
    public float Multiplier { get; set; }
    [JsonPropertyName("tmu")]
    public float TailMultiplier { get; set; }
    [JsonPropertyName("m")]
    public int AnchorMode { get; set; }

    public override bool Equals(object? obj) =>
        obj is Arc other && base.Equals(obj) &&
        (Color, CutDirection, TailInBeats, tx, ty, TailCutDirection, TailMultiplier, AnchorMode) ==
        (other.Color, other.CutDirection, other.TailInBeats, other.tx, other.ty, other.TailCutDirection, other.TailMultiplier, other.AnchorMode);

    public override int GetHashCode() => (base.GetHashCode(), Color, CutDirection, TailInBeats, tx, ty, TailCutDirection, TailMultiplier, AnchorMode).GetHashCode();

    public enum MidAnchorMode
    {
        Straight = 0,
        Clockwise = 1,
        CounterClockwise = 2
    }
}
