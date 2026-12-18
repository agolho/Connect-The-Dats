using System;
using ConnectTheDats.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ConnectTheDats.Game
{
    /// <summary>
    /// The only place that reads the pointer. It turns mouse or touch movement into three board events:
    /// pressed a cell, dragged over a cell, released. It knows nothing about the game rules.
    /// </summary>
    /// <remarks>
    /// - Hit testing is arithmetic on the board layout, so there are no colliders on the cells.
    /// - The drag is sampled along the segment between frames, so a fast swipe cannot skip a cell.
    /// - Dragging uses a round hit area about the size of the dot, smaller than a cell, so a diagonal
    ///   move does not clip the orthogonal neighbours on the way.
    /// - A press that starts over UI (buttons, the reset prompt) is ignored.
    /// </remarks>
    public sealed class GridInputController : MonoBehaviour
    {
        [SerializeField] private Camera inputCamera;

        [Tooltip("Hit radius for the first press, as a fraction of the cell spacing. 0.5 covers the whole cell.")]
        [SerializeField, Range(0.2f, 0.71f)] private float pressRadius = 0.5f;

        [Tooltip("Hit radius while dragging, as a fraction of the cell spacing. Smaller makes diagonals easier.")]
        [SerializeField, Range(0.2f, 0.5f)] private float dragRadius = 0.4f;

        [Tooltip("Distance between drag samples, as a fraction of the cell spacing.")]
        [SerializeField, Range(0.05f, 0.5f)] private float sampleStep = 0.2f;

        public event Action<GridCoord> Pressed;
        public event Action<GridCoord> DraggedOver;
        public event Action Released;

        /// <summary>While false, new presses are ignored and a drag in progress is released.</summary>
        public bool InputEnabled { get; set; } = true;

        private BoardLayout _layout;
        private bool _dragging;
        private Vector2 _lastPointer;
        private GridCoord? _lastHovered;

        public void Initialise(BoardLayout layout)
        {
            _layout = layout;
            if (inputCamera == null) inputCamera = Camera.main;
        }

        private void Update()
        {
            if (_layout == null) return;

            if (!_dragging)
            {
                if (InputEnabled && Input.GetMouseButtonDown(0)) TryBeginDrag();
                return;
            }

            if (!InputEnabled || !Input.GetMouseButton(0))
            {
                EndDrag();
                return;
            }

            var pointer = PointerLocal();
            SampleSegment(_lastPointer, pointer);
            _lastPointer = pointer;
        }

        private void OnDisable()
        {
            if (_dragging) EndDrag();
        }

        private void TryBeginDrag()
        {
            if (IsPointerOverUI()) return;

            var pointer = PointerLocal();
            if (!_layout.TryGetCell(pointer, pressRadius * _layout.Spacing, out var cell)) return;

            _dragging = true;
            _lastPointer = pointer;
            _lastHovered = cell;
            Pressed?.Invoke(cell);
        }

        private void EndDrag()
        {
            _dragging = false;
            _lastHovered = null;
            Released?.Invoke();
        }

        private void SampleSegment(Vector2 from, Vector2 to)
        {
            var step = sampleStep * _layout.Spacing;
            var distance = Vector2.Distance(from, to);
            var samples = Mathf.Max(1, Mathf.CeilToInt(distance / step));

            for (var i = 1; i <= samples; i++)
            {
                var point = Vector2.Lerp(from, to, (float)i / samples);
                if (!_layout.TryGetCell(point, dragRadius * _layout.Spacing, out var cell))
                {
                    _lastHovered = null;
                    continue;
                }

                if (_lastHovered == cell) continue;
                _lastHovered = cell;
                DraggedOver?.Invoke(cell);
            }
        }

        private Vector2 PointerLocal()
        {
            var screen = Input.mousePosition;
            // Distance from the camera to the board plane, so this works for any camera position.
            screen.z = Mathf.Abs(_layout.Root.position.z - inputCamera.transform.position.z);
            return _layout.WorldToLocal(inputCamera.ScreenToWorldPoint(screen));
        }

        private static bool IsPointerOverUI()
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;
            return Input.touchCount > 0
                ? eventSystem.IsPointerOverGameObject(Input.GetTouch(0).fingerId)
                : eventSystem.IsPointerOverGameObject();
        }
    }
}
