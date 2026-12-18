using ConnectTheDats.Core;
using UnityEngine;

namespace ConnectTheDats.Game
{
    /// <summary>
    /// Maps between board cells and positions under <see cref="Root"/>. The board is centred on the root,
    /// row 0 at the bottom. Hit testing is plain arithmetic: no colliders, no physics raycasts.
    /// </summary>
    public sealed class BoardLayout
    {
        public Transform Root { get; }
        public int Rows { get; }
        public int Cols { get; }
        public float Spacing { get; }

        public BoardLayout(Transform root, int rows, int cols, float spacing)
        {
            Root = root;
            Rows = rows;
            Cols = cols;
            Spacing = spacing;
        }

        public Vector3 LocalPosition(GridCoord cell)
        {
            var x = (cell.Col - (Cols - 1) * 0.5f) * Spacing;
            var y = (cell.Row - (Rows - 1) * 0.5f) * Spacing;
            return new Vector3(x, y, 0f);
        }

        public Vector3 WorldPosition(GridCoord cell) => Root.TransformPoint(LocalPosition(cell));

        public Vector2 WorldToLocal(Vector3 world) => Root.InverseTransformPoint(world);

        /// <summary>
        /// Finds the cell whose centre is within <paramref name="radius"/> (in local units) of <paramref name="local"/>.
        /// </summary>
        public bool TryGetCell(Vector2 local, float radius, out GridCoord cell)
        {
            var col = Mathf.RoundToInt(local.x / Spacing + (Cols - 1) * 0.5f);
            var row = Mathf.RoundToInt(local.y / Spacing + (Rows - 1) * 0.5f);
            cell = new GridCoord(row, col);

            if (row < 0 || row >= Rows || col < 0 || col >= Cols) return false;
            return ((Vector2)LocalPosition(cell) - local).sqrMagnitude <= radius * radius;
        }
    }
}
