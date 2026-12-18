using UnityEngine;

namespace ConnectTheDats.Tools
{
    /// <summary>
    /// Keeps the visible width the same on every aspect ratio, so the board always fits across the screen:
    /// the orthographic size scales with height / width. Re-applies when the screen size changes.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraResizer : MonoBehaviour
    {
        [SerializeField] private float baseOrthographicSize = 8.5f;
        [SerializeField] private Vector2 referenceResolution = new Vector2(1080f, 2000f);

        private Camera _camera;
        private int _lastWidth;
        private int _lastHeight;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Update()
        {
            if (Screen.width == _lastWidth && Screen.height == _lastHeight) return;
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;

            var referenceAspect = referenceResolution.y / referenceResolution.x;
            var currentAspect = (float)Screen.height / Screen.width;
            _camera.orthographicSize = baseOrthographicSize * (currentAspect / referenceAspect);
        }
    }
}
