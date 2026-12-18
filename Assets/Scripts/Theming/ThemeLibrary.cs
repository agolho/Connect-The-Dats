using System.Collections.Generic;
using UnityEngine;

namespace ConnectTheDats.Theming
{
    /// <summary>The themes the player can pick from, in the order the theme button cycles through them.</summary>
    [CreateAssetMenu(fileName = "ThemeLibrary", menuName = "Connect The Dats/Theme Library")]
    public sealed class ThemeLibrary : ScriptableObject
    {
        [SerializeField] private ThemeData[] themes = new ThemeData[0];

        public IReadOnlyList<ThemeData> Themes => themes;
        public int Count => themes.Length;

        public int IndexOf(string themeName)
        {
            for (var i = 0; i < themes.Length; i++)
            {
                if (themes[i] != null && themes[i].name == themeName) return i;
            }
            return -1;
        }
    }
}
