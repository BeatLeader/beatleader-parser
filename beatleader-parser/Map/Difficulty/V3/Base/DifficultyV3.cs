using Parser.Map.Difficulty.V3.Custom;
using Parser.Map.Difficulty.V3.Event;
using Parser.Map.Difficulty.V3.Event.V3;
using Parser.Map.Difficulty.V3.Grid;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Parser.Map.Difficulty.V3.Base;

public class DifficultyV3
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = "3.3.0";
    /// <summary>Version of the original file, as <see cref="Version"/> is 3.0.0 for converted V2 and V4 files.</summary>
    [JsonIgnore]
    public string? SourceVersion { get; set; }
    [JsonPropertyName("bpmEvents")]
    public List<BpmEvent> bpmEvents { get; set; } = new();
    [JsonIgnore]
    public List<NjsEvent> njsEvents { get; set; } = new();
    [JsonPropertyName("rotationEvents")]
    public List<RotationEvent> Rotations { get; set; } = new();
    [JsonPropertyName("colorNotes")]
    public List<Note> Notes { get; set; } = new();
    [JsonPropertyName("bombNotes")]
    public List<Bomb> Bombs { get; set; } = new();
    [JsonPropertyName("obstacles")]
    public List<Wall> Walls { get; set; } = new();
    [JsonPropertyName("sliders")]
    public List<Arc> Arcs { get; set; } = new();
    [JsonPropertyName("burstSliders")]
    public List<Chain> Chains { get; set; } = new();
    [JsonPropertyName("waypoints")]
    public object[] Waypoints { get; set; }
    [JsonPropertyName("basicBeatmapEvents")]
    public List<Light> Lights { get; set; } = new();
    [JsonPropertyName("colorBoostBeatmapEvents")]
    public List<Colorboostbeatmapevent> colorBoostBeatmapEvents { get; set; } = new();
    [JsonPropertyName("lightColorEventBoxGroups")]
    public List<Lightcoloreventboxgroup> lightColorEventBoxGroups { get; set; } = new();
    [JsonPropertyName("lightRotationEventBoxGroups")]
    public List<Lightrotationeventboxgroup> lightRotationEventBoxGroups { get; set; } = new();
    [JsonPropertyName("lightTranslationEventBoxGroups")]
    public List<Lighttranslationeventboxgroup> lightTranslationEventBoxGroups { get; set; } = new();
    [JsonPropertyName("basicEventTypesWithKeywords")]
    public BasicEventTypesWithKeywords basicEventTypesWithKeywords { get; set; } = new(new List<BasicEventTypesWithKeywords.BasicEventTypesForKeyword> { });
    [JsonPropertyName("useNormalEventsAsCompatibleEvents")]
    public bool useNormalEventsAsCompatibleEvents { get; set; }
    [JsonIgnore]
    public Custom.Customdata customData { get; set; }
    [JsonPropertyName("vfxEventBoxGroups")]
    public object[] vfxEventBoxGroups { get; set; }
    [JsonIgnore]
    public _Fxeventscollection _fxEventsCollection { get; set; }

    internal DifficultyV3 ShallowCopy() => (DifficultyV3)MemberwiseClone();
}
