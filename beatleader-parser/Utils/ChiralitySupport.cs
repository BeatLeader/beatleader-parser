using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Grid;
using System.Collections.Generic;

namespace Parser.Utils;

/// <summary>
/// Mirrored copies of a map for the generated modes: Horizontal (left-right), Vertical (up-down) and Inverse (both).
/// <para>flip_lines and flip_rows also mirror the positions, without them only the arrows change. With is_ME, or for arrows that
/// aren't one of the game's 9 directions, the new arrows are random and <see cref="rand"/> must be set first.</para>
/// </summary>
public class ChiralitySupport
{
    private const int NumberOfRows = 3;

    public static System.Random rand;

    public static List<Note.Direction> directions = new()
    {
        Note.Direction.Up,
        Note.Direction.Down,
        Note.Direction.Left,
        Note.Direction.Right,
        Note.Direction.UpLeft,
        Note.Direction.UpRight,
        Note.Direction.DownLeft,
        Note.Direction.DownRight,
        Note.Direction.Any
    };

    public static Dictionary<Note.Direction, Note.Direction> horizontal_cut_transform = new()
    {
        { Note.Direction.Up, Note.Direction.Up },
        { Note.Direction.Down, Note.Direction.Down },
        { Note.Direction.UpLeft, Note.Direction.UpRight },
        { Note.Direction.DownLeft, Note.Direction.DownRight },
        { Note.Direction.UpRight, Note.Direction.UpLeft },
        { Note.Direction.DownRight, Note.Direction.DownLeft },
        { Note.Direction.Left, Note.Direction.Right },
        { Note.Direction.Right, Note.Direction.Left },
        { Note.Direction.Any, Note.Direction.Any }
    };

    public static Dictionary<Note.Direction, Note.Direction> vertical_cut_transform = new()
    {
        { Note.Direction.Up, Note.Direction.Down },
        { Note.Direction.Down, Note.Direction.Up },
        { Note.Direction.UpLeft, Note.Direction.DownLeft },
        { Note.Direction.DownLeft, Note.Direction.UpLeft },
        { Note.Direction.UpRight, Note.Direction.DownRight },
        { Note.Direction.DownRight, Note.Direction.UpRight },
        { Note.Direction.Left, Note.Direction.Left },
        { Note.Direction.Right, Note.Direction.Right },
        { Note.Direction.Any, Note.Direction.Any }
    };

    public static DifficultyV3 Mirror_Horizontal(DifficultyV3 beatmapSaveData, int numberOfLines, bool flip_lines, bool remove_walls, bool is_ME) =>
        new HorizontalMirror(numberOfLines, flip_lines, is_ME).Mirror(beatmapSaveData, remove_walls);

    public static DifficultyV3 Mirror_Vertical(DifficultyV3 beatmapSaveData, bool flip_rows, bool remove_walls, bool is_ME) =>
        new VerticalMirror(NumberOfRows, flip_rows, is_ME).Mirror(beatmapSaveData, remove_walls);

    public static DifficultyV3 Mirror_Inverse(DifficultyV3 beatmapSaveData, int numberOfLines, bool flip_lines, bool flip_rows, bool remove_walls, bool is_ME) =>
        Mirror_Vertical(Mirror_Horizontal(beatmapSaveData, numberOfLines, flip_lines, remove_walls, is_ME), flip_rows, remove_walls, is_ME);

    public static Note.Direction Get_Random_Direction() => directions[rand.Next(directions.Count)];
}
