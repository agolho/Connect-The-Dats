using ConnectTheDats.Core;
using NUnit.Framework;

namespace ConnectTheDats.Tests
{
    public class LinePathTests
    {
        private Board _board;
        private LinePath _path;

        [SetUp]
        public void SetUp()
        {
            // Row 0 is the bottom row.
            // row 2:  2 2 8
            // row 1:  4 2 2
            // row 0:  2 4 2
            _board = new Board(3, 3);
            int[,] values = { { 2, 4, 2 }, { 4, 2, 2 }, { 2, 2, 8 } };
            for (var r = 0; r < 3; r++)
            for (var c = 0; c < 3; c++)
                _board[new GridCoord(r, c)] = values[r, c];
            _path = new LinePath();
        }

        private ExtendResult Extend(int row, int col) => _path.TryExtend(_board, new GridCoord(row, col), out _);

        [Test]
        public void Begin_FailsOnEmptyCell()
        {
            _board[new GridCoord(0, 0)] = 0;
            Assert.IsFalse(_path.Begin(_board, new GridCoord(0, 0)));
            Assert.IsTrue(_path.IsEmpty);
        }

        [Test]
        public void Extend_AcceptsDiagonalSameValueNeighbour()
        {
            _path.Begin(_board, new GridCoord(0, 0));
            Assert.AreEqual(ExtendResult.Added, Extend(1, 1));
            Assert.AreEqual(2, _path.Count);
        }

        [Test]
        public void Extend_RejectsDifferentValue()
        {
            _path.Begin(_board, new GridCoord(0, 0));
            Assert.AreEqual(ExtendResult.Rejected, Extend(0, 1));
        }

        [Test]
        public void Extend_RejectsCellThatIsNotANeighbour()
        {
            _path.Begin(_board, new GridCoord(0, 0));
            Assert.AreEqual(ExtendResult.Rejected, Extend(0, 2));
        }

        [Test]
        public void Extend_RejectsRevisitingAnOlderCell()
        {
            _path.Begin(_board, new GridCoord(1, 1));
            Extend(1, 2);
            Extend(0, 2);
            // (1,1) is in the chain but is not the second-to-last cell: it cannot be revisited.
            Assert.AreEqual(ExtendResult.Rejected, Extend(1, 1));
            Assert.AreEqual(3, _path.Count);
        }

        [Test]
        public void Extend_BacktracksWhenReturningToPreviousCell()
        {
            _path.Begin(_board, new GridCoord(0, 0));
            Extend(1, 1);
            Assert.AreEqual(ExtendResult.Backtracked, _path.TryExtend(_board, new GridCoord(0, 0), out var removed));
            Assert.AreEqual(new GridCoord(1, 1), removed);
            Assert.AreEqual(1, _path.Count);
        }

        [Test]
        public void ResultValue_IsTotalRoundedDownToPowerOfTwo()
        {
            _path.Begin(_board, new GridCoord(0, 0));
            Extend(1, 1);
            Extend(1, 2);
            Assert.AreEqual(4, _path.ResultValue); // 2 * 3 = 6 -> 4
            Extend(0, 2);
            Assert.AreEqual(8, _path.ResultValue); // 2 * 4 = 8
        }
    }
}
