using Parser.Map.Difficulty.V2.Base;
using Parser.Map.Difficulty.V2.Event;
using Parser.Map.Difficulty.V2.Grid;
using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Event;
using Parser.Map.Difficulty.V3.Grid;
using System;
using V2Note = Parser.Map.Difficulty.V2.Grid.Note;
using V3Note = Parser.Map.Difficulty.V3.Grid.Note;

namespace Parser.Conversion;

internal static class V2Converter
{
    private const int EarlyRotationEvent = 14;
    private const int LateRotationEvent = 15;
    private const int BpmChangeEvent = 100;

    private static readonly int[] RotationDegrees = { -60, -45, -30, -15, 15, 30, 45, 60 };

    public static DifficultyV3 ToV3(DifficultyV2 v2)
    {
        DifficultyV3 v3 = new() { Version = "3.0.0", SourceVersion = v2._version };

        foreach (var note in v2._notes)
        {
            if (note._type is 0 or 1) v3.Notes.Add(ToNote(note));
            else if (note._type == 3) v3.Bombs.Add(ToBomb(note));
        }
        foreach (var obstacle in v2._obstacles) v3.Walls.Add(ToWall(obstacle));
        foreach (var slider in v2._sliders) v3.Arcs.Add(ToArc(slider));
        foreach (var ev in v2._events)
        {
            switch (ev._type)
            {
                case EarlyRotationEvent or LateRotationEvent:
                    v3.Rotations.Add(ToRotation(ev));
                    break;
                case BpmChangeEvent:
                    v3.bpmEvents.Add(new() { Beats = ev._time, Bpm = ev._floatValue });
                    break;
                default:
                    v3.Lights.Add(new() { Beats = ev._time, Type = ev._type, Value = ev._value, f = ev._floatValue });
                    break;
            }
        }
        return v3;
    }

    private static V3Note ToNote(V2Note note) => new()
    {
        Beats = note._time,
        x = note._lineIndex,
        y = note._lineLayer,
        Color = note._type,
        CutDirection = note._cutDirection,
        customData = ToCustomData(note._customData)
    };

    private static Bomb ToBomb(V2Note note) => new()
    {
        Beats = note._time,
        x = note._lineIndex,
        y = note._lineLayer,
        customData = ToCustomData(note._customData)
    };

    private static GridObjectCustomData? ToCustomData(NoteCustomData? data) =>
        data == null ? null : new() { coordinates = data._position };

    private static Wall ToWall(Obstacle obstacle)
    {
        var (y, height) = WallRows(obstacle._type);
        return new()
        {
            Beats = obstacle._time,
            DurationInBeats = obstacle._duration,
            x = obstacle._lineIndex,
            y = y,
            Width = obstacle._width,
            Height = height
        };
    }

    /// <summary>
    /// V2 walls have a type instead of a position and a height: 0 is a full wall, 1 a crouch wall, and higher ones are Mapping
    /// Extensions walls, which have both in their type. Those are kept precise in the V3 way, 1000 + rows * 1000.
    /// </summary>
    private static (int Y, int Height) WallRows(int type)
    {
        const int FullHeight = 5;
        if (type < 0) return (0, 0);
        if (type == 0) return (0, FullHeight);
        if (type == 1) return (2, 3);
        if (type < 1000) return PreciseRows(type / 750f * 5, FullHeight);
        if (type <= 4000) return PreciseRows(0, (type - 1000) / 1000f * 5);

        float value = type - 4001;
        return PreciseRows(value % 1000 / 1000f * 1.35f * 5, value / 1000f / 1000f * 5);
    }

    private static (int Y, int Height) PreciseRows(float y, float height) =>
        ((int)Math.Round(1000 + y * 1000), (int)Math.Round(1000 + height * 1000));

    private static Arc ToArc(Slider slider) => new()
    {
        Color = slider.colorType,
        Beats = slider._headTime,
        x = slider._headLineIndex,
        y = slider._headLineLayer,
        CutDirection = slider._headCutDirection,
        Multiplier = slider._headControlPointLengthMultiplier,
        TailInBeats = slider._tailTime,
        tx = slider._tailLineIndex,
        ty = slider._tailLineLayer,
        TailCutDirection = slider._tailCutDirection,
        TailMultiplier = slider._tailControlPointLengthMultiplier,
        AnchorMode = slider._sliderMidAnchorMode,
        customData = slider._customData == null ? null : new()
        {
            coordinates = slider._customData._position,
            tailCoordinates = slider._customData._tailPosition
        }
    };

    /// <summary>
    /// Early rotations turn the objects on their beat, late ones only what comes after. The value is an index in the degrees
    /// table, or 1000 to 1720 for a Mapping Extensions rotation of value - 1360 degrees.
    /// </summary>
    private static RotationEvent ToRotation(Events ev) => new()
    {
        Beats = ev._time,
        Event = (int)(ev._type == LateRotationEvent ? RotationEvent.EventType.Late : RotationEvent.EventType.Early),
        Rotation = ev._value is >= 1000 and <= 1720
            ? ev._value - 1360
            : RotationDegrees[Math.Min(Math.Max(ev._value, 0), RotationDegrees.Length - 1)]
    };
}
