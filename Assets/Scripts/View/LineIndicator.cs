using ConnectTheDats.Theming;
using UnityEngine;

namespace ConnectTheDats.View
{
    /// <summary>The preview above the board of what the current chain will merge into.</summary>
    public sealed class LineIndicator : MonoBehaviour
    {
        [SerializeField] private ValueBadge badge;

        public void Show(int value, ThemeData theme)
        {
            gameObject.SetActive(true);
            badge.Show(value, theme);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
