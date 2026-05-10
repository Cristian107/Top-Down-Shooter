using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private static Sprite _fallbackEnemySprite;

    [SerializeField] private EnemyData[] _enemyPool;
    [SerializeField] private bool _autoFindSpawnPointRoot = true;
    [SerializeField] private string _spawnPointNameFilter = "EnemySpawn";
    [SerializeField] private Transform _spawnPointRoot;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private Transform _spawnedParent;

    [Header("Spawn Rules")]
    [SerializeField] private bool _spawnOnStart = true;
    [SerializeField] private bool _spawnAllPoints = true;
    [SerializeField, Min(0f)] private float _initialDelay = 0f;
    [SerializeField, Min(1)] private int _maxAlive = 6;
    [SerializeField] private bool _respawn = false;
    [SerializeField, Min(0f)] private float _respawnDelay = 8f;

    private readonly List<EnemyHealth> _aliveEnemies = new List<EnemyHealth>();

    private void Start()
    {
        BuildSpawnPointListIfNeeded();

        if (_spawnOnStart)
            StartCoroutine(SpawnInitialRoutine());
    }

    public void SpawnWave()
    {
        BuildSpawnPointListIfNeeded();
        CleanupDeadEnemies();

        if (_spawnAllPoints)
        {
            foreach (Transform spawnPoint in GetSpawnPoints())
            {
                if (_aliveEnemies.Count >= _maxAlive)
                    break;

                SpawnAt(spawnPoint);
            }
        }
        else
        {
            SpawnAt(GetRandomSpawnPoint());
        }
    }

    public EnemyBase SpawnAt(Transform spawnPoint)
    {
        EnemyData data = GetEnemyDataForSpawnPoint(spawnPoint);
        if (data == null || spawnPoint == null)
            return null;

        CleanupDeadEnemies();
        if (_aliveEnemies.Count >= _maxAlive)
            return null;

        GameObject enemyObject = CreateEnemyObject(data, spawnPoint);
        SetLayerRecursively(enemyObject, LayerMask.NameToLayer("Enemy"));
        EnsureFallbackVisual(enemyObject, data);
        EnsureDamageableInfo(enemyObject);

        EnemyBase enemy = enemyObject.GetComponent<EnemyBase>();
        if (enemy != null)
            enemy.Initialize(data);

        EnemyHealth health = enemyObject.GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.Died += HandleEnemyDied;
            _aliveEnemies.Add(health);
        }

        return enemy;
    }

    private IEnumerator SpawnInitialRoutine()
    {
        if (_initialDelay > 0f)
            yield return new WaitForSeconds(_initialDelay);

        SpawnWave();
    }

    private GameObject CreateEnemyObject(EnemyData data, Transform spawnPoint)
    {
        GameObject enemyObject;
        if (data.Prefab != null)
        {
            enemyObject = Instantiate(data.Prefab, spawnPoint.position, spawnPoint.rotation, _spawnedParent);
        }
        else
        {
            enemyObject = new GameObject(data.DisplayName);
            enemyObject.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            enemyObject.transform.SetParent(_spawnedParent);
            enemyObject.AddComponent<Rigidbody2D>();
            enemyObject.AddComponent<CircleCollider2D>();
            enemyObject.AddComponent<SpriteRenderer>();
            enemyObject.AddComponent<EnemyBase>();
            enemyObject.AddComponent<EnemyHealth>();
            enemyObject.AddComponent<EnemyMovement>();

            if (data.AttackType == EnemyAttackType.Ranged || data.AttackType == EnemyAttackType.Hybrid)
                enemyObject.AddComponent<EnemyRangedAttack>();

            if (data.AttackType == EnemyAttackType.Melee
                || data.AttackType == EnemyAttackType.Explode
                || data.AttackType == EnemyAttackType.Hybrid)
                enemyObject.AddComponent<EnemyMeleeAttack>();
        }

        return enemyObject;
    }

    private void EnsureFallbackVisual(GameObject enemyObject, EnemyData data)
    {
        SpriteRenderer spriteRenderer = enemyObject.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = enemyObject.AddComponent<SpriteRenderer>();

        if (spriteRenderer.sprite == null)
            spriteRenderer.sprite = data.VisualSprite != null ? data.VisualSprite : GetFallbackEnemySprite();

        spriteRenderer.color = data.VisualSprite != null ? data.VisualTint : GetFallbackColor(data.Kind);
        spriteRenderer.sortingOrder = Mathf.Max(spriteRenderer.sortingOrder, 20);

        if (data.VisualScale > 0f && Mathf.Abs(data.VisualScale - 1f) > 0.01f)
            enemyObject.transform.localScale = Vector3.one * data.VisualScale;
    }

    private static void EnsureDamageableInfo(GameObject enemyObject)
    {
        DamageableInfo info = enemyObject.GetComponent<DamageableInfo>();
        if (info == null)
            info = enemyObject.AddComponent<DamageableInfo>();

        info.Kind = DamageableKind.Character;
        info.CharacterType = CharacterType.Alien;
    }

    private static Sprite GetFallbackEnemySprite()
    {
        if (_fallbackEnemySprite != null)
            return _fallbackEnemySprite;

        Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point
        };

        Color32[] pixels = new Color32[16 * 16];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;

        texture.SetPixels32(pixels);
        texture.Apply();

        _fallbackEnemySprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            16f
        );

        return _fallbackEnemySprite;
    }

    private static Color GetFallbackColor(EnemyKind kind)
    {
        return kind switch
        {
            EnemyKind.CrystalSpitter => new Color(0.25f, 0.95f, 1f, 1f),
            EnemyKind.Brute => new Color(0.7f, 0.25f, 0.18f, 1f),
            EnemyKind.Exploder => new Color(1f, 0.55f, 0.1f, 1f),
            EnemyKind.Boss => new Color(0.25f, 1f, 0.45f, 1f),
            _ => new Color(0.7f, 0.85f, 0.45f, 1f)
        };
    }

    private static void SetLayerRecursively(GameObject target, int layer)
    {
        if (target == null || layer < 0)
            return;

        target.layer = layer;
        for (int i = 0; i < target.transform.childCount; i++)
            SetLayerRecursively(target.transform.GetChild(i).gameObject, layer);
    }

    private void HandleEnemyDied(EnemyHealth enemyHealth, GameObject source)
    {
        enemyHealth.Died -= HandleEnemyDied;
        _aliveEnemies.Remove(enemyHealth);

        if (WasKilledByPlayer(source))
        {
            ScoreManager.AddScore(ScoreManager.PointsPerEnemyKill);
            SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordEnemyKilled();
        }

        if (_respawn && isActiveAndEnabled)
            StartCoroutine(RespawnRoutine());
    }

    private static bool WasKilledByPlayer(GameObject source)
    {
        if (source == null)
            return false;

        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0 && source.layer == playerLayer)
            return true;

        Transform root = source.transform.root;
        return root.CompareTag("Player") || root.GetComponentInChildren<PlayerController>() != null;
    }

    private IEnumerator RespawnRoutine()
    {
        if (_respawnDelay > 0f)
            yield return new WaitForSeconds(_respawnDelay);

        SpawnAt(GetRandomSpawnPoint());
    }

    private EnemyData GetRandomEnemyData()
    {
        if (_enemyPool == null || _enemyPool.Length == 0)
            return null;

        return _enemyPool[Random.Range(0, _enemyPool.Length)];
    }

    private EnemyData GetEnemyDataForSpawnPoint(Transform spawnPoint)
    {
        if (spawnPoint == null)
            return GetRandomEnemyData();

        string lowerName = spawnPoint.name.ToLowerInvariant();

        if (lowerName.Contains("ranged") || lowerName.Contains("spitter") || lowerName.Contains("crystal"))
            return FindEnemyData(EnemyKind.CrystalSpitter, EnemyAttackType.Ranged) ?? GetRandomEnemyData();

        if (lowerName.Contains("brute") || lowerName.Contains("tank") || lowerName.Contains("finalroom"))
            return FindEnemyData(EnemyKind.Brute, EnemyAttackType.Melee) ?? GetRandomEnemyData();

        if (lowerName.Contains("crawler") || lowerName.Contains("melee") || lowerName.Contains("firstroom"))
            return FindEnemyData(EnemyKind.CaveCrawler, EnemyAttackType.Melee) ?? GetRandomEnemyData();

        return GetRandomEnemyData();
    }

    private EnemyData FindEnemyData(EnemyKind kind, EnemyAttackType attackType)
    {
        if (_enemyPool == null)
            return null;

        foreach (EnemyData data in _enemyPool)
        {
            if (data != null && data.Kind == kind)
                return data;
        }

        foreach (EnemyData data in _enemyPool)
        {
            if (data != null && data.AttackType == attackType)
                return data;
        }

        return null;
    }

    private Transform GetRandomSpawnPoint()
    {
        IReadOnlyList<Transform> spawnPoints = GetSpawnPoints();
        if (spawnPoints.Count == 0)
            return transform;

        return spawnPoints[Random.Range(0, spawnPoints.Count)];
    }

    private IReadOnlyList<Transform> GetSpawnPoints()
    {
        if (_spawnPoints != null && _spawnPoints.Length > 0)
            return _spawnPoints;

        return new[] { transform };
    }

    private void BuildSpawnPointListIfNeeded()
    {
        if (_spawnPointRoot == null && _autoFindSpawnPointRoot)
        {
            GameObject spawnRootObject = GameObject.Find("SpawnPoints");
            if (spawnRootObject != null)
                _spawnPointRoot = spawnRootObject.transform;
        }

        if ((_spawnPoints != null && _spawnPoints.Length > 0) || _spawnPointRoot == null)
            return;

        List<Transform> points = new List<Transform>();
        for (int i = 0; i < _spawnPointRoot.childCount; i++)
        {
            Transform child = _spawnPointRoot.GetChild(i);
            if (child.gameObject.activeInHierarchy && MatchesNameFilter(child))
                points.Add(child);
        }

        _spawnPoints = points.ToArray();
    }

    private bool MatchesNameFilter(Transform point)
    {
        return string.IsNullOrWhiteSpace(_spawnPointNameFilter)
            || point.name.Contains(_spawnPointNameFilter);
    }

    private void CleanupDeadEnemies()
    {
        for (int i = _aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (_aliveEnemies[i] == null || _aliveEnemies[i].IsDead)
                _aliveEnemies.RemoveAt(i);
        }
    }
}
