using Parser.Map.Difficulty.V3.Event;
using Parser.Map.Difficulty.V3.Event.V3;
using Parser.Map.Difficulty.V4.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using static Parser.Conversion.V4Converter;

namespace Parser.Conversion;

/// <summary>The lightshow of V4 maps, which is in its own file, as V3 events.</summary>
internal static class V4LightingConverter
{
    private const int ColorGroup = 1;
    private const int RotationGroup = 2;
    private const int TranslationGroup = 3;

    public static List<Light> BasicEvents(Lighting? lighting) => OrEmpty(lighting?.basicEvents).Select(ev =>
    {
        var data = At(lighting!.basicEventsData, ev.Index);
        return new Light { Beats = ev.Beat, Type = data.Type, Value = data.Value, f = data.FloatValue };
    }).ToList();

    public static List<Colorboostbeatmapevent> ColorBoosts(Lighting? lighting) => OrEmpty(lighting?.colorBoostEvents)
        .Select(ev => new Colorboostbeatmapevent { Beats = ev.Beat, On = At(lighting!.colorBoostEventsData, ev.Index).Boost == 1 })
        .ToList();

    public static List<Lightcoloreventboxgroup> ColorGroups(Lighting? lighting) => Groups(lighting, ColorGroup)
        .Select(group => new Lightcoloreventboxgroup { Beats = group.Beat, Group = group.Group, EventBoxGroup = Boxes(group, box => ColorBox(box, lighting!)) })
        .ToList();

    public static List<Lightrotationeventboxgroup> RotationGroups(Lighting? lighting) => Groups(lighting, RotationGroup)
        .Select(group => new Lightrotationeventboxgroup { Beats = group.Beat, Group = group.Group, EventBoxGroup = Boxes(group, box => RotationBox(box, lighting!)) })
        .ToList();

    public static List<Lighttranslationeventboxgroup> TranslationGroups(Lighting? lighting) => Groups(lighting, TranslationGroup)
        .Select(group => new Lighttranslationeventboxgroup { Beats = group.Beat, Group = group.Group, EventBoxGroup = Boxes(group, box => TranslationBox(box, lighting!)) })
        .ToList();

    private static IEnumerable<EventBoxGroup> Groups(Lighting? lighting, int type) => OrEmpty(lighting?.eventBoxGroups).Where(group => group.Type == type);

    private static List<T> Boxes<T>(EventBoxGroup group, Func<EventBox, T> convert) => group.Events.Select(convert).ToList();

    private static E ColorBox(EventBox box, Lighting lighting)
    {
        var data = At(lighting.lightColorEventBoxes, box.EventBoxIndex);
        return new()
        {
            Filter = Filter(box, lighting),
            w = data.BeatDistributionValue,
            d = data.BeatDistributionType,
            r = data.BrightnessDistributionValue,
            t = data.BrightnessDistributionType,
            b = data.BrightnessDistributionAffectsFirst,
            i = data.BrightnessDistributionEasing,
            e = box.Events.Select(ev => ColorEvent(ev, lighting)).ToList()
        };
    }

    private static E1 ColorEvent(BaseEvent ev, Lighting lighting)
    {
        var data = At(lighting.lightColorEvents, ev.Index);
        return new()
        {
            b = ev.Beat,
            c = data.Color,
            s = data.Brightness,
            i = ColorTransition(data),
            f = data.StrobeFrequency,
            sb = data.StrobeBrightness,
            sf = data.StrobeFade
        };
    }

    /// <summary>V3 has 0 instant, 1 transition, 2 extend. V4 has 0 transition, 1 extend, and an easing of -1 for instant.</summary>
    private static int ColorTransition(LightColorEvent ev)
    {
        if (ev.TransitionType == 1) return 2;
        return ev.Easing == -1 ? 0 : 1;
    }

    private static E2 RotationBox(EventBox box, Lighting lighting)
    {
        var data = At(lighting.lightRotationEventBoxes, box.EventBoxIndex);
        return new()
        {
            f = Filter(box, lighting),
            w = data.BeatDistributionValue,
            d = data.BeatDistributionType,
            s = data.RotationDistributionValue,
            t = data.RotationDistributionType,
            b = data.RotationDistributionAffectsFirst,
            i = data.RotationDistributionEasing,
            a = data.Axis,
            r = data.InvertAxis,
            l = box.Events.Select(ev => RotationEvent(ev, lighting)).ToList()
        };
    }

    private static L RotationEvent(BaseEvent ev, Lighting lighting)
    {
        var data = At(lighting.lightRotationEvents, ev.Index);
        return new()
        {
            b = ev.Beat,
            r = data.Magnitude,
            o = data.Direction,
            e = data.Easing,
            l = data.LoopCount,
            p = data.TransitionType
        };
    }

    private static E3 TranslationBox(EventBox box, Lighting lighting)
    {
        var data = At(lighting.lightTranslationEventBoxes, box.EventBoxIndex);
        return new()
        {
            f = Filter(box, lighting),
            w = data.BeatDistributionValue,
            d = data.BeatDistributionType,
            s = data.GapDistributionValue,
            t = data.GapDistributionType,
            b = data.GapDistributionAffectsFirst,
            i = data.GapDistributionEasing,
            a = data.Axis,
            r = data.InvertAxis,
            l = box.Events.Select(ev => TranslationEvent(ev, lighting)).ToList()
        };
    }

    private static L1 TranslationEvent(BaseEvent ev, Lighting lighting)
    {
        var data = At(lighting.lightTranslationEvents, ev.Index);
        return new() { b = ev.Beat, p = data.TransitionType, e = data.Easing, t = data.Magnitude };
    }

    private static F Filter(EventBox box, Lighting lighting)
    {
        var data = At(lighting.indexFilters, box.FilterIndex);
        return new()
        {
            f = data.Type,
            p = data.Parameter0,
            t = data.Parameter1,
            r = data.Reverse,
            c = data.Chunks,
            n = data.RandomBehavior,
            s = data.RandomSeed,
            l = data.LimitPercent,
            d = data.LimitBehavior
        };
    }
}
