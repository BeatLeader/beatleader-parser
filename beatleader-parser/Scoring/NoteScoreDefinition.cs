namespace Parser.Utils;

/// <summary>
/// Points of the parts of a cut. Parts with a minimum above 0 are given whatever the swing, like the swing after a note that
/// starts an arc.
/// </summary>
public class NoteScoreDefinition
{
    public readonly int maxCenterDistanceCutScore;
    public readonly int minBeforeCutScore;
    public readonly int maxBeforeCutScore;
    public readonly int minAfterCutScore;
    public readonly int maxAfterCutScore;
    public readonly int fixedCutScore;

    public int maxCutScore => maxCenterDistanceCutScore + maxBeforeCutScore + maxAfterCutScore + fixedCutScore;

    public int executionOrder => maxCutScore;

    public NoteScoreDefinition(
        int maxCenterDistanceCutScore,
        int minBeforeCutScore,
        int maxBeforeCutScore,
        int minAfterCutScore,
        int maxAfterCutScore,
        int fixedCutScore)
    {
        this.maxCenterDistanceCutScore = maxCenterDistanceCutScore;
        this.minBeforeCutScore = minBeforeCutScore;
        this.maxBeforeCutScore = maxBeforeCutScore;
        this.minAfterCutScore = minAfterCutScore;
        this.maxAfterCutScore = maxAfterCutScore;
        this.fixedCutScore = fixedCutScore;
    }
}
