using UnityEngine;

public class EnemyMeleeAttack : MonoBehaviour
{
    [SerializeField] private EnemyBase _enemy;
    [SerializeField] private EnemyData _data;

    private float _nextAttackTime;
    private EnemyHealth _health;

    private void Awake()
    {
        if (_enemy == null)
            _enemy = GetComponent<EnemyBase>();

        _health = GetComponent<EnemyHealth>();
    }

    private void Update()
    {
        if (_enemy == null || _data == null || _enemy.IsDead || !_enemy.HasTarget)
            return;

        if (_data.AttackType != EnemyAttackType.Melee
            && _data.AttackType != EnemyAttackType.Explode
            && _data.AttackType != EnemyAttackType.Hybrid)
            return;

        if (Time.time < _nextAttackTime || !_enemy.IsTargetInRange(_data.AttackRange))
            return;

        _nextAttackTime = Time.time + _data.AttackCooldown;

        if (_data.AttackType == EnemyAttackType.Explode)
            Explode();
        else
            DealMeleeDamage();
    }

    public void Initialize(EnemyBase enemy, EnemyData data)
    {
        _enemy = enemy;
        _data = data;
    }

    private void DealMeleeDamage()
    {
        IDamageable target = GetDamageableTarget(_enemy.Target);
        if (target == null || target.IsDead)
            return;

        PlayAttackSound();
        target.TakeDamage(_data.Damage, gameObject);
    }

    private void Explode()
    {
        PlayAttackSound();

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _data.ExplosionRadius, _data.TargetLayers);
        foreach (Collider2D hit in hits)
        {
            IDamageable damageable = GetDamageableTarget(hit.transform);
            if (damageable == null || damageable.IsDead)
                continue;

            float distance = Vector2.Distance(transform.position, hit.transform.position);
            float falloff = Mathf.Clamp01(1f - distance / Mathf.Max(_data.ExplosionRadius, 0.01f));
            float damage = _data.Damage * _data.ExplosionDamageMultiplier * Mathf.Max(0.25f, falloff);
            damageable.TakeDamage(damage, gameObject);
        }

        if (_health != null)
            _health.Kill(gameObject);
        else
            Destroy(gameObject);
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

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_data == null || _data.AttackType != EnemyAttackType.Explode)
            return;

        Gizmos.color = new Color(1f, 0.35f, 0f, 0.25f);
        Gizmos.DrawSphere(transform.position, _data.ExplosionRadius);
    }
#endif
}
