namespace Parser.Map.Difficulty.V3.Event;

public class Customdata
{
    public float[] color { get; set; }
    public float rotation { get; set; }
    public float prop { get; set; }
    public float speed { get; set; }
    public float step { get; set; }

    public int[] lightID { get; set; }
    public int direction { get; set; }
    public bool lockRotation { get; set; }
    public string lerpType { get; set; }
    public string easing { get; set; }

    public override bool Equals(object? obj) => obj is Customdata other &&
        (color, rotation, prop, speed, step, lightID, direction, lockRotation, lerpType, easing) ==
        (other.color, other.rotation, other.prop, other.speed, other.step, other.lightID, other.direction, other.lockRotation, other.lerpType, other.easing);

    public override int GetHashCode() => (color, rotation, prop, speed, step, lightID, direction, lockRotation, lerpType, easing).GetHashCode();
}
