using UnityEngine;
using UnityEngine.UI;

namespace SciFiDungeon.Core
{
    public class UIManager : PersistentSingleton<UIManager>
    {
        [Header("Panels")]
        [SerializeField] private GameObject _mainMenuPanel;
        [SerializeField] private GameObject _hudPanel;
        [SerializeField] private GameObject _pauseMenuPanel;
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private GameObject _loadingPanel;

        [Header("HUD")]
        [SerializeField] private Text _levelTitleText;
        [SerializeField] private Text _objectiveText;

        [Header("Loading")]
        [SerializeField] private Text _loadingText;
        [SerializeField] private Slider _loadingSlider;

        protected override void OnAwake()
        {
            HideAllPanels();
        }

        public void ShowMainMenu()
        {
            ShowOnly(_mainMenuPanel);
        }

        public void ShowHud()
        {
            ShowOnly(_hudPanel);
        }

        public void ShowPauseMenu()
        {
            SetPanel(_pauseMenuPanel, true);
        }

        public void ShowGameOver()
        {
            ShowOnly(_gameOverPanel);
        }

        public void ShowLoading(string sceneName)
        {
            ShowOnly(_loadingPanel);

            if (_loadingText != null)
            {
                _loadingText.text = $"Loading {sceneName}...";
            }

            SetLoadingProgress(0f);
        }

        public void SetLoadingProgress(float progress)
        {
            if (_loadingSlider != null)
            {
                _loadingSlider.value = Mathf.Clamp01(progress / 0.9f);
            }
        }

        public void SetLevel(LevelDefinition level)
        {
            if (_levelTitleText != null)
            {
                _levelTitleText.text = level != null ? level.DisplayName : string.Empty;
            }

            if (_objectiveText != null)
            {
                _objectiveText.text = level != null ? level.Objective : string.Empty;
            }
        }

        public void HideAllPanels()
        {
            SetPanel(_mainMenuPanel, false);
            SetPanel(_hudPanel, false);
            SetPanel(_pauseMenuPanel, false);
            SetPanel(_gameOverPanel, false);
            SetPanel(_loadingPanel, false);
        }

        private void ShowOnly(GameObject panel)
        {
            HideAllPanels();
            SetPanel(panel, true);
        }

        private void SetPanel(GameObject panel, bool visible)
        {
            if (panel != null)
            {
                panel.SetActive(visible);
            }
        }
    }
}
