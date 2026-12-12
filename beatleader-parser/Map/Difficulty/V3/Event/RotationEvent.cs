using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Event;

public class RotationEvent : BeatmapObject
{
    [JsonPropertyName("e")]
    public int Event { get; set; }
    [JsonPropertyName("r")]
    public float Rotation { get; set; }

    public override bool Equals(object? obj) => obj is RotationEvent other && base.Equals(obj) && (Event, Rotation) == (other.Event, other.Rotation);

    public override int GetHashCode() => (base.GetHashCode(), Event, Rotation).GetHashCode();

    public enum EventType
    {
        Early = 0,
        Late = 1
    }
}
