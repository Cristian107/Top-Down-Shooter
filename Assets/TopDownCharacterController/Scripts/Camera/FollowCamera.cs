using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private GameObject _target;
    [SerializeField] private Vector3 _baseOffset = new Vector3(0, 0, -10);
    [SerializeField] private float _smoothTime = 0.25f;

    [Header("Look Ahead")]
    [SerializeField] private float _maxLookDistance = 5f;
    [SerializeField] private float _maxMouseDistance = 10f;

    private Vector3 _velocity = Vector3.zero;
    private Camera _mainCamera;

    private void Awake()
    {
        _mainCamera = Camera.main;
        FindTargetIfMissing();
    }

    private void LateUpdate()
    {
        if (_target == null)
        {
            FindTargetIfMissing();
            if (_target == null)
                return;
        }

        if (!_target.activeInHierarchy)
            return;

        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
            if (_mainCamera == null) return;
        }

        Vector3 playerPos = _target.transform.position;

        Vector3 mouseWorld = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = playerPos.z;

        Vector3 dir = (mouseWorld - playerPos);
        float distance = dir.magnitude;
        if (distance > 0.001f)
            dir /= distance;

        float t = Mathf.Clamp01(distance / Mathf.Max(_maxMouseDistance, 0.01f));
        Vector3 lookOffset = dir * (_maxLookDistance * t);

        Vector3 targetPos = playerPos + _baseOffset + lookOffset;

        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _velocity, _smoothTime);
    }

    public void SetTarget(GameObject target, bool snapImmediately = true)
    {
        _target = target;

        if (snapImmediately)
            SnapToTarget();
    }

    public void SnapToTarget()
    {
        if (_target == null)
            return;

        _velocity = Vector3.zero;
        transform.position = _target.transform.position + _baseOffset;
    }

    private void FindTargetIfMissing()
    {
        if (_target != null)
            return;

        GameObject player = null;

        try
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        catch (UnityException)
        {
            player = null;
        }

        if (player == null)
            player = GameObject.Find("Player");

        _target = player;
    }
}
