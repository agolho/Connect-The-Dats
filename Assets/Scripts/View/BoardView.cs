using System.Collections;
using System.Collections.Generic;
using ConnectTheDats.Core;
using ConnectTheDats.Game;
using ConnectTheDats.Theming;
using DG.Tweening;
using UnityEngine;

namespace ConnectTheDats.View
{
    /// <summary>
    /// Shows a <see cref="Board"/> as dots and animates the changes the board reports.
    /// It never decides anything: the game controller changes the board, then asks this to catch up.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private DotView dotPrefab;
        [Tooltip("Parent of the dots. The board is laid out centred on it.")]
        [SerializeField] private RectTransform dotRoot;

        [Header("Timing")]
        [SerializeField] private float mergeTime = 0.12f;
        [SerializeField] private float fallTime = 0.12f;
        [SerializeField] private float spawnTime = 0.2f;
        [SerializeField] private float shuffleTime = 0.2f;

        public RectTransform DotRoot => dotRoot;

        private BoardLayout _layout;
        private ThemeData _theme;
        private DotView[] _dots = new DotView[0];

        public void Build(Board board, BoardLayout layout, ThemeData theme)
        {
            _layout = layout;
            _theme = theme;

            foreach (var dot in _dots)
            {
                if (dot != null) Destroy(dot.gameObject);
            }

            _dots = new DotView[board.Rows * board.Cols];
            foreach (var cell in board.AllCells())
            {
                if (board[cell] != 0) Spawn(board, cell, board[cell]).PopIn(spawnTime);
            }
        }

        public void SetTheme(ThemeData theme)
        {
            _theme = theme;
            foreach (var dot in _dots)
            {
                if (dot != null) dot.SetValue(dot.Value, theme);
            }
        }

        public void SetHighlighted(Board board, GridCoord cell, bool highlighted)
        {
            var dot = _dots[board.IndexOf(cell)];
            if (dot != null) dot.SetHighlighted(highlighted);
        }

        /// <summary>Slides the chain into its last dot, then shows the merged value there.</summary>
        public IEnumerator AnimateMerge(Board board, IReadOnlyList<GridCoord> chain, int resultValue)
        {
            var target = chain[chain.Count - 1];
            var targetDot = _dots[board.IndexOf(target)];
            var targetPosition = _layout.WorldPosition(target);

            // Draw the target first so the incoming dots slide over it.
            targetDot.transform.SetAsFirstSibling();
            targetDot.SetHighlighted(false);

            for (var i = 0; i < chain.Count - 1; i++)
            {
                var index = board.IndexOf(chain[i]);
                var dot = _dots[index];
                _dots[index] = null;
                dot.SetHighlighted(false);
                dot.MoveTo(targetPosition, mergeTime, Ease.InQuad).OnComplete(() => Destroy(dot.gameObject));
            }

            yield return new WaitForSeconds(mergeTime);

            targetDot.SetValue(resultValue, _theme);
            targetDot.Emphasise();
        }

        public IEnumerator AnimateGravity(Board board, IReadOnlyList<CellMove> moves)
        {
            if (moves.Count == 0) yield break;

            // Moves come bottom row first, so each target slot is already free when its dot arrives.
            foreach (var move in moves)
            {
                var dot = _dots[board.IndexOf(move.From)];
                _dots[board.IndexOf(move.From)] = null;
                _dots[board.IndexOf(move.To)] = dot;
                dot.MoveTo(_layout.WorldPosition(move.To), fallTime, Ease.InQuad).OnComplete(dot.Land);
            }

            yield return new WaitForSeconds(fallTime);
        }

        public IEnumerator AnimateSpawns(Board board, IReadOnlyList<CellSpawn> spawns)
        {
            if (spawns.Count == 0) yield break;
            foreach (var spawn in spawns) Spawn(board, spawn.Cell, spawn.Value).PopIn(spawnTime);
            yield return new WaitForSeconds(spawnTime);
        }

        /// <summary>Pops every dot out, then rebuilds from the (already shuffled) board.</summary>
        public IEnumerator AnimateShuffle(Board board)
        {
            foreach (var dot in _dots)
            {
                if (dot != null) dot.PopOut(shuffleTime);
            }
            yield return new WaitForSeconds(shuffleTime);

            Build(board, _layout, _theme);
            yield return new WaitForSeconds(spawnTime);
        }

        private DotView Spawn(Board board, GridCoord cell, int value)
        {
            var dot = Instantiate(dotPrefab, dotRoot);
            dot.name = $"Dot {cell}";
            dot.transform.localPosition = _layout.LocalPosition(cell);
            dot.SetValue(value, _theme);
            _dots[board.IndexOf(cell)] = dot;
            return dot;
        }
    }
}
