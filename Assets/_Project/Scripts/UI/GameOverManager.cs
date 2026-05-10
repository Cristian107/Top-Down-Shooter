using SciFiDungeon.Core;
using TMPro;
using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _levelCompletePanel;
    [SerializeField] private TMP_Text _gameOverTitleText;
    [SerializeField] private TMP_Text _levelCompleteTitleText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        HideAll();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        SetPanel(_levelCompletePanel, false);
        SetPanel(_gameOverPanel, true);

        if (_gameOverTitleText != null)
            _gameOverTitleText.text = "Game Over";

        Cursor.visible = true;
        GameManager.Instance?.SetState(GameState.GameOver);
        AudioManager.Instance?.PlayPlayerDeath();
    }

    public void ShowLevelComplete()
    {
        Time.timeScale = 0f;
        SetPanel(_gameOverPanel, false);
        SetPanel(_levelCompletePanel, true);

        if (_levelCompleteTitleText != null)
            _levelCompleteTitleText.text = "Level Complete";

        Cursor.visible = true;
        GameManager.Instance?.SetState(GameState.LevelComplete);
        AudioManager.Instance?.PlayLevelComplete();
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    public void ContinueToNextLevel()
    {
        Time.timeScale = 1f;
        LevelManager.Instance?.LoadNextLevel();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance?.ReturnToMainMenu();
    }

    public void QuitGame()
    {
        GameManager.Instance?.QuitGame();
    }

    public void HideAll()
    {
        SetPanel(_gameOverPanel, false);
        SetPanel(_levelCompletePanel, false);
    }

    private void SetPanel(GameObject panel, bool visible)
    {
        if (panel != null)
            panel.SetActive(visible);
    }
}
