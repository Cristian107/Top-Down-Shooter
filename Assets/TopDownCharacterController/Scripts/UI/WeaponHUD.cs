using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponHUD : MonoBehaviour
{
    [SerializeField] private Image _weaponImage;
    [SerializeField] private TMP_Text _weaponNameText;
    [SerializeField] private TMP_Text _weaponAmmoText;
    [SerializeField] private TMP_Text _reloadStatusText;
    [SerializeField] private Image _reloadProgressFill;
    [SerializeField] private Slider _reloadProgressSlider;

    public void SetWeaponInfo(Sprite weaponSprite, string weaponName)
    {
        if (_weaponImage != null && weaponSprite != null)
        {
            _weaponImage.sprite = weaponSprite;
        }

        if (_weaponNameText != null)
        {
            _weaponNameText.text = weaponName;
        }
    }

    public void SetWeaponAmmo(int currentAmmo, int reserveAmmo)
    {
        if (_weaponAmmoText != null)
        {
            _weaponAmmoText.text = $"{currentAmmo} / {reserveAmmo}";
        }
    }

    public void SetReloading(bool isReloading)
    {
        if (_reloadStatusText != null)
        {
            _reloadStatusText.gameObject.SetActive(isReloading);
            _reloadStatusText.text = isReloading ? "Reloading..." : string.Empty;
        }

        if (!isReloading)
        {
            SetReloadProgress(0f);
        }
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
