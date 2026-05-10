using UnityEngine;

public class BulletMover : MonoBehaviour
{
    [SerializeField] private float _visualRotationOffset = -90f;

    private Vector3 _target;
    private float _speed;

    public void Init(Vector3 target, float speed, float lifetime)
    {
        Init(transform.position, target, speed, lifetime);
    }

    public void Init(Vector3 start, Vector3 target, float speed, float lifetime)
    {
        start.z = 0f;
        target.z = 0f;

        transform.position = start;
        _target = target;
        _speed = Mathf.Max(0f, speed);

        Vector3 delta = _target - start;
        Vector3 direction = delta.sqrMagnitude > 0.001f ? delta.normalized : transform.right;
        direction.z = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle + _visualRotationOffset);
        }

        Destroy(gameObject, Mathf.Max(0.05f, lifetime));
    }

    private void Update()
    {
        if (_speed <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 nextPosition = Vector3.MoveTowards(transform.position, _target, _speed * Time.deltaTime);
        nextPosition.z = 0f;
        transform.position = nextPosition;

        if (Vector3.Distance(transform.position, _target) < 0.05f)
            Destroy(gameObject);
    }
}
