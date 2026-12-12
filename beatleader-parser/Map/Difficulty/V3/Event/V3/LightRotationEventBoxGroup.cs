using Parser.Map.Difficulty.V3.Base;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Event.V3;

/// <summary>Rotation events of a group of lights.</summary>
public class Lightrotationeventboxgroup : BeatmapObject
{
    [JsonPropertyName("g")]
    public int Group { get; set; }
    [JsonPropertyName("e")]
    public List<E2> EventBoxGroup { get; set; }

    public override bool Equals(object? obj) => obj is Lightrotationeventboxgroup other && base.Equals(obj) &&
        (Group, EventBoxGroup) ==
        (other.Group, other.EventBoxGroup);

    public override int GetHashCode() => (base.GetHashCode(), Group, EventBoxGroup).GetHashCode();
}

/// <summary>Event box: the lights it filters and how the events are spread over them.</summary>
public class E2
{
    /// <summary>Lights of the group the events are for</summary>
    public F f { get; set; }
    /// <summary>Beat distribution</summary>
    public float w { get; set; }
    /// <summary>Beat distribution type</summary>
    public int d { get; set; }
    /// <summary>Rotation distribution</summary>
    public float s { get; set; }
    /// <summary>Rotation distribution type</summary>
    public int t { get; set; }
    /// <summary>Whether the distribution affects the box's first event</summary>
    public int b { get; set; }
    /// <summary>Axis</summary>
    public int a { get; set; }
    /// <summary>Whether the axis is inverted</summary>
    public int r { get; set; }
    /// <summary>Easing of the rotation distribution</summary>
    public int i { get; set; }
    /// <summary>Events</summary>
    public List<L> l { get; set; }

    public override bool Equals(object? obj) => obj is E2 other &&
        (f, w, d, s, t, b, a, r, i, l) ==
        (other.f, other.w, other.d, other.s, other.t, other.b, other.a, other.r, other.i, other.l);

    public override int GetHashCode() => (f, w, d, s, t, b, a, r, i, l).GetHashCode();
}

/// <summary>Rotation event.</summary>
public class L
{
    /// <summary>Beat, from the one of the group</summary>
    public float b { get; set; }
    /// <summary>Degrees</summary>
    public float r { get; set; }
    /// <summary>Direction</summary>
    public int o { get; set; }
    /// <summary>Easing</summary>
    public int e { get; set; }
    /// <summary>Loops</summary>
    public int l { get; set; }
    /// <summary>Whether the previous value is used</summary>
    public int p { get; set; }

    public override bool Equals(object? obj) => obj is L other &&
        (b, r, o, e, l, p) ==
        (other.b, other.r, other.o, other.e, other.l, other.p);

    public override int GetHashCode() => (b, r, o, e, l, p).GetHashCode();
}
