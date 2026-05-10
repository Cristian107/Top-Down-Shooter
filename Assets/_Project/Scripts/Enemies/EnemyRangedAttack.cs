using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    [SerializeField] private EnemyBase _enemy;
    [SerializeField] private EnemyData _data;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private float _fallbackProjectileVisualRotationOffset = -90f;

    private float _nextAttackTime;

    private void Awake()
    {
        if (_enemy == null)
            _enemy = GetComponent<EnemyBase>();
    }

    private void Update()
    {
        if (_enemy == null || _data == null || _enemy.IsDead || !_enemy.HasTarget)
            return;

        if (_data.AttackType != EnemyAttackType.Ranged
            && _data.AttackType != EnemyAttackType.Hybrid)
            return;

        if (Time.time < _nextAttackTime
            || !_enemy.IsTargetInRange(_data.AttackRange)
            || !_enemy.HasLineOfSight())
            return;

        _nextAttackTime = Time.time + _data.AttackCooldown;
        Fire();
    }

    public void Initialize(EnemyBase enemy, EnemyData data)
    {
        _enemy = enemy;
        _data = data;
    }

    private void Fire()
    {
        if (_enemy.Target == null)
            return;

        PlayAttackSound();

        Vector2 start = GetSpawnPosition();
        Vector2 direction = ((Vector2)_enemy.Target.position - start).normalized;

        if (_data.ProjectileSpread > 0f)
        {
            float angle = Random.Range(-_data.ProjectileSpread, _data.ProjectileSpread);
            direction = Quaternion.Euler(0f, 0f, angle) * direction;
        }

        if (_data.ProjectilePrefab != null)
        {
            SpawnProjectile(start, direction);
            return;
        }

        FireHitscan(start, direction);
    }

    private Vector2 GetSpawnPosition()
    {
        if (_muzzlePoint != null)
            return _muzzlePoint.position;

        Vector2 facing = _enemy.Target != null
            ? ((Vector2)_enemy.Target.position - (Vector2)transform.position).normalized
            : Vector2.right;

        Vector2 offset = facing * _data.ProjectileSpawnOffset.x + Vector2.up * _data.ProjectileSpawnOffset.y;
        return (Vector2)transform.position + offset;
    }

    private void SpawnProjectile(Vector2 start, Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        GameObject projectile = Instantiate(_data.ProjectilePrefab, start, Quaternion.Euler(0f, 0f, angle + _fallbackProjectileVisualRotationOffset));

        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = direction * _data.ProjectileSpeed;
        }

        foreach (SpriteRenderer renderer in projectile.GetComponentsInChildren<SpriteRenderer>())
            renderer.sortingOrder = Mathf.Max(renderer.sortingOrder, 35);

        ProjectileDamage projectileDamage = projectile.GetComponent<ProjectileDamage>();
        if (projectileDamage != null)
        {
            projectileDamage.Init(
                owner: transform.root.gameObject,
                damage: _data.Damage,
                enemyLayers: _data.TargetLayers,
                wallLayers: _data.ObstacleLayers,
                maxPierceCount: 1,
                impactEffects: null,
                lifetime: _data.ProjectileLifetime
            );
        }
        else
        {
            Destroy(projectile, _data.ProjectileLifetime);
        }
    }

    private void FireHitscan(Vector2 start, Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(start, direction, _data.AttackRange, _data.TargetLayers | _data.ObstacleLayers);
        if (hit.collider == null || ((_data.ObstacleLayers.value & (1 << hit.collider.gameObject.layer)) != 0))
            return;

        IDamageable damageable = GetDamageableTarget(hit.collider.transform);
        if (damageable != null && !damageable.IsDead)
            damageable.TakeDamage(_data.Damage, gameObject);
    }

    private void PlayAttackSound()
    {
        if (_data.AttackSound != null)
            AudioSource.PlayClipAtPoint(_data.AttackSound, transform.position);
    }

    private static IDamageable GetDamageableTarget(Transform target)
    {
        if (target == null)
            return null;

        PlayerHealth playerHealth = target.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
            return playerHealth;

        return target.GetComponentInParent<IDamageable>();
    }
}
