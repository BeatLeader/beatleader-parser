using System;

namespace Parser.Utils;

public enum MultiplierEventType
{
    Positive,
    Neutral,
    Negative
}

/// <summary>The combo multiplier: x1, x2, x4 then x8, each level needing more good cuts in a row. A mistake halves it.</summary>
public class ScoreMultiplierCounter
{
    private const int MaxMultiplier = 8;

    public int Multiplier { get; }
    public int MultiplierIncreaseProgress { get; }
    public int MultiplierIncreaseMaxProgress { get; }

    public ScoreMultiplierCounter(int multiplier = 1, int multiplierIncreaseProgress = 0, int multiplierIncreaseMaxProgress = 2)
    {
        Multiplier = multiplier;
        MultiplierIncreaseProgress = multiplierIncreaseProgress;
        MultiplierIncreaseMaxProgress = multiplierIncreaseMaxProgress;
    }

    public float NormalizedProgress() => MultiplierIncreaseProgress / (float)MultiplierIncreaseMaxProgress;

    public ScoreMultiplierCounter ProcessMultiplierEvent(MultiplierEventType type) => type switch
    {
        MultiplierEventType.Positive => AfterGoodCut(),
        MultiplierEventType.Negative => AfterMistake(),
        MultiplierEventType.Neutral => this,
        _ => throw new ArgumentOutOfRangeException(nameof(type), "Unknown MultiplierEventType")
    };

    private ScoreMultiplierCounter AfterGoodCut()
    {
        if (Multiplier >= MaxMultiplier) return this;

        bool isLevelDone = MultiplierIncreaseProgress >= MultiplierIncreaseMaxProgress - 1;
        return isLevelDone
            ? new(Multiplier * 2, 0, Multiplier * 4)
            : new(Multiplier, MultiplierIncreaseProgress + 1, MultiplierIncreaseMaxProgress);
    }

    private ScoreMultiplierCounter AfterMistake()
    {
        if (MultiplierIncreaseProgress > 0) return new(Multiplier, 0, MultiplierIncreaseMaxProgress);
        return Multiplier > 1 ? new(Multiplier / 2, MultiplierIncreaseProgress, Multiplier) : this;
    }
}
