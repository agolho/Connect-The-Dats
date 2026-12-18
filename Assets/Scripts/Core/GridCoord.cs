using System;

namespace ConnectTheDats.Core
{
    /// <summary>
    /// A cell position on the board. Row 0 is the bottom row, so gravity pulls towards lower rows.
    /// </summary>
    public readonly struct GridCoord : IEquatable<GridCoord>
    {
        public readonly int Row;
        public readonly int Col;

        public GridCoord(int row, int col)
        {
            Row = row;
            Col = col;
        }

        /// <summary>True for the eight surrounding cells (orthogonal and diagonal), false for itself.</summary>
        public bool IsAdjacentTo(GridCoord other)
        {
            var dr = Math.Abs(Row - other.Row);
            var dc = Math.Abs(Col - other.Col);
            return Math.Max(dr, dc) == 1;
        }

        public bool Equals(GridCoord other) => Row == other.Row && Col == other.Col;
        public override bool Equals(object obj) => obj is GridCoord other && Equals(other);
        public override int GetHashCode() => (Row * 397) ^ Col;
        public static bool operator ==(GridCoord a, GridCoord b) => a.Equals(b);
        public static bool operator !=(GridCoord a, GridCoord b) => !a.Equals(b);
        public override string ToString() => $"({Row},{Col})";
    }

    /// <summary>A dot moving from one cell to another, produced by gravity.</summary>
    public readonly struct CellMove
    {
        public readonly GridCoord From;
        public readonly GridCoord To;

        public CellMove(GridCoord from, GridCoord to)
        {
            From = from;
            To = to;
        }

        public override string ToString() => $"{From}->{To}";
    }

    /// <summary>A new dot that appeared in a previously empty cell.</summary>
    public readonly struct CellSpawn
    {
        public readonly GridCoord Cell;
        public readonly int Value;

        public CellSpawn(GridCoord cell, int value)
        {
            Cell = cell;
            Value = value;
        }
    }
}
