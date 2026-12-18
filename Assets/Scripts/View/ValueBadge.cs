using ConnectTheDats.Core;
using ConnectTheDats.Theming;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ConnectTheDats.View
{
    /// <summary>
    /// Draws one value with the active theme: coloured disc, number or sprite, and a halo from 1K up.
    /// Shared by the dots on the board and the merge preview, so both always agree.
    /// </summary>
    public sealed class ValueBadge : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image halo;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Image icon;

        public void Show(int value, ThemeData theme)
        {
            var sprite = theme.GetSprite(value);

            background.color = theme.GetColor(value);
            halo.gameObject.SetActive(value >= 1024);

            icon.gameObject.SetActive(sprite != null);
            icon.sprite = sprite;

            label.gameObject.SetActive(theme.ShowNumbers);
            label.text = MergeRules.Format(value);
        }
    }
}
