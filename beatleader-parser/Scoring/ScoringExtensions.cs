using Parser.Map;
using System.Collections.Generic;
using System.Linq;

namespace Parser.Utils;

// Based on https://github.com/beatmaps-io/beatsaver-common-mp/blob/ccfc56bffd02dc2b08ce285eeb9be9de8646b2ba/src/commonMain/kotlin/io/beatmaps/common/beatsaber/maxScore.kt
public static class ScoringExtensions
{
    public static readonly Dictionary<ScoringType, NoteScoreDefinition?> ScoreDefinitions = new()
    {
        [ScoringType.Ignore] = null,
        [ScoringType.NoScore] = new(0, 0, 0, 0, 0, 0),
        [ScoringType.Normal] = new(15, 0, 70, 0, 30, 0),
        [ScoringType.ArcHead] = new(15, 0, 70, 30, 30, 0),
        [ScoringType.ArcTail] = new(15, 70, 70, 0, 30, 0),
        [ScoringType.ChainHead] = new(15, 0, 70, 0, 0, 0),
        [ScoringType.ChainLink] = new(0, 0, 0, 0, 0, 20),
        [ScoringType.ArcHeadArcTail] = new(15, 70, 70, 30, 30, 0),
        [ScoringType.ChainHeadArcTail] = new(15, 70, 70, 30, 30, 0),
        [ScoringType.ChainLinkArcHead] = new(0, 0, 0, 0, 0, 20),
        [ScoringType.ChainHeadArcHead] = new(15, 0, 70, 30, 30, 0),
        [ScoringType.ChainHeadArcHeadArcTail] = new(15, 70, 70, 30, 30, 0)
    };

    /// <summary>Highest possible score of a difficulty.</summary>
    public static int MaxScore(this DifficultySet self) => self.MaxScoreGraph().Select(point => point.Item2).LastOrDefault();

    /// <summary>Highest possible score after every note and chain link, with their time in seconds.</summary>
    public static List<(float, int)> MaxScoreGraph(this DifficultySet self)
    {
        var connections = new NoteConnections(self.Data);
        var cuts = connections.ScoredNotes.Select(note => (Time: note.Seconds, Type: connections.TypeOf(note)))
            .Concat(connections.ScoredChainLinks())
            .Select(cut => (cut.Time, MaxScore: ScoreDefinitions[cut.Type]!.maxCutScore))
            .OrderBy(cut => cut.Time)
            .ThenBy(cut => cut.MaxScore);

        var graph = new List<(float, int)>();
        var multiplier = new ScoreMultiplierCounter();
        var score = 0;
        foreach (var cut in cuts)
        {
            multiplier = multiplier.ProcessMultiplierEvent(MultiplierEventType.Positive);
            score += cut.MaxScore * multiplier.Multiplier;
            graph.Add((cut.Time, score));
        }
        return graph;
    }

    /// <summary>Whether a note has more than one of a chain head, an arc head and an arc tail.</summary>
    public static bool IsV3Pepega(this DifficultySet self)
    {
        var connections = new NoteConnections(self.Data);
        return connections.ScoredNotes.Any(note => connections.TypeOf(note)
            is ScoringType.ArcHeadArcTail or ScoringType.ChainHeadArcTail or ScoringType.ChainHeadArcHead or ScoringType.ChainHeadArcHeadArcTail);
    }
}
