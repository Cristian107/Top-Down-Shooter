using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Character Data")]
    [SerializeField] private CharacterStats CharacterStats;

    [Header("Components")]
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private Collider2D _bodyCollider;
    [SerializeField] private Transform _bodyRoot;
    [SerializeField] private Animator _animator;

    [Header("Input")]
    [SerializeField] private KeyCode _sprintKey = KeyCode.LeftShift;

    private Camera _mainCamera;
    private IDamageable _damageable;
    private Vector2 _moveInput;
    private bool _isSprinting;

    private void Awake()
    {
        if (_rigidbody2D == null)
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        if (_bodyCollider == null)
        {
            _bodyCollider = GetComponent<Collider2D>();
        }

        if (CharacterStats == null)
        {
            Debug.LogError($"CharacterStats is not assigned on {name}!", this);
            enabled = false;
        }

        _mainCamera = Camera.main;
        _damageable = GetComponent<IDamageable>();
    }

    private void Start()
    {
        Cursor.visible = false;
    }

    private void Update()
    {
        if (CharacterStats == null || Time.timeScale <= 0f || IsDead())
        {
            _moveInput = Vector2.zero;
            _isSprinting = false;
            return;
        }

        ReadMovementInput();
        Turn();
    }

    private void FixedUpdate()
    {
        if (CharacterStats == null || Time.timeScale <= 0f || IsDead())
        {
            if (_rigidbody2D != null)
                _rigidbody2D.linearVelocity = Vector2.zero;

            return;
        }

        Movement();
    }

    private void ReadMovementInput()
    {
        _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (_moveInput.sqrMagnitude > 1f)
        {
            _moveInput.Normalize();
        }

        _isSprinting = CharacterStats.CanSprint
            && _moveInput.sqrMagnitude > 0f
            && Input.GetKey(_sprintKey);
    }

    private void Movement()
    {
        float speedMultiplier = _isSprinting ? CharacterStats.SprintSpeedMultiplier : 1f;
        Vector2 targetVelocity = _moveInput * (CharacterStats.MaxWalkSpeed * speedMultiplier);

        _rigidbody2D.linearVelocity = Vector2.Lerp(
            _rigidbody2D.linearVelocity,
            targetVelocity,
            ((_moveInput != Vector2.zero)
                ? CharacterStats.Acceleration
                : CharacterStats.Deceleration) * Time.fixedDeltaTime
        );
    }

    private void Turn()
    {
        if (_bodyRoot == null) return;
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
            if (_mainCamera == null) return;
        }

        Vector3 mousePos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        Vector3 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        _bodyRoot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private bool IsDead()
    {
        return _damageable != null && _damageable.IsDead;
    }
}
