using System;
using UnityEngine;

public enum EnemyKind
{
    CaveCrawler,
    CrystalSpitter,
    Brute,
    Exploder,
    Boss
}

public enum EnemyAttackType
{
    Melee,
    Ranged,
    Explode,
    Hybrid
}

[Serializable]
public class EnemyLootDrop
{
    public GameObject Prefab;
    [Range(0f, 1f)] public float Chance = 0.25f;
    [Min(1)] public int MinAmount = 1;
    [Min(1)] public int MaxAmount = 1;
}

[CreateAssetMenu(fileName = "EnemyData", menuName = "Sci-Fi Dungeon/Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private EnemyKind _kind = EnemyKind.CaveCrawler;
    [SerializeField] private EnemyAttackType _attackType = EnemyAttackType.Melee;
    [SerializeField] private string _displayName = "Cave Crawler";
    [SerializeField] private GameObject _prefab;

    [Header("Visuals")]
    [SerializeField] private Sprite _visualSprite;
    [SerializeField] private Color _visualTint = Color.white;
    [SerializeField, Min(0.1f)] private float _visualScale = 1f;

    [Header("Stats")]
    [SerializeField, Min(1f)] private float _maxHealth = 30f;
    [SerializeField, Min(0f)] private float _damage = 10f;
    [SerializeField, Min(0f)] private float _moveSpeed = 3f;
    [SerializeField, Min(0f)] private float _attackRange = 1.25f;
    [SerializeField, Min(0.05f)] private float _attackCooldown = 0.8f;
    [SerializeField, Min(0f)] private float _detectionRadius = 9f;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float _stoppingDistance = 0.75f;
    [SerializeField, Min(0f)] private float _acceleration = 20f;
    [SerializeField, Min(0f)] private float _obstacleAvoidanceDistance = 1.25f;
    [SerializeField, Min(0f)] private float _obstacleAvoidanceWeight = 1.2f;

    [Header("Ranged")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField, Min(0f)] private float _projectileSpeed = 8f;
    [SerializeField, Min(0.05f)] private float _projectileLifetime = 5f;
    [SerializeField, Range(0f, 45f)] private float _projectileSpread = 0f;
    [SerializeField] private Vector2 _projectileSpawnOffset = new Vector2(0.35f, 0f);
    [SerializeField] private bool _requiresLineOfSight = true;

    [Header("Exploder")]
    [SerializeField, Min(0f)] private float _explosionRadius = 2.5f;
    [SerializeField, Min(0f)] private float _explosionDamageMultiplier = 1f;

    [Header("Layers")]
    [SerializeField] private LayerMask _targetLayers;
    [SerializeField] private LayerMask _obstacleLayers;

    [Header("Effects")]
    [SerializeField] private GameObject _hitEffect;
    [SerializeField] private GameObject _deathEffect;
    [SerializeField] private AudioClip _attackSound;
    [SerializeField] private AudioClip _deathSound;

    [Header("Loot")]
    [SerializeField] private EnemyLootDrop[] _lootDrops = Array.Empty<EnemyLootDrop>();

    public EnemyKind Kind => _kind;
    public EnemyAttackType AttackType => _attackType;
    public string DisplayName => _displayName;
    public GameObject Prefab => _prefab;
    public Sprite VisualSprite => _visualSprite;
    public Color VisualTint => _visualTint;
    public float VisualScale => _visualScale;
    public float MaxHealth => _maxHealth;
    public float Damage => _damage;
    public float MoveSpeed => _moveSpeed;
    public float AttackRange => _attackRange;
    public float AttackCooldown => _attackCooldown;
    public float DetectionRadius => _detectionRadius;
    public float StoppingDistance => _stoppingDistance;
    public float Acceleration => _acceleration;
    public float ObstacleAvoidanceDistance => _obstacleAvoidanceDistance;
    public float ObstacleAvoidanceWeight => _obstacleAvoidanceWeight;
    public GameObject ProjectilePrefab => _projectilePrefab;
    public float ProjectileSpeed => _projectileSpeed;
    public float ProjectileLifetime => _projectileLifetime;
    public float ProjectileSpread => _projectileSpread;
    public Vector2 ProjectileSpawnOffset => _projectileSpawnOffset;
    public bool RequiresLineOfSight => _requiresLineOfSight;
    public float ExplosionRadius => _explosionRadius;
    public float ExplosionDamageMultiplier => _explosionDamageMultiplier;
    public LayerMask TargetLayers => _targetLayers;
    public LayerMask ObstacleLayers => _obstacleLayers;
    public GameObject HitEffect => _hitEffect;
    public GameObject DeathEffect => _deathEffect;
    public AudioClip AttackSound => _attackSound;
    public AudioClip DeathSound => _deathSound;
    public EnemyLootDrop[] LootDrops => _lootDrops;

    private void OnValidate()
    {
        _maxHealth = Mathf.Max(1f, _maxHealth);
        _attackCooldown = Mathf.Max(0.05f, _attackCooldown);
        _attackRange = Mathf.Max(0f, _attackRange);
        _detectionRadius = Mathf.Max(_attackRange, _detectionRadius);
        _projectileLifetime = Mathf.Max(0.05f, _projectileLifetime);
        _visualScale = Mathf.Max(0.1f, _visualScale);

        foreach (EnemyLootDrop lootDrop in _lootDrops)
        {
            if (lootDrop == null)
                continue;

            lootDrop.MinAmount = Mathf.Max(1, lootDrop.MinAmount);
            lootDrop.MaxAmount = Mathf.Max(lootDrop.MinAmount, lootDrop.MaxAmount);
        }
    }
}
