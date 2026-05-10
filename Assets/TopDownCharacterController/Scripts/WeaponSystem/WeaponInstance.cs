[System.Serializable]
public class WeaponInstance
{
    public WeaponStats Stats;
    public int CurrentAmmo;
    public int ReserveAmmo;
    public bool IsReloading;
    public float FireCooldown;

    public WeaponInstance(WeaponStats stats)
    {
        Stats = stats;
        CurrentAmmo = stats.CurrentAmmo < 0
            ? stats.MagazineSize
            : UnityEngine.Mathf.Clamp(stats.CurrentAmmo, 0, stats.MagazineSize);
        ReserveAmmo = stats.ReserveAmmo < 0
            ? stats.MaxReserveAmmo
            : UnityEngine.Mathf.Clamp(stats.ReserveAmmo, 0, stats.MaxReserveAmmo);
        IsReloading = false;
        FireCooldown = 0f;
    }

    public bool CanShoot()
    {
        return !IsReloading && FireCooldown <= 0f && CurrentAmmo > 0;
    }
}
