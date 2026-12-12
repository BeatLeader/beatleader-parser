using Parser.Json;
using Parser.Map.Difficulty.V3.Base;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Event.V3;

/// <summary>Color events of a group of lights.</summary>
public class Lightcoloreventboxgroup : BeatmapObject
{
    [JsonPropertyName("g")]
    public int Group { get; set; }
    [JsonPropertyName("e")]
    public List<E> EventBoxGroup { get; set; }

    public override bool Equals(object? obj) => obj is Lightcoloreventboxgroup other && base.Equals(obj) &&
        (Group, EventBoxGroup) ==
        (other.Group, other.EventBoxGroup);

    public override int GetHashCode() => (base.GetHashCode(), Group, EventBoxGroup).GetHashCode();
}

/// <summary>Event box: the lights it filters and how the events are spread over them.</summary>
public class E
{
    /// <summary>Lights of the group the events are for</summary>
    [JsonPropertyName("f")]
    public F Filter { get; set; }
    /// <summary>Beat distribution</summary>
    public float w { get; set; }
    /// <summary>Beat distribution type</summary>
    public int d { get; set; }
    /// <summary>Brightness distribution</summary>
    public float r { get; set; }
    /// <summary>Brightness distribution type</summary>
    public int t { get; set; }
    /// <summary>Whether the distribution affects the box's first event</summary>
    public int b { get; set; }
    /// <summary>Easing of the brightness distribution</summary>
    public int i { get; set; }
    /// <summary>Events</summary>
    public List<E1> e { get; set; }

    public override bool Equals(object? obj) => obj is E other &&
        (Filter, w, d, r, t, b, i, e) ==
        (other.Filter, other.w, other.d, other.r, other.t, other.b, other.i, other.e);

    public override int GetHashCode() => (Filter, w, d, r, t, b, i, e).GetHashCode();
}

/// <summary>Index filter: which lights of a group are used, and in which order.</summary>
public class F
{
    /// <summary>Type: 1 division, 2 step and offset</summary>
    public int f { get; set; }
    /// <summary>First parameter of the type</summary>
    public int p { get; set; }
    /// <summary>Second parameter of the type</summary>
    public int t { get; set; }
    /// <summary>Whether the order is reversed</summary>
    public int r { get; set; }
    /// <summary>Chunks</summary>
    public int c { get; set; }
    /// <summary>Random behavior</summary>
    public int n { get; set; }
    /// <summary>Random seed</summary>
    [JsonConverter(typeof(LenientIntConverter))]
    public int s { get; set; }
    /// <summary>Limit percentage</summary>
    public float l { get; set; }
    /// <summary>Limit behavior</summary>
    public int d { get; set; }

    public override bool Equals(object? obj) => obj is F other &&
        (f, p, t, r, c, n, s, l, d) ==
        (other.f, other.p, other.t, other.r, other.c, other.n, other.s, other.l, other.d);

    public override int GetHashCode() => (f, p, t, r, c, n, s, l, d).GetHashCode();
}

/// <summary>Color event.</summary>
public class E1
{
    /// <summary>Beat, from the one of the group</summary>
    public float b { get; set; }
    /// <summary>Color</summary>
    public int c { get; set; }
    /// <summary>Brightness</summary>
    public float s { get; set; }
    /// <summary>Transition: 0 instant, 1 transition, 2 extend</summary>
    public int i { get; set; }
    /// <summary>Strobe frequency</summary>
    public int f { get; set; }
    /// <summary>Strobe brightness</summary>
    public float sb { get; set; }
    /// <summary>Strobe fade</summary>
    public int sf { get; set; }

    public override bool Equals(object? obj) => obj is E1 other &&
        (b, c, s, i, f, sb, sf) ==
        (other.b, other.c, other.s, other.i, other.f, other.sb, other.sf);

    public override int GetHashCode() => (b, c, s, i, f, sb, sf).GetHashCode();
}
