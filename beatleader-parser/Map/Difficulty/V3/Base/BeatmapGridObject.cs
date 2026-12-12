using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Base;

public class BeatmapGridObject : BeatmapObject
{
    [JsonPropertyName("x")]
    public int x { get; set; }
    [JsonPropertyName("y")]
    public int y { get; set; }
    [JsonIgnore]
    public float njs { get; set; }
    [JsonPropertyName("customData")]
    [JsonConverter(typeof(GridObjectCustomDataConverter))]
    public virtual GridObjectCustomData? customData { get; set; }

    public override bool Equals(object? obj) => obj is BeatmapGridObject other && base.Equals(obj) && (x, y) == (other.x, other.y);

    public override int GetHashCode() => (base.GetHashCode(), x, y).GetHashCode();
}
