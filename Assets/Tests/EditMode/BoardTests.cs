using System;
using System.Linq;
using ConnectTheDats.Core;
using NUnit.Framework;

namespace ConnectTheDats.Tests
{
    public class BoardTests
    {
        /// <summary>Builds a board from rows written top row first, the way it looks on screen.</summary>
        private static Board FromRows(params int[][] rowsTopFirst)
        {
            var board = new Board(rowsTopFirst.Length, rowsTopFirst[0].Length);
            for (var i = 0; i < rowsTopFirst.Length; i++)
            {
                var row = rowsTopFirst.Length - 1 - i;
                for (var col = 0; col < rowsTopFirst[i].Length; col++)
                    board[new GridCoord(row, col)] = rowsTopFirst[i][col];
            }
            return board;
        }

        [Test]
        public void HasAnyMove_FindsDiagonalPair()
        {
            var board = FromRows(
                new[] { 2, 4 },
                new[] { 8, 2 });
            Assert.IsTrue(board.HasAnyMove());
        }

        [Test]
        public void HasAnyMove_FindsAntiDiagonalPair()
        {
            var board = FromRows(
                new[] { 2, 4 },
                new[] { 4, 8 });
            Assert.IsTrue(board.HasAnyMove());
        }

        [Test]
        public void HasAnyMove_FalseWhenNoNeighboursMatch()
        {
            var board = FromRows(
                new[] { 2, 4, 2 },
                new[] { 8, 16, 8 },
                new[] { 2, 4, 2 });
            Assert.IsFalse(board.HasAnyMove());
        }

        [Test]
        public void ApplyMerge_EmptiesChainAndSetsLastCell()
        {
            var board = FromRows(
                new[] { 2, 2 },
                new[] { 2, 8 });
            var chain = new[] { new GridCoord(1, 0), new GridCoord(1, 1), new GridCoord(0, 0) };

            board.ApplyMerge(chain, 4);

            Assert.AreEqual(0, board[new GridCoord(1, 0)]);
            Assert.AreEqual(0, board[new GridCoord(1, 1)]);
            Assert.AreEqual(4, board[new GridCoord(0, 0)]);
            Assert.AreEqual(8, board[new GridCoord(0, 1)]);
        }

        [Test]
        public void ApplyGravity_DropsDotsIntoGapsAndReportsMoves()
        {
            var board = FromRows(
                new[] { 8, 0 },
                new[] { 0, 4 },
                new[] { 2, 0 });

            var moves = board.ApplyGravity();

            Assert.AreEqual(2, board[new GridCoord(0, 0)]);
            Assert.AreEqual(8, board[new GridCoord(1, 0)]);
            Assert.AreEqual(0, board[new GridCoord(2, 0)]);
            Assert.AreEqual(4, board[new GridCoord(0, 1)]);
            Assert.AreEqual(0, board[new GridCoord(1, 1)]);

            CollectionAssert.AreEquivalent(
                new[] { "(2,0)->(1,0)", "(1,1)->(0,1)" },
                moves.Select(m => m.ToString()).ToArray());
        }

        [Test]
        public void FillEmpty_FillsOnlyEmptyCells()
        {
            var board = FromRows(
                new[] { 0, 4 },
                new[] { 0, 8 });

            var spawns = board.FillEmpty(new SpawnTable(new[] { 1f }), new Random(1));

            Assert.AreEqual(2, spawns.Count);
            Assert.IsTrue(board.AllCells().All(c => board[c] != 0));
            Assert.AreEqual(4, board[new GridCoord(1, 1)]);
            Assert.AreEqual(8, board[new GridCoord(0, 1)]);
        }

        [Test]
        public void Shuffle_KeepsTheSameValuesAndLeavesAMove()
        {
            var board = FromRows(
                new[] { 2, 4, 2 },
                new[] { 8, 16, 8 },
                new[] { 2, 4, 2 });
            var before = board.ToArray().OrderBy(v => v).ToArray();

            Assert.IsTrue(board.Shuffle(new Random(42)));
            Assert.IsTrue(board.HasAnyMove());
            CollectionAssert.AreEqual(before, board.ToArray().OrderBy(v => v).ToArray());
        }

        [Test]
        public void Shuffle_WorksOnNonSquareBoards()
        {
            var board = new Board(3, 5);
            foreach (var cell in board.AllCells()) board[cell] = 2 << ((cell.Row + cell.Col) % 3);
            var before = board.ToArray().OrderBy(v => v).ToArray();

            board.Shuffle(new Random(7));

            CollectionAssert.AreEqual(before, board.ToArray().OrderBy(v => v).ToArray());
        }

        [Test]
        public void Shuffle_ReturnsFalseWhenNoArrangementHasAMove()
        {
            var board = FromRows(
                new[] { 2, 4 },
                new[] { 8, 16 });
            Assert.IsFalse(board.Shuffle(new Random(1), maxAttempts: 10));
        }

        [Test]
        public void TryLoad_RejectsWrongSizeAndBadValues()
        {
            var board = new Board(2, 2);
            Assert.IsFalse(board.TryLoad(new[] { 2, 2, 2 }));
            Assert.IsFalse(board.TryLoad(new[] { 2, 2, 2, 3 }));
            Assert.IsTrue(board.TryLoad(new[] { 2, 4, 0, 8 }));
            Assert.AreEqual(8, board[new GridCoord(1, 1)]);
        }
    }
}
