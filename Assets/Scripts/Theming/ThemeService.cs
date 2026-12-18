using System;
using UnityEngine;

namespace ConnectTheDats.Theming
{
    /// <summary>Holds the active theme, remembers it between sessions and tells the views when it changes.</summary>
    public sealed class ThemeService : MonoBehaviour
    {
        private const string PrefsKey = "Theme";

        [SerializeField] private ThemeLibrary library;
        [Tooltip("Optional: its background colour follows the theme.")]
        [SerializeField] private Camera backgroundCamera;

        public event Action<ThemeData> Changed;

        public ThemeData Current { get; private set; }

        private int _index;

        private void Awake()
        {
            if (library == null || library.Count == 0)
            {
                Debug.LogError($"{nameof(ThemeService)} needs a {nameof(ThemeLibrary)} with at least one theme.", this);
                enabled = false;
                return;
            }

            _index = Mathf.Max(0, library.IndexOf(PlayerPrefs.GetString(PrefsKey, string.Empty)));
            Apply();
        }

        /// <summary>Switches to the next theme in the library, wrapping around.</summary>
        public void Next()
        {
            if (library == null || library.Count == 0) return;
            _index = (_index + 1) % library.Count;
            Apply();
            PlayerPrefs.SetString(PrefsKey, Current.name);
        }

        private void Apply()
        {
            Current = library.Themes[_index];
            if (backgroundCamera != null) backgroundCamera.backgroundColor = Current.BackgroundColor;
            Changed?.Invoke(Current);
        }
    }
}
