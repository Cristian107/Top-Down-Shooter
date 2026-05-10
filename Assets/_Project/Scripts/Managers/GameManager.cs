using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SciFiDungeon.Core
{
    public enum GameState
    {
        Boot,
        MainMenu,
        Loading,
        Playing,
        Paused,
        LevelComplete,
        GameOver
    }

    public class GameManager : PersistentSingleton<GameManager>
    {
        [SerializeField] private string _mainMenuSceneName = "MainMenu";
        [SerializeField] private string _missionSelectSceneName = "MissionSelect";
        [SerializeField] private int _targetFrameRate = 120;

        public event Action<GameState, GameState> GameStateChanged;

        public GameState State { get; private set; } = GameState.Boot;
        public bool IsPaused => State == GameState.Paused;

        protected override void OnAwake()
        {
            Application.targetFrameRate = _targetFrameRate;
        }

        private void Start()
        {
            string activeScene = SceneManager.GetActiveScene().name;
            SetState(IsMenuScene(activeScene) ? GameState.MainMenu : GameState.Playing);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void StartNewGame()
        {
            if (LevelManager.Instance == null)
            {
                Debug.LogError("Cannot start a new game because LevelManager is missing.");
                return;
            }

            Time.timeScale = 1f;
            LevelManager.Instance.LoadFirstLevel();
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                PauseGame();
            }
            else if (State == GameState.Paused)
            {
                ResumeGame();
            }
        }

        public void PauseGame()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            Time.timeScale = 0f;
            SetState(GameState.Paused);
            UIManager.Instance?.ShowPauseMenu();
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused)
            {
                return;
            }

            Time.timeScale = 1f;
            SetState(GameState.Playing);
            UIManager.Instance?.ShowHud();
        }

        public void GameOver()
        {
            if (GameOverManager.Instance != null)
            {
                GameOverManager.Instance.ShowGameOver();
                return;
            }

            Time.timeScale = 0f;
            SetState(GameState.GameOver);
            UIManager.Instance?.ShowGameOver();
            AudioManager.Instance?.PlayPlayerDeath();
        }

        public void ReturnToMainMenu()
        {
            if (LevelManager.Instance == null)
            {
                Debug.LogError("Cannot return to main menu because LevelManager is missing.");
                return;
            }

            Time.timeScale = 1f;
            LevelManager.Instance.LoadMainMenu();
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void SetState(GameState newState)
        {
            if (State == newState)
            {
                return;
            }

            GameState previousState = State;
            State = newState;

            Cursor.visible = newState == GameState.Paused
                || newState == GameState.GameOver
                || newState == GameState.LevelComplete
                || newState == GameState.MainMenu;

            GameStateChanged?.Invoke(previousState, newState);
        }

        private bool IsMenuScene(string sceneName)
        {
            return sceneName == _mainMenuSceneName || sceneName == _missionSelectSceneName;
        }
    }
}
