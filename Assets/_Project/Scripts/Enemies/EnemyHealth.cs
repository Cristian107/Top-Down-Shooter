using System;
using UnityEngine;

[RequireComponent(typeof(EnemyBase))]
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyData _data;
    [SerializeField] private bool _destroyOnDeath = true;
    [SerializeField, Min(0f)] private float _destroyDelay = 0.1f;

    private float _currentHealth;

    public event Action<EnemyHealth, GameObject> Died;
    public event Action<EnemyHealth, float, GameObject> Damaged;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _data != null ? _data.MaxHealth : 1f;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        if (_data != null)
            Initialize(_data);
    }

    public void Initialize(EnemyData data)
    {
        _data = data;
        IsDead = false;
        _currentHealth = data != null ? data.MaxHealth : 1f;
    }

    public void TakeDamage(float damage, GameObject source = null)
    {
        if (IsDead || damage <= 0f)
            return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);

        if (_data != null && _data.HitEffect != null)
            Instantiate(_data.HitEffect, transform.position, Quaternion.identity);

        Damaged?.Invoke(this, damage, source);

        if (_currentHealth <= 0f)
            Kill(source);
    }

    public void Kill(GameObject source = null)
    {
        if (IsDead)
            return;

        IsDead = true;
        _currentHealth = 0f;

        SpawnDeathEffect();
        PlayDeathSound();
        DropLoot();
        Died?.Invoke(this, source);

        if (_destroyOnDeath)
            Destroy(gameObject, _destroyDelay);
    }

    private void SpawnDeathEffect()
    {
        if (_data != null && _data.DeathEffect != null)
            Instantiate(_data.DeathEffect, transform.position, Quaternion.identity);
    }

    private void PlayDeathSound()
    {
        if (_data != null && _data.DeathSound != null)
            AudioSource.PlayClipAtPoint(_data.DeathSound, transform.position);
    }

    private void DropLoot()
    {
        if (_data == null || _data.LootDrops == null)
            return;

        foreach (EnemyLootDrop lootDrop in _data.LootDrops)
        {
            if (lootDrop == null || lootDrop.Prefab == null)
                continue;

            if (UnityEngine.Random.value > lootDrop.Chance)
                continue;

            int amount = UnityEngine.Random.Range(lootDrop.MinAmount, lootDrop.MaxAmount + 1);
            for (int i = 0; i < amount; i++)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.45f;
                Instantiate(lootDrop.Prefab, (Vector2)transform.position + offset, Quaternion.identity);
            }
        }
    }
}
