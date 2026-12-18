using System.Collections.Generic;

namespace ConnectTheDats.Core
{
    public enum ExtendResult
    {
        /// <summary>The cell cannot join the chain; nothing changed.</summary>
        Rejected,
        /// <summary>The cell was added to the end of the chain.</summary>
        Added,
        /// <summary>The cell was the second-to-last one, so the last cell was removed.</summary>
        Backtracked,
    }

    /// <summary>The chain the player is dragging: same-value, neighbouring dots, each used once.</summary>
    public sealed class LinePath
    {
        private readonly List<GridCoord> _cells = new List<GridCoord>();

        public IReadOnlyList<GridCoord> Cells => _cells;
        public int Count => _cells.Count;
        public bool IsEmpty => _cells.Count == 0;
        public int Value { get; private set; }
        public GridCoord Last => _cells[_cells.Count - 1];

        /// <summary>What the chain would merge into right now.</summary>
        public int ResultValue => IsEmpty ? 0 : MergeRules.ResultValue(Value, Count);

        /// <summary>Starts a chain on <paramref name="cell"/>. Fails on an empty cell.</summary>
        public bool Begin(Board board, GridCoord cell)
        {
            Clear();
            if (!board.Contains(cell) || board[cell] == 0) return false;
            Value = board[cell];
            _cells.Add(cell);
            return true;
        }

        /// <param name="removed">The cell taken off the end, when the result is <see cref="ExtendResult.Backtracked"/>.</param>
        public ExtendResult TryExtend(Board board, GridCoord cell, out GridCoord removed)
        {
            removed = default;
            if (IsEmpty || !board.Contains(cell) || cell == Last) return ExtendResult.Rejected;

            if (Count >= 2 && cell == _cells[Count - 2])
            {
                removed = Last;
                _cells.RemoveAt(Count - 1);
                return ExtendResult.Backtracked;
            }

            if (!cell.IsAdjacentTo(Last)) return ExtendResult.Rejected;
            if (board[cell] != Value) return ExtendResult.Rejected;
            if (_cells.Contains(cell)) return ExtendResult.Rejected;

            _cells.Add(cell);
            return ExtendResult.Added;
        }

        public void Clear()
        {
            _cells.Clear();
            Value = 0;
        }
    }
}
