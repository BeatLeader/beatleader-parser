using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Grid;
using System.Collections.Generic;
using System.Linq;

namespace Parser.Utils;

/// <summary>Finds the arcs and chains connected to the notes of a difficulty: same beat, color and position.</summary>
internal class NoteConnections
{
    private readonly DifficultyV3 difficulty;
    private readonly ILookup<float, Arc> arcsByHead;
    private readonly ILookup<float, Arc> arcsByTail;
    private readonly ILookup<float, Chain> chainsByHead;

    public NoteConnections(DifficultyV3 difficulty)
    {
        this.difficulty = difficulty;
        arcsByHead = difficulty.Arcs.ToLookup(arc => arc.BpmTime);
        arcsByTail = difficulty.Arcs.ToLookup(arc => arc.TailBpmTime);
        chainsByHead = difficulty.Chains.ToLookup(chain => chain.BpmTime);
    }

    public IEnumerable<Note> ScoredNotes => difficulty.Notes.Where(note => (Note.Type)note.Color is Note.Type.Red or Note.Type.Blue);

    public ScoringType TypeOf(Note note)
    {
        bool isChainHead = chainsByHead[note.BpmTime].Any(chain => StartsOn(chain, note));
        bool isArcHead = arcsByHead[note.BpmTime].Any(arc => StartsOn(arc, note));
        bool isArcTail = arcsByTail[note.BpmTime].Any(arc => arc.Color == note.Color && arc.tx == note.x && arc.ty == note.y);

        return (isChainHead, isArcHead, isArcTail) switch
        {
            (true, true, true) => ScoringType.ChainHeadArcHeadArcTail,
            (true, true, false) => ScoringType.ChainHeadArcHead,
            (true, false, true) => ScoringType.ChainHeadArcTail,
            (true, false, false) => ScoringType.ChainHead,
            (false, true, true) => ScoringType.ArcHeadArcTail,
            (false, true, false) => ScoringType.ArcHead,
            (false, false, true) => ScoringType.ArcTail,
            _ => ScoringType.Normal
        };
    }

    /// <summary>The links of every chain, spread evenly from its head (which is a note and not counted here) to its tail.</summary>
    public IEnumerable<(float Time, ScoringType Type)> ScoredChainLinks()
    {
        foreach (var chain in difficulty.Chains)
        {
            for (int link = 1; link < chain.SliceCount; link++)
            {
                float progress = (float)link / (chain.SliceCount - 1);
                float seconds = chain.Seconds + (chain.TailInSeconds - chain.Seconds) * progress;
                float beat = chain.Beats + (chain.TailInBeats - chain.Beats) * progress;
                bool isArcHead = arcsByHead[beat].Any(arc => StartsOn(arc, chain));
                yield return (seconds, isArcHead ? ScoringType.ChainLinkArcHead : ScoringType.ChainLink);
            }
        }
    }

    private static bool StartsOn(BeatmapColorGridObject connection, BeatmapColorGridObject note) =>
        connection.Color == note.Color && connection.x == note.x && connection.y == note.y;
}
