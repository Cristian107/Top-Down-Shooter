using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SciFiDungeon.Core
{
    [DefaultExecutionOrder(-500)]
    public class GameplayStatsManager : PersistentSingleton<GameplayStatsManager>
    {
        private const string FileName = "gameplay_stats.json";

        [SerializeField, Min(1f)] private float _autoSaveInterval = 10f;
        [SerializeField] private GameplayStatsData _data = new GameplayStatsData();

        private float _autoSaveTimer;
        private bool _isDirty;
        private bool _isInGameplayScene;

        public GameplayStatsData Data => _data;
        public string DatabasePath => Path.Combine(Application.persistentDataPath, FileName);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureInstance()
        {
            if (Instance != null)
                return;

            GameObject statsObject = new GameObject("GameplayStatsManager");
            statsObject.AddComponent<GameplayStatsManager>();
        }

        protected override void OnAwake()
        {
            Load();
            _data.EnemiesKilledLastSession = 0;
            _autoSaveTimer = _autoSaveInterval;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            Application.quitting += Save;
        }

        private void Start()
        {
            HandleSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            _data.TotalGameTimeSeconds += deltaTime;

            if (_isInGameplayScene)
                _data.CurrentLevelTimeSeconds += deltaTime;

            MarkDirty();
            _autoSaveTimer -= deltaTime;
            if (_autoSaveTimer <= 0f)
                Save();
        }

        protected override void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Application.quitting -= Save;

            if (Instance == this)
                Save();

            base.OnDestroy();
        }

        public void RecordWeaponShot(string weaponName)
        {
            if (string.IsNullOrWhiteSpace(weaponName))
                weaponName = "Unknown";

            WeaponUsageRecord record = GetWeaponRecord(weaponName);
            record.ShotsFired++;
            RecalculateMostUsedWeapon();
            MarkDirty();
        }

        public void RecordBulletHit()
        {
            _data.BulletsHit++;
            MarkDirty();
        }

        public void RecordBulletMiss()
        {
            _data.BulletsMissed++;
            MarkDirty();
        }

        public void RecordEnemyKilled()
        {
            _data.EnemiesKilledLastSession++;
            _data.TotalEnemiesKilled++;
            MarkDirty();
        }

        public void RecordScore(int score)
        {
            if (score <= _data.HighestScore)
                return;

            _data.HighestScore = score;
            MarkDirty();
        }

        public void Save()
        {
            if (!_isDirty)
                return;

            try
            {
                _data.LastSavedUtc = DateTime.UtcNow.ToString("O");
                string json = JsonUtility.ToJson(_data, true);
                File.WriteAllText(DatabasePath, json);
                _isDirty = false;
                _autoSaveTimer = _autoSaveInterval;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not save gameplay stats to {DatabasePath}: {exception.Message}");
            }
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(DatabasePath))
                {
                    _data = new GameplayStatsData();
                    return;
                }

                string json = File.ReadAllText(DatabasePath);
                _data = JsonUtility.FromJson<GameplayStatsData>(json) ?? new GameplayStatsData();
                _data.EnsureLists();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not load gameplay stats from {DatabasePath}: {exception.Message}");
                _data = new GameplayStatsData();
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            bool gameplayScene = IsGameplayScene(scene.name);
            if (_isInGameplayScene && !gameplayScene)
                StoreLastLevelTime();

            _isInGameplayScene = gameplayScene;

            if (gameplayScene)
            {
                _data.CurrentLevelSceneName = scene.name;
                _data.CurrentLevelTimeSeconds = 0f;
            }
            else
            {
                _data.CurrentLevelSceneName = string.Empty;
                _data.CurrentLevelTimeSeconds = 0f;
            }

            MarkDirty();
        }

        private void StoreLastLevelTime()
        {
            _data.LastLevelSceneName = _data.CurrentLevelSceneName;
            _data.LastLevelTimeSeconds = _data.CurrentLevelTimeSeconds;
        }

        private static bool IsGameplayScene(string sceneName)
        {
            return sceneName.StartsWith("Level_", StringComparison.OrdinalIgnoreCase)
                || sceneName == "TestArena";
        }

        private WeaponUsageRecord GetWeaponRecord(string weaponName)
        {
            _data.EnsureLists();

            foreach (WeaponUsageRecord record in _data.WeaponUsage)
            {
                if (record.WeaponName == weaponName)
                    return record;
            }

            WeaponUsageRecord newRecord = new WeaponUsageRecord
            {
                WeaponName = weaponName,
                ShotsFired = 0
            };

            _data.WeaponUsage.Add(newRecord);
            return newRecord;
        }

        private void RecalculateMostUsedWeapon()
        {
            string mostUsedWeapon = string.Empty;
            int mostShots = -1;

            foreach (WeaponUsageRecord record in _data.WeaponUsage)
            {
                if (record.ShotsFired <= mostShots)
                    continue;

                mostShots = record.ShotsFired;
                mostUsedWeapon = record.WeaponName;
            }

            _data.MostUsedWeapon = mostUsedWeapon;
        }

        private void MarkDirty()
        {
            _isDirty = true;
        }
    }

    [Serializable]
    public class GameplayStatsData
    {
        public string MostUsedWeapon = string.Empty;
        public List<WeaponUsageRecord> WeaponUsage = new List<WeaponUsageRecord>();
        public int BulletsHit;
        public int BulletsMissed;
        public float CurrentLevelTimeSeconds;
        public float LastLevelTimeSeconds;
        public float TotalGameTimeSeconds;
        public string CurrentLevelSceneName = string.Empty;
        public string LastLevelSceneName = string.Empty;
        public int EnemiesKilledLastSession;
        public int TotalEnemiesKilled;
        public int HighestScore;
        public string LastSavedUtc = string.Empty;

        public void EnsureLists()
        {
            WeaponUsage ??= new List<WeaponUsageRecord>();
        }
    }

    [Serializable]
    public class WeaponUsageRecord
    {
        public string WeaponName = string.Empty;
        public int ShotsFired;
    }
}
