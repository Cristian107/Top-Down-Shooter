using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SciFiDungeon.Core
{
    public class LevelManager : PersistentSingleton<LevelManager>
    {
        [SerializeField] private string _mainMenuSceneName = "MainMenu";
        [SerializeField] private string _missionSelectSceneName = "MissionSelect";
        [SerializeField] private LevelDefinition[] _levels;
        [SerializeField] private string[] _fallbackLevelSceneNames =
        {
            "Level_01_CrystalCaves",
            "Level_02_CaveBridge"
        };

        private Coroutine _loadRoutine;

        public event Action<LevelDefinition> LevelLoaded;

        public LevelDefinition CurrentLevel { get; private set; }
        public int CurrentLevelIndex { get; private set; } = -1;
        public bool IsLoading => _loadRoutine != null;

        protected override void OnAwake()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        protected override void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            base.OnDestroy();
        }

        public void LoadMainMenu()
        {
            CurrentLevel = null;
            CurrentLevelIndex = -1;
            LoadScene(_mainMenuSceneName, null, -1);
        }

        public void LoadMissionSelect()
        {
            CurrentLevel = null;
            CurrentLevelIndex = -1;
            LoadScene(_missionSelectSceneName, null, -1);
        }

        public void LoadFirstLevel()
        {
            if (HasConfiguredLevelDefinitions())
            {
                LoadLevel(0);
                return;
            }

            LoadFallbackLevel(0);
        }

        public void LoadNextLevel()
        {
            int nextIndex = CurrentLevelIndex + 1;
            if (CurrentLevel != null && HasConfiguredLevelDefinitions() && nextIndex >= 0 && nextIndex < _levels.Length)
            {
                LoadLevel(nextIndex);
                return;
            }

            if (HasFallbackLevels() && nextIndex >= 0 && nextIndex < _fallbackLevelSceneNames.Length)
            {
                LoadFallbackLevel(nextIndex);
                return;
            }

            LoadMainMenu();
        }

        public void ReloadCurrentLevel()
        {
            if (CurrentLevel != null && CurrentLevelIndex >= 0)
            {
                LoadLevel(CurrentLevelIndex);
                return;
            }

            LoadLevelBySceneName(SceneManager.GetActiveScene().name);
        }

        public void LoadLevel(int index)
        {
            if (!HasConfiguredLevelDefinitions())
            {
                LoadFallbackLevel(index);
                return;
            }

            if (index < 0 || index >= _levels.Length)
            {
                Debug.LogError($"Invalid level index: {index}.");
                return;
            }

            LevelDefinition level = _levels[index];
            if (level == null || !level.HasValidSceneName)
            {
                Debug.LogError($"Level at index {index} is missing a scene name.");
                return;
            }

            CurrentLevel = level;
            CurrentLevelIndex = index;
            LoadScene(level.SceneName, level, index);
        }

        public void LoadLevelBySceneName(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("Cannot load a level with an empty scene name.");
                return;
            }

            int configuredIndex = FindConfiguredLevelIndex(sceneName);
            if (configuredIndex >= 0)
            {
                LoadLevel(configuredIndex);
                return;
            }

            int fallbackIndex = FindFallbackLevelIndex(sceneName);
            if (fallbackIndex >= 0)
            {
                LoadFallbackLevel(fallbackIndex);
                return;
            }

            CurrentLevel = null;
            CurrentLevelIndex = -1;
            LoadScene(sceneName, null, -1);
        }

        private void LoadFallbackLevel(int index)
        {
            if (!HasFallbackLevels() || index < 0 || index >= _fallbackLevelSceneNames.Length)
            {
                Debug.LogError($"No fallback level scene is configured at index {index}.");
                return;
            }

            string sceneName = _fallbackLevelSceneNames[index];
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError($"Fallback level scene at index {index} is empty.");
                return;
            }

            CurrentLevel = null;
            CurrentLevelIndex = index;
            LoadScene(sceneName, null, index);
        }

        private void LoadScene(string sceneName, LevelDefinition level, int index)
        {
            if (_loadRoutine != null)
            {
                StopCoroutine(_loadRoutine);
            }

            _loadRoutine = StartCoroutine(LoadSceneRoutine(sceneName, level, index));
        }

        private IEnumerator LoadSceneRoutine(string sceneName, LevelDefinition level, int index)
        {
            GameManager.Instance?.SetState(GameState.Loading);
            UIManager.Instance?.ShowLoading(sceneName);

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null)
            {
                Debug.LogError($"Scene could not be loaded: {sceneName}");
                _loadRoutine = null;
                yield break;
            }

            while (!operation.isDone)
            {
                UIManager.Instance?.SetLoadingProgress(operation.progress);
                yield return null;
            }

            CurrentLevel = level;
            CurrentLevelIndex = index;
            _loadRoutine = null;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Time.timeScale = 1f;

            if (IsMenuScene(scene.name))
            {
                GameManager.Instance?.SetState(GameState.MainMenu);
                UIManager.Instance?.ShowMainMenu();
                AudioManager.Instance?.PlayMenuMusic();
                return;
            }

            SyncCurrentLevel(scene.name);

            GameManager.Instance?.SetState(GameState.Playing);
            UIManager.Instance?.ShowHud();
            UIManager.Instance?.SetLevel(CurrentLevel);
            AudioManager.Instance?.PlayLevelAudio(CurrentLevel);

            LevelLoaded?.Invoke(CurrentLevel);
        }

        private void SyncCurrentLevel(string sceneName)
        {
            if (CurrentLevel != null && CurrentLevel.SceneName == sceneName)
            {
                return;
            }

            int configuredIndex = FindConfiguredLevelIndex(sceneName);
            if (configuredIndex >= 0)
            {
                CurrentLevelIndex = configuredIndex;
                CurrentLevel = _levels[configuredIndex];
                return;
            }

            int fallbackIndex = FindFallbackLevelIndex(sceneName);
            if (fallbackIndex >= 0)
            {
                CurrentLevelIndex = fallbackIndex;
                CurrentLevel = null;
                return;
            }

            CurrentLevelIndex = -1;
            CurrentLevel = null;
        }

        private int FindConfiguredLevelIndex(string sceneName)
        {
            if (HasConfiguredLevelDefinitions())
            {
                for (int i = 0; i < _levels.Length; i++)
                {
                    if (_levels[i] != null && _levels[i].SceneName == sceneName)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        private int FindFallbackLevelIndex(string sceneName)
        {
            if (HasFallbackLevels())
            {
                for (int i = 0; i < _fallbackLevelSceneNames.Length; i++)
                {
                    if (_fallbackLevelSceneNames[i] == sceneName)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        private bool HasConfiguredLevelDefinitions()
        {
            return _levels != null && _levels.Length > 0;
        }

        private bool HasFallbackLevels()
        {
            return _fallbackLevelSceneNames != null && _fallbackLevelSceneNames.Length > 0;
        }

        private bool IsMenuScene(string sceneName)
        {
            return sceneName == _mainMenuSceneName || sceneName == _missionSelectSceneName;
        }
    }
}
