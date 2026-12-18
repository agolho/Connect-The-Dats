using ConnectTheDats.Core;
using UnityEngine;

namespace ConnectTheDats.Theming
{
    /// <summary>
    /// How dots look: a colour per value tier and, optionally, a sprite per tier. Tier 0 is the value 2,
    /// tier 1 is 4, and so on. A theme without sprites shows the numbers instead.
    /// Colours cycle when there are more tiers than colours; sprites stop at the last one.
    /// </summary>
    [CreateAssetMenu(fileName = "Theme", menuName = "Connect The Dats/Theme")]
    public sealed class ThemeData : ScriptableObject
    {
        [SerializeField] private string displayName = "Theme";

        [Tooltip("Colour per value tier: 2, 4, 8 ... Cycles when the values run past the end.")]
        [SerializeField] private Color[] valueColors = { Color.white };

        [Tooltip("Optional sprite per value tier. Leave empty to show numbers.")]
        [SerializeField] private Sprite[] valueSprites = new Sprite[0];

        [Tooltip("Show the number under the sprite as well.")]
        [SerializeField] private bool showNumbersWithSprites;

        [SerializeField] private Color backgroundColor = new Color(0.886f, 0.992f, 0.946f);

        public string DisplayName => displayName;
        public Color BackgroundColor => backgroundColor;
        public bool UsesSprites => valueSprites != null && valueSprites.Length > 0;
        public bool ShowNumbers => !UsesSprites || showNumbersWithSprites;

        public Color GetColor(int value)
        {
            if (valueColors == null || valueColors.Length == 0) return Color.white;
            return valueColors[MergeRules.TierOf(value) % valueColors.Length];
        }

        /// <summary>The sprite for a value, or null when this theme shows numbers.</summary>
        public Sprite GetSprite(int value)
        {
            if (!UsesSprites) return null;
            var tier = Mathf.Min(MergeRules.TierOf(value), valueSprites.Length - 1);
            return valueSprites[tier];
        }
    }
}
