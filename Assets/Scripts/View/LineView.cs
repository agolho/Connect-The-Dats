using System.Collections.Generic;
using UnityEngine;

namespace ConnectTheDats.View
{
    /// <summary>Draws the chain the player is dragging. Segments are pooled, not created and destroyed per move.</summary>
    public sealed class LineView : MonoBehaviour
    {
        [SerializeField] private LineSegment segmentPrefab;
        [Tooltip("Segments are placed in this transform's local space; it should line up with the board root.")]
        [SerializeField] private RectTransform segmentParent;

        private readonly List<LineSegment> _active = new List<LineSegment>();
        private readonly Stack<LineSegment> _pool = new Stack<LineSegment>();

        public void Push(Vector3 worldFrom, Vector3 worldTo, Color color)
        {
            var segment = _pool.Count > 0 ? _pool.Pop() : Instantiate(segmentPrefab, segmentParent);
            segment.gameObject.SetActive(true);
            segment.Place(segmentParent.InverseTransformPoint(worldFrom), segmentParent.InverseTransformPoint(worldTo), color);
            _active.Add(segment);
        }

        public void Pop()
        {
            if (_active.Count == 0) return;
            Release(_active[_active.Count - 1]);
            _active.RemoveAt(_active.Count - 1);
        }

        public void Clear()
        {
            foreach (var segment in _active) Release(segment);
            _active.Clear();
        }

        private void Release(LineSegment segment)
        {
            segment.gameObject.SetActive(false);
            _pool.Push(segment);
        }
    }
}
