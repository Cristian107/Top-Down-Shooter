using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamageFeedbackUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private Image _vignetteImage;
    [SerializeField, Range(0f, 1f)] private float _maxAlpha = 0.55f;
    [SerializeField, Min(0.01f)] private float _fadeInTime = 0.06f;
    [SerializeField, Min(0.01f)] private float _fadeOutTime = 0.45f;

    private Coroutine _feedbackRoutine;

    private void Awake()
    {
        if (_vignetteImage == null)
            _vignetteImage = GetComponent<Image>();

        if (_playerHealth == null)
            _playerHealth = FindAnyObjectByType<PlayerHealth>();

        Bind(_playerHealth);
        SetAlpha(0f);
    }

    private void OnDestroy()
    {
        if (_playerHealth != null)
            _playerHealth.Damaged -= HandlePlayerDamaged;
    }

    public void Bind(PlayerHealth playerHealth)
    {
        if (_playerHealth != null)
            _playerHealth.Damaged -= HandlePlayerDamaged;

        _playerHealth = playerHealth;

        if (_playerHealth != null)
            _playerHealth.Damaged += HandlePlayerDamaged;
    }

    public void Flash(float intensity = 1f)
    {
        if (_feedbackRoutine != null)
            StopCoroutine(_feedbackRoutine);

        _feedbackRoutine = StartCoroutine(FlashRoutine(Mathf.Clamp01(intensity)));
    }

    private void HandlePlayerDamaged(float damage, GameObject source)
    {
        float maxHealth = _playerHealth != null ? _playerHealth.MaxHealth : 100f;
        float intensity = Mathf.Clamp01(damage / Mathf.Max(maxHealth * 0.35f, 1f));
        Flash(Mathf.Max(0.35f, intensity));
    }

    private IEnumerator FlashRoutine(float intensity)
    {
        float targetAlpha = _maxAlpha * intensity;

        yield return FadeAlpha(targetAlpha, _fadeInTime);
        yield return FadeAlpha(0f, _fadeOutTime);

        _feedbackRoutine = null;
    }

    private IEnumerator FadeAlpha(float targetAlpha, float duration)
    {
        float startAlpha = _vignetteImage != null ? _vignetteImage.color.a : 0f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration));
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        if (_vignetteImage == null)
            return;

        Color color = _vignetteImage.color;
        color.a = alpha;
        _vignetteImage.color = color;
        _vignetteImage.raycastTarget = false;
    }
}
