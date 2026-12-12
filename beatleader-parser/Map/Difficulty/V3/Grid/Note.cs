using Parser.Map.Difficulty.V3.Base;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Grid;

public class Note : BeatmapColorGridObject
{
    [JsonPropertyName("a")]
    public int AngleOffset { get; set; }
    [JsonPropertyName("d")]
    public int CutDirection { get; set; }

    public override bool Equals(object? obj) => obj is Note other && base.Equals(obj) && (Color, AngleOffset, CutDirection) == (other.Color, other.AngleOffset, other.CutDirection);

    public override int GetHashCode() => (base.GetHashCode(), Color, AngleOffset, CutDirection).GetHashCode();

    public enum Type
    {
        Red = 0,
        Blue = 1
    }

    public enum Direction
    {
        Up = 0,
        Down = 1,
        Left = 2,
        Right = 3,
        UpLeft = 4,
        UpRight = 5,
        DownLeft = 6,
        DownRight = 7,
        Any = 8
    }
}
