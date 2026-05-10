using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player Health")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private RectTransform _healthRoot;
    [SerializeField] private Image _healthFill;
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField, Min(0f)] private float _damageShakeDuration = 1f;
    [SerializeField, Min(0f)] private float _damageShakeStrength = 12f;
    [SerializeField] private AudioClip _damageSound;
    [SerializeField, Range(0f, 1f)] private float _damageSoundVolume = 0.45f;

    [Header("Pickup Prompt")]
    [SerializeField] private GameObject _pickupPromptRoot;
    [SerializeField] private TMP_Text _pickupPromptText;
    [SerializeField] private string _defaultPickupText = "Press E";

    [Header("Linked UI")]
    [SerializeField] private AmmoUI _ammoUI;
    [SerializeField] private DamageFeedbackUI _damageFeedbackUI;

    public AmmoUI AmmoUI => _ammoUI;

    private Coroutine _damageShakeCoroutine;
    private Vector2 _healthRootStartPosition;
    private bool _hasHealthRootStartPosition;

    private void Awake()
    {
        if (_playerHealth == null)
            _playerHealth = FindAnyObjectByType<PlayerHealth>();

        BindPlayerHealth(_playerHealth);
        ShowPickupPrompt(false);
    }

    private void OnDestroy()
    {
        UnbindPlayerHealth();
    }

    public void BindPlayerHealth(PlayerHealth playerHealth)
    {
        UnbindPlayerHealth();

        _playerHealth = playerHealth;

        if (_playerHealth == null)
            return;

        _playerHealth.HealthChanged += UpdateHealth;
        _playerHealth.Damaged += HandlePlayerDamaged;
        UpdateHealth(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);

        if (_damageFeedbackUI != null)
            _damageFeedbackUI.Bind(_playerHealth);
    }

    public void BindHealthViews(Image healthFill, Slider healthSlider, TMP_Text healthText)
    {
        _healthFill = healthFill;
        _healthSlider = healthSlider;
        _healthText = healthText;

        if (_healthRoot == null && _healthFill != null)
            _healthRoot = _healthFill.GetComponentInParent<RectTransform>();

        CaptureHealthRootStartPosition();

        if (_playerHealth != null)
            UpdateHealth(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);
    }

    public void BindHealthViews(RectTransform healthRoot, Image healthFill, Slider healthSlider, TMP_Text healthText)
    {
        _healthRoot = healthRoot;
        BindHealthViews(healthFill, healthSlider, healthText);
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        float normalized = maxHealth <= 0f ? 0f : Mathf.Clamp01(currentHealth / maxHealth);

        if (_healthFill != null)
            _healthFill.fillAmount = normalized;

        if (_healthSlider != null)
        {
            _healthSlider.maxValue = maxHealth;
            _healthSlider.value = currentHealth;
        }

        if (_healthText != null)
            _healthText.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
    }

    public void ShowPickupPrompt(bool visible)
    {
        if (_pickupPromptRoot != null)
            _pickupPromptRoot.SetActive(visible);
    }

    public void SetPickupPrompt(string message)
    {
        if (_pickupPromptText != null)
            _pickupPromptText.text = string.IsNullOrWhiteSpace(message) ? _defaultPickupText : message;

        ShowPickupPrompt(true);
    }

    private void HandlePlayerDamaged(float damage, GameObject source)
    {
        if (_damageSound != null)
        {
            Vector3 soundPosition = _playerHealth != null
                ? _playerHealth.transform.position
                : (Camera.main != null ? Camera.main.transform.position : Vector3.zero);

            AudioSource.PlayClipAtPoint(_damageSound, soundPosition, _damageSoundVolume);
        }

        if (_healthRoot == null || _damageShakeDuration <= 0f || _damageShakeStrength <= 0f)
            return;

        if (_damageShakeCoroutine != null)
            StopCoroutine(_damageShakeCoroutine);

        _damageShakeCoroutine = StartCoroutine(ShakeHealthBarRoutine());
    }

    private IEnumerator ShakeHealthBarRoutine()
    {
        CaptureHealthRootStartPosition();

        float elapsed = 0f;
        while (elapsed < _damageShakeDuration)
        {
            float remaining = 1f - Mathf.Clamp01(elapsed / _damageShakeDuration);
            Vector2 offset = Random.insideUnitCircle * (_damageShakeStrength * remaining);
            _healthRoot.anchoredPosition = _healthRootStartPosition + offset;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        _healthRoot.anchoredPosition = _healthRootStartPosition;
        _damageShakeCoroutine = null;
    }

    private void CaptureHealthRootStartPosition()
    {
        if (_healthRoot == null || _hasHealthRootStartPosition)
            return;

        _healthRootStartPosition = _healthRoot.anchoredPosition;
        _hasHealthRootStartPosition = true;
    }

    private void UnbindPlayerHealth()
    {
        if (_playerHealth == null)
            return;

        _playerHealth.HealthChanged -= UpdateHealth;
        _playerHealth.Damaged -= HandlePlayerDamaged;
    }
}
