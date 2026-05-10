using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private EnemyData _data;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private Rigidbody2D _rigidbody;
    private Vector2 _desiredVelocity;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _rigidbody.gravityScale = 0f;
        _rigidbody.freezeRotation = true;

        if (_spriteRenderer == null)
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        float acceleration = _data != null ? _data.Acceleration : 20f;
        _rigidbody.linearVelocity = Vector2.MoveTowards(
            _rigidbody.linearVelocity,
            _desiredVelocity,
            acceleration * Time.fixedDeltaTime
        );
    }

    public void Initialize(EnemyData data)
    {
        _data = data;
    }

    public void MoveTowards(Transform target, float stoppingDistance)
    {
        if (_data == null || target == null)
        {
            Stop();
            return;
        }

        Vector2 toTarget = (Vector2)target.position - _rigidbody.position;
        float distance = toTarget.magnitude;

        if (distance <= stoppingDistance)
        {
            Stop();
            return;
        }

        Vector2 direction = toTarget.normalized;
        Vector2 avoidance = CalculateAvoidance(direction);
        Vector2 finalDirection = direction + avoidance * _data.ObstacleAvoidanceWeight;
        finalDirection = finalDirection.sqrMagnitude > 0.01f ? finalDirection.normalized : direction;

        _desiredVelocity = finalDirection * _data.MoveSpeed;
        UpdateFacing(finalDirection);
    }

    public void Stop()
    {
        _desiredVelocity = Vector2.zero;
    }

    private Vector2 CalculateAvoidance(Vector2 direction)
    {
        if (_data == null || _data.ObstacleAvoidanceDistance <= 0f)
            return Vector2.zero;

        Vector2 origin = _rigidbody.position;
        float distance = _data.ObstacleAvoidanceDistance;

        RaycastHit2D centerHit = Physics2D.Raycast(origin, direction, distance, _data.ObstacleLayers);
        if (centerHit.collider == null)
            return Vector2.zero;

        Vector2 left = new Vector2(-direction.y, direction.x);
        Vector2 right = -left;

        RaycastHit2D leftHit = Physics2D.Raycast(origin, left, distance * 0.75f, _data.ObstacleLayers);
        RaycastHit2D rightHit = Physics2D.Raycast(origin, right, distance * 0.75f, _data.ObstacleLayers);

        if (leftHit.collider == null && rightHit.collider != null)
            return left;

        if (rightHit.collider == null && leftHit.collider != null)
            return right;

        return Vector2.Reflect(direction, centerHit.normal).normalized;
    }

    private void UpdateFacing(Vector2 direction)
    {
        if (_spriteRenderer == null || Mathf.Abs(direction.x) < 0.05f)
            return;

        _spriteRenderer.flipX = direction.x < 0f;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_data == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)_desiredVelocity.normalized * _data.ObstacleAvoidanceDistance);
    }
#endif
}
