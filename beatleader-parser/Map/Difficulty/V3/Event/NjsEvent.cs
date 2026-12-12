using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Event;

public class NjsEvent : BeatmapObject
{
    [JsonPropertyName("d")]
    public float Delta { get; set; }
    [JsonPropertyName("p")]
    public int UsePrevious { get; set; }
    [JsonPropertyName("e")]
    public int Easing { get; set; }

    public override bool Equals(object? obj) => obj is NjsEvent other && base.Equals(obj) && (Delta, UsePrevious, Easing) == (other.Delta, other.UsePrevious, other.Easing);

    public override int GetHashCode() => (base.GetHashCode(), Delta, UsePrevious, Easing).GetHashCode();
}
