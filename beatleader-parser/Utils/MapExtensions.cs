using Parser.Map;
using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Grid;

namespace Parser.Utils;

/// <summary>
/// Left-right mirroring of a map in place, like the game's left handed option. See <see cref="ChiralitySupport"/> for mirrored
/// copies. Columns from 1000 or -1000 are Mapping Extensions positions, in thousandths of a column.
/// </summary>
public static class MapExtensions
{
    public const int NumberOfLines = 4;

    public static void Mirror(this BeatmapV3 self)
    {
        foreach (var difficulty in self.Difficulties) difficulty.Mirror();
    }

    public static void Mirror(this DifficultySet self)
    {
        foreach (var note in self.Data.Notes)
        {
            if (note.Color is 0 or 1) note.Mirror();
            else note.x = NumberOfLines - 1 - note.x;
        }
        foreach (var bomb in self.Data.Bombs) bomb.x = NumberOfLines - 1 - bomb.x;
        foreach (var chain in self.Data.Chains) chain.Mirror();
        foreach (var arc in self.Data.Arcs) arc.Mirror();
        foreach (var wall in self.Data.Walls) wall.Mirror();
    }

    public static void Mirror(this Note self)
    {
        Mirror((BeatmapColorGridObject)self);
        self.CutDirection = MirrorDirection(self.CutDirection);
        self.AngleOffset = -self.AngleOffset;
    }

    public static void Mirror(this BeatmapColorGridObjectWithTail self)
    {
        Mirror((BeatmapColorGridObject)self);
        self.CutDirection = MirrorDirection(self.CutDirection);
        self.TailCutDirection = MirrorDirection(self.TailCutDirection);
        self.tx = MirrorColumn(self.tx);
    }

    public static void Mirror(this BeatmapColorGridObject self)
    {
        self.Color = self.Color switch { 0 => 1, 1 => 0, var other => other };
        self.x = MirrorColumn(self.x);
    }

    public static void Mirror(this Wall self)
    {
        if (IsPrecise(self.x))
        {
            int width = self.Width < 1000 ? self.Width * 1000 : self.Width;
            self.x = (NumberOfLines - 1) * 1000 - width - self.x + 2000;
        }
        else
        {
            self.x = NumberOfLines - self.Width - self.x;
        }
    }

    public static Note.Direction horizontal_cut_transform(Note.Direction direction) => direction switch
    {
        Note.Direction.UpLeft => Note.Direction.UpRight,
        Note.Direction.DownLeft => Note.Direction.DownRight,
        Note.Direction.UpRight => Note.Direction.UpLeft,
        Note.Direction.DownRight => Note.Direction.DownLeft,
        Note.Direction.Left => Note.Direction.Right,
        Note.Direction.Right => Note.Direction.Left,
        _ => direction
    };

    private static int MirrorDirection(int direction) => (int)horizontal_cut_transform((Note.Direction)direction);

    private static int MirrorColumn(int column)
    {
        if (!IsPrecise(column)) return NumberOfLines - 1 - column;

        int mirrored = (NumberOfLines - 1) * 1000 - column;
        // Column 0 is 1000 in positive precise values and -1000 in negative ones, so going from one to the other skips 2000
        return mirrored is >= 0 and < NumberOfLines * 1000 ? mirrored + 2000 : mirrored;
    }

    private static bool IsPrecise(int column) => column is <= -1000 or >= 1000;
}
