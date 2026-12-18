using System;
using System.Collections.Generic;

namespace ConnectTheDats.Core
{
    /// <summary>
    /// The game state: a grid of dot values, 0 meaning empty. Plain C#, so every rule can be unit tested
    /// without a scene. The view layer reads it and animates the changes it reports.
    /// </summary>
    public sealed class Board
    {
        private readonly int[] _values;

        public int Rows { get; }
        public int Cols { get; }

        public Board(int rows, int cols)
        {
            if (rows < 2 || cols < 2) throw new ArgumentOutOfRangeException(nameof(rows), "A board is at least 2x2.");
            Rows = rows;
            Cols = cols;
            _values = new int[rows * cols];
        }

        public int this[GridCoord cell]
        {
            get => _values[IndexOf(cell)];
            set
            {
                if (value != 0 && !MergeRules.IsValidDotValue(value))
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Not a dot value.");
                _values[IndexOf(cell)] = value;
            }
        }

        public bool Contains(GridCoord cell) => cell.Row >= 0 && cell.Row < Rows && cell.Col >= 0 && cell.Col < Cols;

        public int IndexOf(GridCoord cell)
        {
            if (!Contains(cell)) throw new ArgumentOutOfRangeException(nameof(cell), cell, "Outside the board.");
            return cell.Row * Cols + cell.Col;
        }

        public IEnumerable<GridCoord> AllCells()
        {
            for (var row = 0; row < Rows; row++)
            for (var col = 0; col < Cols; col++)
                yield return new GridCoord(row, col);
        }

        #region Save and load

        public int[] ToArray() => (int[])_values.Clone();

        /// <summary>Loads saved values. Returns false, leaving the board unchanged, if the data does not fit this board.</summary>
        public bool TryLoad(int[] values)
        {
            if (values == null || values.Length != _values.Length) return false;
            foreach (var value in values)
            {
                if (value != 0 && !MergeRules.IsValidDotValue(value)) return false;
            }
            Array.Copy(values, _values, values.Length);
            return true;
        }

        #endregion

        #region Rules

        /// <summary>True when at least one pair of neighbouring dots (diagonals included) share a value.</summary>
        public bool HasAnyMove()
        {
            foreach (var cell in AllCells())
            {
                var value = this[cell];
                if (value == 0) continue;

                // Only look "forward" so each pair is checked once.
                if (Matches(cell.Row, cell.Col + 1, value)) return true;
                if (Matches(cell.Row + 1, cell.Col - 1, value)) return true;
                if (Matches(cell.Row + 1, cell.Col, value)) return true;
                if (Matches(cell.Row + 1, cell.Col + 1, value)) return true;
            }
            return false;
        }

        private bool Matches(int row, int col, int value)
        {
            var cell = new GridCoord(row, col);
            return Contains(cell) && this[cell] == value;
        }

        /// <summary>Empties every cell of the chain but the last, which takes <paramref name="resultValue"/>.</summary>
        public void ApplyMerge(IReadOnlyList<GridCoord> chain, int resultValue)
        {
            if (chain == null || chain.Count < 2) throw new ArgumentException("A merge needs at least two dots.", nameof(chain));
            for (var i = 0; i < chain.Count - 1; i++) this[chain[i]] = 0;
            this[chain[chain.Count - 1]] = resultValue;
        }

        /// <summary>Drops every dot down its column into the empty cells below it. Returns the moves, bottom row first.</summary>
        public List<CellMove> ApplyGravity()
        {
            var moves = new List<CellMove>();
            for (var col = 0; col < Cols; col++)
            {
                var writeRow = 0;
                for (var row = 0; row < Rows; row++)
                {
                    var from = new GridCoord(row, col);
                    var value = this[from];
                    if (value == 0) continue;

                    if (row != writeRow)
                    {
                        var to = new GridCoord(writeRow, col);
                        this[to] = value;
                        this[from] = 0;
                        moves.Add(new CellMove(from, to));
                    }
                    writeRow++;
                }
            }
            return moves;
        }

        /// <summary>Fills every empty cell with a new dot from <paramref name="spawnTable"/>.</summary>
        public List<CellSpawn> FillEmpty(SpawnTable spawnTable, Random random)
        {
            var spawns = new List<CellSpawn>();
            foreach (var cell in AllCells())
            {
                if (this[cell] != 0) continue;
                var value = spawnTable.Next(random);
                this[cell] = value;
                spawns.Add(new CellSpawn(cell, value));
            }
            return spawns;
        }

        /// <summary>
        /// Shuffles the dots until the board has a move, trying up to <paramref name="maxAttempts"/> times.
        /// Returns false if no attempt produced a move (for example every dot has a different value).
        /// </summary>
        public bool Shuffle(Random random, int maxAttempts = 100)
        {
            for (var attempt = 0; attempt < maxAttempts; attempt++)
            {
                // Fisher-Yates: every permutation is equally likely.
                for (var i = _values.Length - 1; i > 0; i--)
                {
                    var j = random.Next(i + 1);
                    (_values[i], _values[j]) = (_values[j], _values[i]);
                }
                if (HasAnyMove()) return true;
            }
            return false;
        }

        #endregion
    }
}
