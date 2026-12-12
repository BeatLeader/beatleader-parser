using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Event;

public class Colorboostbeatmapevent : BeatmapObject
{
    [JsonPropertyName("o")]
    public bool On { get; set; }

    public override bool Equals(object? obj) => obj is Colorboostbeatmapevent other && base.Equals(obj) && On == other.On;

    public override int GetHashCode() => (base.GetHashCode(), On).GetHashCode();
}
