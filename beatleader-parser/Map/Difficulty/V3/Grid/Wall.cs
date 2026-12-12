using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Grid;

public class Wall : BeatmapGridObject
{
    [JsonPropertyName("d")]
    public float DurationInBeats { get; set; }
    [JsonIgnore]
    public float DurationInSeconds { get; set; } = 0;
    [JsonPropertyName("w")]
    public int Width { get; set; }
    [JsonPropertyName("h")]
    public int Height { get; set; }

    public override bool Equals(object? obj) => obj is Wall other && base.Equals(obj) && (DurationInBeats, Width, Height) == (other.DurationInBeats, other.Width, other.Height);

    public override int GetHashCode() => (base.GetHashCode(), DurationInBeats, Width, Height).GetHashCode();
}
