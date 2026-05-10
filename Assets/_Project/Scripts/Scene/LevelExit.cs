using UnityEngine;

namespace SciFiDungeon.Core
{
    [RequireComponent(typeof(Collider2D))]
    public class LevelExit : MonoBehaviour
    {
        [SerializeField] private bool _loadNextLevel = true;
        [SerializeField] private bool _showLevelCompleteScreen = true;
        [SerializeField] private string _explicitSceneName;
        [SerializeField] private int _playerLayer = 6;

        private void Reset()
        {
            Collider2D trigger = GetComponent<Collider2D>();
            trigger.isTrigger = true;
        }

        public void Configure(bool loadNextLevel, bool showLevelCompleteScreen, string explicitSceneName)
        {
            _loadNextLevel = loadNextLevel;
            _showLevelCompleteScreen = showLevelCompleteScreen;
            _explicitSceneName = explicitSceneName;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer != _playerLayer)
            {
                return;
            }

            if (_showLevelCompleteScreen && GameOverManager.Instance != null)
            {
                GameOverManager.Instance.ShowLevelComplete();
                return;
            }

            AudioManager.Instance?.PlayLevelComplete();

            if (!string.IsNullOrEmpty(_explicitSceneName))
            {
                LevelManager.Instance?.LoadLevelBySceneName(_explicitSceneName);
                return;
            }

            if (_loadNextLevel)
            {
                LevelManager.Instance?.LoadNextLevel();
            }
        }
    }
}
