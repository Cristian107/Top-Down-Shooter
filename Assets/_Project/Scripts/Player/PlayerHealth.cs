using System;
using SciFiDungeon.Core;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class PlayerHealthChangedEvent : UnityEvent<float, float>
{
}

[Serializable]
public class PlayerDamagedEvent : UnityEvent<float>
{
}

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private CharacterStats _characterStats;
    [SerializeField, Min(1f)] private float _fallbackMaxHealth = 100f;
    [SerializeField] private bool _triggerGameOverOnDeath = true;
    [SerializeField] private GameObject _deathEffect;

    [Header("Events")]
    [SerializeField] private PlayerHealthChangedEvent _healthChanged;
    [SerializeField] private PlayerDamagedEvent _damaged;
    [SerializeField] private UnityEvent _died;

    private float _currentHealth;

    public event Action<float, float> HealthChanged;
    public event Action<float, GameObject> Damaged;
    public event Action Died;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _characterStats != null ? _characterStats.MaxHealth : _fallbackMaxHealth;
    public bool IsDead { get; private set; }
    public float NormalizedHealth => MaxHealth <= 0f ? 0f : Mathf.Clamp01(_currentHealth / MaxHealth);

    private void Awake()
    {
        _currentHealth = MaxHealth;
        RaiseHealthChanged();
    }

    public void TakeDamage(float damage, GameObject source = null)
    {
        if (IsDead || damage <= 0f)
            return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);

        _damaged?.Invoke(damage);
        Damaged?.Invoke(damage, source);
        RaiseHealthChanged();

        if (_currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        _currentHealth = Mathf.Min(MaxHealth, _currentHealth + amount);
        RaiseHealthChanged();
    }

    public void Revive(float healthPercent = 1f)
    {
        IsDead = false;
        _currentHealth = Mathf.Clamp01(healthPercent) * MaxHealth;
        RaiseHealthChanged();
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        if (_deathEffect != null)
            Instantiate(_deathEffect, transform.position, Quaternion.identity);

        _died?.Invoke();
        Died?.Invoke();

        if (!_triggerGameOverOnDeath)
            return;

        if (GameOverManager.Instance != null)
            GameOverManager.Instance.ShowGameOver();
        else
            GameManager.Instance?.GameOver();
    }

    private void RaiseHealthChanged()
    {
        _healthChanged?.Invoke(_currentHealth, MaxHealth);
        HealthChanged?.Invoke(_currentHealth, MaxHealth);
    }
}
