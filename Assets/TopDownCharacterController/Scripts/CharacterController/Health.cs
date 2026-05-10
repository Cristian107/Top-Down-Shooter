using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    public CharacterStats Character;

    [SerializeField] private float _health;

    public float CurrentHealth => _health;
    public float MaxHealth => Character != null ? Character.MaxHealth : _health;
    public bool IsDead { get; private set; }

    private void Start()
    {
        if (Character == null)
        {
            Debug.LogError($"Character stats are not assigned on {name}.", this);
            enabled = false;
            return;
        }

        _health = Character.MaxHealth;
        IsDead = false;
    }

    public void TakeDamage(float damage, GameObject source = null)
    {
        if (IsDead || damage <= 0f)
            return;

        _health = Mathf.Max(0f, _health - damage);

        if (_health <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        IsDead = true;
        Destroy(gameObject);
    }
}
