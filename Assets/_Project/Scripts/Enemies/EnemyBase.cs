using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyMovement))]
public class EnemyBase : MonoBehaviour
{
    [SerializeField] private EnemyData _data;
    [SerializeField] private Transform _target;
    [SerializeField] private bool _autoDetectTarget = true;

    private EnemyHealth _health;
    private EnemyMovement _movement;
    private EnemyMeleeAttack _meleeAttack;
    private EnemyRangedAttack _rangedAttack;

    public EnemyData Data => _data;
    public Transform Target => _target;
    public bool HasTarget => _target != null;
    public bool IsDead => _health != null && _health.IsDead;

    private void Awake()
    {
        CacheComponents();

        if (_data != null)
            Initialize(_data);
    }

    private void Update()
    {
        if (_data == null || IsDead)
            return;

        if (_autoDetectTarget)
            RefreshTarget();

        if (_target == null)
        {
            _movement.Stop();
            return;
        }

        float distance = Vector2.Distance(transform.position, _target.position);
        if (distance > _data.DetectionRadius * 1.15f)
        {
            ClearTarget();
            return;
        }

        _movement.MoveTowards(_target, GetStoppingDistance());
    }

    public void Initialize(EnemyData data)
    {
        _data = data;
        CacheComponents();

        _health.Initialize(data);
        _movement.Initialize(data);
        _meleeAttack?.Initialize(this, data);
        _rangedAttack?.Initialize(this, data);
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    public void ClearTarget()
    {
        _target = null;
        _movement.Stop();
    }

    public bool IsTargetInRange(float range)
    {
        return _target != null
            && Vector2.Distance(transform.position, _target.position) <= range;
    }

    public bool HasLineOfSight()
    {
        if (_target == null || _data == null || !_data.RequiresLineOfSight)
            return true;

        Vector2 origin = transform.position;
        Vector2 direction = (Vector2)_target.position - origin;
        float distance = direction.magnitude;
        if (distance <= 0.01f)
            return true;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction.normalized, distance, _data.ObstacleLayers);
        return hit.collider == null;
    }

    private void RefreshTarget()
    {
        if (_target != null && IsValidTarget(_target))
            return;

        _target = FindClosestTarget();
    }

    private Transform FindClosestTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _data.DetectionRadius, _data.TargetLayers);

        Transform closest = null;
        float closestDistance = float.PositiveInfinity;

        foreach (Collider2D hit in hits)
        {
            Transform candidate = hit.attachedRigidbody != null ? hit.attachedRigidbody.transform : hit.transform;
            if (!IsValidTarget(candidate))
                continue;

            float distance = Vector2.SqrMagnitude(candidate.position - transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = candidate;
            }
        }

        if (closest != null)
            return closest;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        return player != null && IsValidTarget(player.transform) ? player.transform : null;
    }

    private bool IsValidTarget(Transform candidate)
    {
        if (candidate == null)
            return false;

        IDamageable damageable = candidate.GetComponentInParent<IDamageable>();
        return damageable == null || !damageable.IsDead;
    }

    private float GetStoppingDistance()
    {
        if (_data.AttackType == EnemyAttackType.Ranged)
            return Mathf.Max(_data.AttackRange * 0.75f, _data.StoppingDistance);

        return _data.StoppingDistance;
    }

    private void CacheComponents()
    {
        if (_health == null)
            _health = GetComponent<EnemyHealth>();

        if (_movement == null)
            _movement = GetComponent<EnemyMovement>();

        if (_meleeAttack == null)
            _meleeAttack = GetComponent<EnemyMeleeAttack>();

        if (_rangedAttack == null)
            _rangedAttack = GetComponent<EnemyRangedAttack>();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_data == null)
            return;

        Gizmos.color = new Color(0f, 0.8f, 1f, 0.2f);
        Gizmos.DrawSphere(transform.position, _data.DetectionRadius);

        Gizmos.color = new Color(1f, 0.2f, 0.1f, 0.25f);
        Gizmos.DrawSphere(transform.position, _data.AttackRange);
    }
#endif
}
