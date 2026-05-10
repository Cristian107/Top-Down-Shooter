using System;
using UnityEngine;
using UnityEngine.Events;

public interface IDamageable
{
    float CurrentHealth { get; }
    float MaxHealth { get; }
    bool IsDead { get; }
    void TakeDamage(float damage, GameObject source = null);
}

[Serializable]
public class DamageEvent : UnityEvent<float, GameObject>
{
}

public class Damageable : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1f)] private float _maxHealth = 100f;
    [SerializeField] private bool _destroyOnDeath = true;
    [SerializeField] private GameObject _hitEffect;
    [SerializeField] private GameObject _deathEffect;

    [Header("Events")]
    [SerializeField] private DamageEvent _damaged;
    [SerializeField] private UnityEvent _died;

    private float _currentHealth;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _maxHealth;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damage, GameObject source = null)
    {
        if (IsDead || damage <= 0f)
            return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);

        if (_hitEffect != null)
            Instantiate(_hitEffect, transform.position, Quaternion.identity);

        _damaged?.Invoke(damage, source);

        if (_currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
    }

    public void Kill()
    {
        if (IsDead)
            return;

        _currentHealth = 0f;
        Die();
    }

    private void Die()
    {
        IsDead = true;

        if (_deathEffect != null)
            Instantiate(_deathEffect, transform.position, Quaternion.identity);

        _died?.Invoke();

        if (_destroyOnDeath)
            Destroy(gameObject);
    }
}
