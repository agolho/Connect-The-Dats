using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ConnectTheDats.UI
{
    /// <summary>
    /// Buttons and the reset prompt. It only reports what the player asked for; the game controller decides
    /// what happens, so this has no reference back to it.
    /// </summary>
    public sealed class UIManager : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button resetButton;
        [SerializeField] private Button resetYesButton;
        [SerializeField] private Button resetNoButton;
        [SerializeField] private Button promptCloseButton;
        [SerializeField] private Button shuffleButton;
        [SerializeField] private Button themeButton;

        [Header("Screens")]
        [SerializeField] private GameObject resetPromptScreen;

        public event Action ResetConfirmed;
        public event Action ShuffleRequested;
        public event Action ThemeRequested;
        /// <summary>Raised with true when a prompt opens and false when it closes. The board ignores input meanwhile.</summary>
        public event Action<bool> ModalChanged;

        public bool IsModalOpen => resetPromptScreen.activeSelf;

        private void Awake()
        {
            resetButton.onClick.AddListener(() => SetPromptOpen(true));
            resetNoButton.onClick.AddListener(() => SetPromptOpen(false));
            promptCloseButton.onClick.AddListener(() => SetPromptOpen(false));
            resetYesButton.onClick.AddListener(() =>
            {
                SetPromptOpen(false);
                ResetConfirmed?.Invoke();
            });
            shuffleButton.onClick.AddListener(() => ShuffleRequested?.Invoke());
            if (themeButton != null) themeButton.onClick.AddListener(() => ThemeRequested?.Invoke());

            resetPromptScreen.SetActive(false);
            shuffleButton.gameObject.SetActive(false);
        }

        public void SetShuffleVisible(bool visible)
        {
            if (shuffleButton.gameObject.activeSelf == visible) return;
            shuffleButton.gameObject.SetActive(visible);
            if (!visible) return;

            shuffleButton.transform.DOComplete();
            shuffleButton.transform.DOPunchScale(Vector3.one * 0.1f, 0.5f, 10, 1);
        }

        private void SetPromptOpen(bool open)
        {
            resetPromptScreen.SetActive(open);
            ModalChanged?.Invoke(open);
        }
    }
}
