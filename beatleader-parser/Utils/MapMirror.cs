using Parser.Map.Difficulty.V3.Base;
using Parser.Map.Difficulty.V3.Grid;
using System.Collections.Generic;
using System.Linq;

namespace Parser.Utils;

/// <summary>Makes a mirrored copy of a difficulty for <see cref="ChiralitySupport"/>.</summary>
internal abstract class MapMirror
{
    protected readonly int Lanes;
    protected readonly bool FlipPositions;
    private readonly bool randomDirections;

    /// <param name="lanes">Number of columns or rows</param>
    /// <param name="flipPositions">Mirrors the positions too, not only the arrows</param>
    /// <param name="randomDirections">Replaces every arrow by a random one</param>
    protected MapMirror(int lanes, bool flipPositions, bool randomDirections)
    {
        Lanes = lanes;
        FlipPositions = flipPositions;
        this.randomDirections = randomDirections;
    }

    protected abstract Dictionary<Note.Direction, Note.Direction> MirroredDirections { get; }

    protected abstract void MirrorHead(BeatmapColorGridObject obj);
    protected abstract void MirrorTail(BeatmapColorGridObjectWithTail obj);
    protected abstract void FlipBomb(Bomb bomb);
    protected abstract void FlipWall(Wall wall);
    protected abstract void SwapEnds(Chain chain, List<Note> notes);

    public DifficultyV3 Mirror(DifficultyV3 original, bool removeWalls)
    {
        var mirrored = original.ShallowCopy();
        mirrored.Notes = original.Notes.Select(MirrorNote).ToList();
        mirrored.Bombs = original.Bombs.Select(MirrorBomb).ToList();
        mirrored.Walls = removeWalls ? new() : original.Walls.Select(MirrorWall).ToList();
        mirrored.Arcs = original.Arcs.Select(MirrorArc).ToList();
        mirrored.Chains = original.Chains.Select(chain => MirrorChain(chain, mirrored.Notes)).ToList();
        return mirrored;
    }

    private Note MirrorNote(Note original)
    {
        var note = Copy(original);
        MirrorHead(note);
        note.CutDirection = MirrorDirection(original.CutDirection);
        return note;
    }

    private Bomb MirrorBomb(Bomb original)
    {
        var bomb = Copy(original);
        if (FlipPositions) FlipBomb(bomb);
        return bomb;
    }

    private Wall MirrorWall(Wall original)
    {
        var wall = Copy(original);
        if (FlipPositions) FlipWall(wall);
        return wall;
    }

    private Arc MirrorArc(Arc original)
    {
        var arc = Copy(original);
        MirrorHead(arc);
        MirrorTail(arc);
        arc.CutDirection = MirrorDirection(original.CutDirection);
        arc.TailCutDirection = MirrorDirection(original.TailCutDirection);
        return arc;
    }

    private Chain MirrorChain(Chain original, List<Note> mirroredNotes)
    {
        var chain = Copy(original);
        MirrorHead(chain);
        MirrorTail(chain);
        chain.CutDirection = MirrorDirection(original.CutDirection);

        // The links must stay in the direction of the arrow, so the chain starts from the other side when the arrow changes
        if (chain.CutDirection != original.CutDirection) SwapEnds(chain, mirroredNotes);
        return chain;
    }

    private int MirrorDirection(int direction)
    {
        bool isKnown = MirroredDirections.TryGetValue((Note.Direction)direction, out var mirrored);
        return (int)(isKnown && !randomDirections ? mirrored : ChiralitySupport.Get_Random_Direction());
    }

    protected int MirrorPosition(int position)
    {
        if (IsPrecise(position)) return position / 1000 - 1;
        return FlipPositions ? Lanes - 1 - position : position;
    }

    /// <summary>Position on the axis that isn't mirrored, without the precision of Mapping Extensions.</summary>
    protected static int SamePosition(int position) => position is >= 500 or <= -500 ? position / 1000 : position;

    protected static bool IsPrecise(int position) => position is >= 1000 or <= -1000;

    // The custom position is removed, as it would still be the original one
    private static T Copy<T>(T original) where T : BeatmapGridObject
    {
        var copy = (T)original.ShallowCopy();
        copy.customData = null;
        return copy;
    }
}

/// <summary>Left-right. Flipped notes also change color.</summary>
internal class HorizontalMirror : MapMirror
{
    public HorizontalMirror(int columns, bool flipPositions, bool randomDirections) : base(columns, flipPositions, randomDirections) { }

    protected override Dictionary<Note.Direction, Note.Direction> MirroredDirections => ChiralitySupport.horizontal_cut_transform;

    protected override void MirrorHead(BeatmapColorGridObject obj)
    {
        bool isPrecise = IsPrecise(obj.x) || (obj is BeatmapColorGridObjectWithTail { tx: var tx } && IsPrecise(tx));
        if (FlipPositions && !isPrecise)
            obj.Color = (int)(obj.Color == (int)Note.Type.Red ? Note.Type.Blue : Note.Type.Red);
        obj.x = MirrorPosition(obj.x);
        obj.y = SamePosition(obj.y);
    }

    protected override void MirrorTail(BeatmapColorGridObjectWithTail obj)
    {
        obj.tx = MirrorPosition(obj.tx);
        obj.ty = SamePosition(obj.ty);
    }

    protected override void FlipBomb(Bomb bomb) => bomb.x = Lanes - 1 - bomb.x;

    protected override void FlipWall(Wall wall) => wall.x = Lanes - wall.Width - wall.x;

    protected override void SwapEnds(Chain chain, List<Note> notes)
    {
        foreach (var head in notes.Where(note => note.x == chain.x && note.y == chain.y && note.Beats == chain.Beats)) head.x = chain.tx;
        (chain.x, chain.tx) = (chain.tx, chain.x);
    }
}

/// <summary>Up-down. Flipped walls are emptied, a wall hanging from the top can't become one on the ground.</summary>
internal class VerticalMirror : MapMirror
{
    public VerticalMirror(int rows, bool flipPositions, bool randomDirections) : base(rows, flipPositions, randomDirections) { }

    protected override Dictionary<Note.Direction, Note.Direction> MirroredDirections => ChiralitySupport.vertical_cut_transform;

    protected override void MirrorHead(BeatmapColorGridObject obj)
    {
        obj.x = SamePosition(obj.x);
        obj.y = MirrorPosition(obj.y);
    }

    protected override void MirrorTail(BeatmapColorGridObjectWithTail obj)
    {
        obj.tx = SamePosition(obj.tx);
        obj.ty = MirrorPosition(obj.ty);
    }

    protected override void FlipBomb(Bomb bomb) => bomb.y = Lanes - 1 - bomb.y;

    protected override void FlipWall(Wall wall)
    {
        wall.x = wall.y = wall.Width = wall.Height = 0;
        wall.DurationInBeats = wall.DurationInSeconds = 0;
    }

    protected override void SwapEnds(Chain chain, List<Note> notes)
    {
        foreach (var head in notes.Where(note => note.x == chain.x && note.y == chain.y && note.Beats == chain.Beats)) head.y = chain.ty;
        (chain.y, chain.ty) = (chain.ty, chain.y);
    }
}
