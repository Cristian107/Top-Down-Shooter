using SciFiDungeon.Core;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _panel;

    private void Awake()
    {
        if (_panel == null)
            _panel = gameObject;
    }

    private void OnEnable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GameStateChanged -= HandleGameStateChanged;
    }

    public void Resume()
    {
        GameManager.Instance?.ResumeGame();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        LevelManager.Instance?.ReloadCurrentLevel();
    }

    public void ReturnToMainMenu()
    {
        GameManager.Instance?.ReturnToMainMenu();
    }

    public void QuitGame()
    {
        GameManager.Instance?.QuitGame();
    }

    private void HandleGameStateChanged(GameState previousState, GameState newState)
    {
        if (_panel != null)
            _panel.SetActive(newState == GameState.Paused);

        Cursor.visible = newState == GameState.Paused;
    }
}
