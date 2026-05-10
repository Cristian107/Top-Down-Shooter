using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private Image _weaponIcon;
    [SerializeField] private TMP_Text _weaponNameText;
    [SerializeField] private TMP_Text _ammoText;
    [SerializeField] private TMP_Text _reloadText;
    [SerializeField] private Image _reloadProgressFill;
    [SerializeField] private Slider _reloadProgressSlider;

    public void Bind(
        Image weaponIcon,
        TMP_Text weaponNameText,
        TMP_Text ammoText,
        TMP_Text reloadText,
        Image reloadProgressFill = null,
        Slider reloadProgressSlider = null)
    {
        _weaponIcon = weaponIcon;
        _weaponNameText = weaponNameText;
        _ammoText = ammoText;
        _reloadText = reloadText;
        _reloadProgressFill = reloadProgressFill;
        _reloadProgressSlider = reloadProgressSlider;

        SetReloading(false);
    }

    public void SetWeaponInfo(Sprite weaponSprite, string weaponName)
    {
        if (_weaponIcon != null)
        {
            _weaponIcon.enabled = weaponSprite != null;
            _weaponIcon.sprite = weaponSprite;
        }

        if (_weaponNameText != null)
            _weaponNameText.text = weaponName ?? string.Empty;
    }

    public void SetWeaponAmmo(int currentAmmo, int reserveAmmo)
    {
        if (_ammoText != null)
            _ammoText.text = $"{currentAmmo} / {reserveAmmo}";
    }

    public void SetReloading(bool isReloading)
    {
        if (_reloadText != null)
        {
            _reloadText.gameObject.SetActive(isReloading);
            _reloadText.text = isReloading ? "Reloading..." : string.Empty;
        }

        if (!isReloading)
            SetReloadProgress(0f);
    }

    public void SetReloadProgress(float progress)
    {
        float clampedProgress = Mathf.Clamp01(progress);

        if (_reloadProgressFill != null)
        {
            _reloadProgressFill.fillAmount = clampedProgress;
            _reloadProgressFill.gameObject.SetActive(clampedProgress > 0f);
        }

        if (_reloadProgressSlider != null)
        {
            _reloadProgressSlider.value = clampedProgress;
            _reloadProgressSlider.gameObject.SetActive(clampedProgress > 0f);
        }
    }
}
