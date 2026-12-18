using ConnectTheDats.Theming;
using DG.Tweening;
using UnityEngine;

namespace ConnectTheDats.View
{
    /// <summary>One dot on the board: its badge plus the animations. Holds no game state beyond what it shows.</summary>
    public sealed class DotView : MonoBehaviour
    {
        private const float HighlightScale = 1.1f;

        [SerializeField] private ValueBadge badge;

        public int Value { get; private set; }

        // Movement and scale are tracked apart so a new scale animation never cancels a move, and the other way round.
        private Tween _move;
        private Tween _scale;

        public void SetValue(int value, ThemeData theme)
        {
            Value = value;
            badge.Show(value, theme);
        }

        public void SetHighlighted(bool highlighted)
        {
            _scale?.Kill();
            transform.localScale = Vector3.one * (highlighted ? HighlightScale : 1f);
        }

        public Tween MoveTo(Vector3 worldPosition, float duration, Ease ease = Ease.OutQuad)
        {
            _move?.Kill();
            return _move = transform.DOMove(worldPosition, duration).SetEase(ease);
        }

        public void Emphasise()
        {
            SetHighlighted(false);
            _scale = transform.DOPunchScale(Vector3.one * 0.3f, 0.25f, 1, 0f);
        }

        public void PopIn(float duration)
        {
            _scale?.Kill();
            transform.localScale = Vector3.zero;
            _scale = transform.DOScale(Vector3.one, duration).SetEase(Ease.OutBack);
        }

        public void PopOut(float duration)
        {
            _scale?.Kill();
            _scale = transform.DOScale(Vector3.zero, duration).SetEase(Ease.InBack);
        }

        /// <summary>A small squash on landing after a fall.</summary>
        public void Land()
        {
            SetHighlighted(false);
            _scale = DOTween.Sequence()
                .Append(transform.DOScale(new Vector3(1.1f, 0.85f, 1f), 0.07f))
                .Append(transform.DOScale(Vector3.one, 0.1f));
        }

        private void OnDestroy()
        {
            _move?.Kill();
            _scale?.Kill();
        }
    }
}
