using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class ProjectileDamage : MonoBehaviour
{
    [Header("Projectile Type")]
    [Tooltip("If true, this projectile causes an explosion on impact.")]
    [SerializeField] private bool _isExplosive = false;

    [Header("Explosion Settings")]
    [SerializeField] private float _explosionRadius = 3f;
    [SerializeField] private float _explosionDamageMultiplier = 1f;
    [SerializeField] private GameObject _explosionEffect;

    private float _damage;
    private GameObject _owner;
    private LayerMask _enemyLayers;
    private LayerMask _wallLayers;
    private int _maxPierceCount;
    private ImpactEffectSet _impactEffects;

    private int _pierceCount = 0;
    private bool _hasReportedStats;

    public void Init(
        GameObject owner,
        float damage,
        LayerMask enemyLayers,
        LayerMask wallLayers,
        int maxPierceCount,
        ImpactEffectSet impactEffects,
        float lifetime)
    {
        _owner = owner;
        _damage = damage;
        _enemyLayers = enemyLayers;
        _wallLayers = wallLayers;
        _maxPierceCount = maxPierceCount;
        _impactEffects = impactEffects;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_owner != null && other.transform.root.gameObject == _owner)
            return;

        int layer = other.gameObject.layer;

        bool hitDamageableLayer = ((1 << layer) & _enemyLayers) != 0;
        bool hitWallLayer = ((1 << layer) & _wallLayers) != 0;

        if (_isExplosive && (hitDamageableLayer || hitWallLayer))
        {
            Explode();
            return;
        }

        if (hitDamageableLayer)
        {
            IDamageable damageable = GetDamageableTarget(other.transform);
            if (damageable != null)
            {
                damageable.TakeDamage(_damage, _owner);
                ReportHitIfPlayerOwned();
            }

            SpawnImpactEffect(other.gameObject);
            _pierceCount++;

            if (_pierceCount >= _maxPierceCount)
                Destroy(gameObject);

            return;
        }

        if (hitWallLayer)
        {
            ReportMissIfPlayerOwned();
            SpawnImpactEffect(other.gameObject);
            Destroy(gameObject);
        }
    }

    private void SpawnImpactEffect(GameObject hitObject)
    {
        if (_impactEffects == null)
            return;

        var info = hitObject.GetComponentInParent<DamageableInfo>();

        CharacterType? characterType = null;
        MaterialType? materialType = null;

        if (info != null)
        {
            if (info.Kind == DamageableKind.Character)
                characterType = info.CharacterType;
            else if (info.Kind == DamageableKind.Surface)
                materialType = info.MaterialType;
        }

        GameObject effectPrefab = _impactEffects.GetEffect(characterType, materialType);

        if (effectPrefab == null)
            effectPrefab = _impactEffects.DefaultImpact;

        if (effectPrefab != null)
            Instantiate(effectPrefab, transform.position, Quaternion.identity);
    }

    private void Explode()
    {
        if (_explosionEffect != null)
            Instantiate(_explosionEffect, transform.position, Quaternion.identity);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _explosionRadius, _enemyLayers);
        foreach (var hit in hits)
        {
            IDamageable damageable = GetDamageableTarget(hit.transform);
            if (damageable != null)
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                float falloff = Mathf.Clamp01(1f - dist / _explosionRadius);
                float finalDamage = _damage * _explosionDamageMultiplier * falloff;
                damageable.TakeDamage(finalDamage, _owner);
                ReportHitIfPlayerOwned();

                SpawnImpactEffect(hit.gameObject);
            }
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (!_hasReportedStats && IsPlayerOwned())
            SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordBulletMiss();
    }

    private void ReportHitIfPlayerOwned()
    {
        if (_hasReportedStats || !IsPlayerOwned())
            return;

        _hasReportedStats = true;
        SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordBulletHit();
    }

    private void ReportMissIfPlayerOwned()
    {
        if (_hasReportedStats || !IsPlayerOwned())
            return;

        _hasReportedStats = true;
        SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordBulletMiss();
    }

    private bool IsPlayerOwned()
    {
        if (_owner == null)
            return false;

        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0 && _owner.layer == playerLayer)
            return true;

        Transform root = _owner.transform.root;
        return root.CompareTag("Player") || root.GetComponentInChildren<PlayerController>() != null;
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

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_isExplosive)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Gizmos.DrawSphere(transform.position, _explosionRadius);
        }
    }
#endif
}
