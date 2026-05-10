using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WeaponController : MonoBehaviour
{
    public WeaponInstance Weapon;

    [Header("Sprite")]
    [SerializeField] private SpriteRenderer _weaponSprite;
    [SerializeField] private CrosshairController _crosshairController;
    [SerializeField] private string _weaponSortingLayerName = "Default";
    [SerializeField] private int _weaponSortingOrder = 100;

    [Header("HUD")]
    [SerializeField] private WeaponHUD _weaponHUD;
    [SerializeField] private AmmoUI _ammoUI;

    [Header("Transforms")]
    [SerializeField] private Transform _aimOrigin;
    [SerializeField] private Transform _muzzlePoint;

    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField, Range(0f, 1f)] private float _shootSoundVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float _reloadSoundVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float _emptySoundVolume = 0.4f;

    [Header("Animations")]
    [SerializeField] private Animator _animator;

    [Header("Settings")]
    [SerializeField] private float _debugRecoilDistance = 3f;
    [SerializeField] private float _emptySoundCooldown = 0.2f;
    [SerializeField, Min(0f)] private float _fallbackMuzzleDistance = 0.75f;
    [SerializeField, Min(0.1f)] private float _maxValidMuzzleDistance = 3f;

    private float _lastShotTime;
    private float _nextEmptySoundTime;
    private float _recoil;

    private bool _isShootingCoroutineRunning;

    private Coroutine _reloadCoroutine;
    private Coroutine _autoReloadCoroutine;
    private IDamageable _ownerDamageable;

    private void Awake()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        DisableLegacyWeaponHud();

        if (_ammoUI == null)
            _ammoUI = FindAnyObjectByType<AmmoUI>();

        if (_ammoUI == null)
            _ammoUI = RuntimeGameplayHud.Ensure().AmmoUI;

        if (_crosshairController == null)
            _crosshairController = FindAnyObjectByType<CrosshairController>();

        if (_crosshairController == null)
            _crosshairController = CrosshairController.CreateRuntimeCrosshair();

        _ownerDamageable = GetComponentInParent<IDamageable>();
        ApplyWeaponSpriteSorting();
    }

    private void Update()
    {
        if (!HasValidWeapon() || IsOwnerDead()) return;

        if (Time.timeScale <= 0f)
        {
            CancelReload();
            return;
        }

        HandleInput();
        UpdateCooldown();
        UpdateRecoil();
        RecoilVisualization();
    }

    private void LateUpdate()
    {
        ApplyWeaponSpriteSorting();
    }

    private void OnDisable()
    {
        CancelReload();
    }

    private void OnDestroy()
    {
        CancelReload();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartReload();
        }

        bool wantsToFire = Weapon.Stats.IsAutomatic
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (!wantsToFire)
            return;

        if (Weapon.IsReloading
            && Weapon.Stats.ReloadType == ReloadType.SingleBulletReload
            && Weapon.CurrentAmmo > 0)
        {
            CancelReload();
        }

        if (CanShoot())
        {
            StopAutoReload();
            StartCoroutine(ShootRoutine());
            return;
        }

        if (Weapon.CurrentAmmo <= 0)
        {
            PlayEmptySound();
            QueueAutoReload();
        }
    }

    public bool CanShoot()
    {
        return Time.timeScale > 0f
            && !_isShootingCoroutineRunning
            && !IsOwnerDead()
            && HasValidWeapon()
            && Weapon.CanShoot();
    }

    public void StartReload()
    {
        if (!CanReload())
            return;

        StopAutoReload();
        _reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    public void CancelReload()
    {
        StopAutoReload();

        if (_reloadCoroutine != null)
        {
            StopCoroutine(_reloadCoroutine);
            _reloadCoroutine = null;
        }

        if (Weapon != null)
        {
            Weapon.IsReloading = false;
        }

        SetReloadingUi(false);
        SetReloadProgressUi(0f);
        _crosshairController?.SetReloading(false);
        RefreshAmmoHud();
    }

    public bool CanReload()
    {
        return Time.timeScale > 0f
            && HasValidWeapon()
            && !Weapon.IsReloading
            && !_isShootingCoroutineRunning
            && Weapon.Stats.ReloadType != ReloadType.NoReload
            && Weapon.CurrentAmmo < Weapon.Stats.MagazineSize
            && Weapon.ReserveAmmo > 0;
    }

    public bool IsReloading()
    {
        return HasValidWeapon() && Weapon.IsReloading;
    }

    public int GetCurrentAmmo()
    {
        return HasValidWeapon() ? Weapon.CurrentAmmo : 0;
    }

    public int GetReserveAmmo()
    {
        return HasValidWeapon() ? Weapon.ReserveAmmo : 0;
    }

    public void AddAmmo(int amount)
    {
        if (!HasValidWeapon() || amount <= 0)
            return;

        Weapon.ReserveAmmo = Mathf.Min(
            Weapon.ReserveAmmo + amount,
            Mathf.Max(0, Weapon.Stats.MaxReserveAmmo)
        );

        RefreshAmmoHud();
    }

    private bool HasValidWeapon()
    {
        return Weapon != null && Weapon.Stats != null;
    }

    private bool IsOwnerDead()
    {
        return _ownerDamageable != null && _ownerDamageable.IsDead;
    }

    private void UpdateCooldown()
    {
        if (Weapon.FireCooldown > 0f)
            Weapon.FireCooldown = Mathf.Max(0f, Weapon.FireCooldown - Time.deltaTime);
    }

    private void UpdateRecoil()
    {
        if (Time.time - _lastShotTime > Weapon.Stats.RecoilDecayDelay)
            _recoil = Mathf.MoveTowards(_recoil, Weapon.Stats.MinRecoil, Time.deltaTime * Weapon.Stats.RecoilDecreaseSpeed);

        _recoil = Mathf.Clamp(_recoil, Weapon.Stats.MinRecoil, Weapon.Stats.MaxRecoil);
    }

    private IEnumerator ShootRoutine()
    {
        if (!CanShoot())
            yield break;

        _isShootingCoroutineRunning = true;

        int shotsPerTrigger = Mathf.Max(1, Weapon.Stats.ShotsPerTrigger);
        int pelletsPerShot = Mathf.Max(1, Weapon.Stats.PelletsPerShot);
        float secondsPerShot = 1f / Mathf.Max(Weapon.Stats.FireRate, 0.01f);

        for (int spray = 0; spray < shotsPerTrigger; spray++)
        {
            if (!HasValidWeapon() || Weapon.CurrentAmmo <= 0 || Weapon.IsReloading)
                break;

            Weapon.FireCooldown = secondsPerShot;
            Weapon.CurrentAmmo--;
            SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordWeaponShot(GetWeaponDisplayName());
            _lastShotTime = Time.time;
            _recoil = Mathf.Min(_recoil + Weapon.Stats.RecoilIncreasePerShot, Weapon.Stats.MaxRecoil);

            for (int pellet = 0; pellet < pelletsPerShot; pellet++)
            {
                if (Weapon.Stats.IsProjectile)
                {
                    FireProjectile();
                }
                else
                {
                    bool hitEnemy = FireRaycast();
                    if (hitEnemy)
                        SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordBulletHit();
                    else
                        SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordBulletMiss();
                }
            }

            if (_animator != null)
                _animator.SetTrigger("Shoot");

            if (_audioSource != null && Weapon.Stats.ShootSound != null)
                _audioSource.PlayOneShot(Weapon.Stats.ShootSound, _shootSoundVolume);

            RefreshAmmoHud();

            if (Weapon.CurrentAmmo <= 0)
                break;

            if (spray < shotsPerTrigger - 1)
                yield return new WaitForSeconds(secondsPerShot);
        }

        _isShootingCoroutineRunning = false;

        if (HasValidWeapon() && Weapon.CurrentAmmo <= 0)
            QueueAutoReload();
    }

    private IEnumerator ReloadRoutine()
    {
        Weapon.IsReloading = true;
        SetReloadingUi(true);
        SetReloadProgressUi(0f);
        _crosshairController?.SetReloading(true);

        PlayReloadStart();

        switch (Weapon.Stats.ReloadType)
        {
            case ReloadType.FullMagazineReload:
                yield return FullMagazineReloadRoutine();
                break;
            case ReloadType.SingleBulletReload:
                yield return SingleBulletReloadRoutine();
                break;
        }

        if (HasValidWeapon() && Weapon.IsReloading)
        {
            FinishReload();
        }
        else
        {
            _reloadCoroutine = null;
            SetReloadingUi(false);
            SetReloadProgressUi(0f);
            _crosshairController?.SetReloading(false);
            RefreshAmmoHud();
        }
    }

    private IEnumerator FullMagazineReloadRoutine()
    {
        yield return WaitWithReloadProgress(Mathf.Max(0f, Weapon.Stats.ReloadTime));

        if (!HasValidWeapon() || !Weapon.IsReloading)
            yield break;

        int missingAmmo = Mathf.Max(0, Weapon.Stats.MagazineSize - Weapon.CurrentAmmo);
        int ammoToLoad = Mathf.Min(missingAmmo, Weapon.ReserveAmmo);

        Weapon.CurrentAmmo += ammoToLoad;
        Weapon.ReserveAmmo -= ammoToLoad;
        RefreshAmmoHud();
    }

    private IEnumerator SingleBulletReloadRoutine()
    {
        float insertTime = Weapon.Stats.ShellInsertTime > 0f
            ? Weapon.Stats.ShellInsertTime
            : Weapon.Stats.ReloadTime;

        insertTime = Mathf.Max(0f, insertTime);

        while (HasValidWeapon()
               && Weapon.IsReloading
               && Weapon.CurrentAmmo < Weapon.Stats.MagazineSize
               && Weapon.ReserveAmmo > 0)
        {
            yield return WaitWithReloadProgress(insertTime);

            if (!HasValidWeapon() || !Weapon.IsReloading)
                yield break;

            Weapon.CurrentAmmo++;
            Weapon.ReserveAmmo--;

            PlayShellInsertSound();
            RefreshAmmoHud();
        }
    }

    private IEnumerator WaitWithReloadProgress(float duration)
    {
        if (duration <= 0f)
        {
            SetReloadProgressUi(1f);
            _crosshairController?.SetReloadProgress(1f);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (!HasValidWeapon() || !Weapon.IsReloading)
                yield break;

            if (Time.timeScale <= 0f)
            {
                Weapon.IsReloading = false;
                yield break;
            }

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            SetReloadProgressUi(progress);
            _crosshairController?.SetReloadProgress(progress);
            yield return null;
        }

        SetReloadProgressUi(1f);
        _crosshairController?.SetReloadProgress(1f);
    }

    private void FinishReload()
    {
        if (!HasValidWeapon())
            return;

        Weapon.IsReloading = false;
        _reloadCoroutine = null;
        SetReloadingUi(false);
        SetReloadProgressUi(0f);
        _crosshairController?.SetReloading(false);
        RefreshAmmoHud();

        if (_audioSource != null && Weapon.Stats.ReloadCompleteSound != null)
            _audioSource.PlayOneShot(Weapon.Stats.ReloadCompleteSound, _reloadSoundVolume);
    }

    private void QueueAutoReload()
    {
        if (!HasValidWeapon()
            || Weapon.ReserveAmmo <= 0
            || Weapon.Stats.ReloadType == ReloadType.NoReload
            || Weapon.IsReloading
            || _autoReloadCoroutine != null)
            return;

        _autoReloadCoroutine = StartCoroutine(AutoReloadRoutine());
    }

    private IEnumerator AutoReloadRoutine()
    {
        float delay = Mathf.Max(0f, Weapon.Stats.EmptyAutoReloadDelay);
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        _autoReloadCoroutine = null;
        StartReload();
    }

    private void StopAutoReload()
    {
        if (_autoReloadCoroutine == null)
            return;

        StopCoroutine(_autoReloadCoroutine);
        _autoReloadCoroutine = null;
    }

    private void PlayReloadStart()
    {
        if (_animator != null && !string.IsNullOrEmpty(Weapon.Stats.ReloadAnimationTrigger))
            _animator.SetTrigger(Weapon.Stats.ReloadAnimationTrigger);

        if (_audioSource != null && Weapon.Stats.ReloadSound != null)
            _audioSource.PlayOneShot(Weapon.Stats.ReloadSound, _reloadSoundVolume);
    }

    private void PlayShellInsertSound()
    {
        if (_audioSource == null)
            return;

        AudioClip insertSound = Weapon.Stats.ShellInsertSound != null
            ? Weapon.Stats.ShellInsertSound
            : Weapon.Stats.ReloadSound;

        if (insertSound != null)
            _audioSource.PlayOneShot(insertSound, _reloadSoundVolume);
    }

    private void PlayEmptySound()
    {
        if (_audioSource == null || Weapon.Stats.EmptySound == null || Time.time < _nextEmptySoundTime)
            return;

        _audioSource.PlayOneShot(Weapon.Stats.EmptySound, _emptySoundVolume);
        _nextEmptySoundTime = Time.time + _emptySoundCooldown;
    }

    private bool FireRaycast()
    {
        Vector3 forward = ApplySpread(GetAimDirection()).normalized;
        Vector3 start = GetShotStart(forward);

        RaycastHit2D[] hits = Physics2D.RaycastAll(start, forward, Weapon.Stats.Distance);
        Vector3 lastHitPoint = start + forward * Weapon.Stats.Distance;
        int pierceCount = 0;
        bool hitEnemy = false;

        foreach (var hit in hits)
        {
            if (hit.collider.transform.root == transform.root)
                continue;

            if (((1 << hit.collider.gameObject.layer) & Weapon.Stats.WallLayers) != 0)
            {
                lastHitPoint = hit.point;
                SpawnImpactEffect(hit.collider.gameObject, hit.point);
                break;
            }

            if (((1 << hit.collider.gameObject.layer) & Weapon.Stats.EnemyLayers) != 0)
            {
                lastHitPoint = hit.point;

                IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(Weapon.Stats.Damage, transform.root.gameObject);
                    hitEnemy = true;
                }

                SpawnImpactEffect(hit.collider.gameObject, hit.point);

                pierceCount++;
                if (pierceCount >= Weapon.Stats.PierceCount)
                    break;
            }
        }

        if (Weapon.Stats.ProjectilePrefab != null)
        {
            Quaternion rotation = RotationFromDirection(forward, Weapon.Stats.ProjectileVisualRotationOffset);
            GameObject tracer = Instantiate(Weapon.Stats.ProjectilePrefab, start, rotation);
            tracer.transform.SetPositionAndRotation(start, rotation);
            EnsureProjectileVisualPriority(tracer);

            BulletMover mover = tracer.GetComponent<BulletMover>();
            if (mover != null)
                mover.Init(start, lastHitPoint, Weapon.Stats.ProjectileSpeed, Weapon.Stats.ProjectileLifetime);
        }

        return hitEnemy;
    }

    private void SpawnImpactEffect(GameObject target, Vector2 hitPoint)
    {
        if (Weapon.Stats.ImpactEffects == null)
        {
            if (Weapon.Stats.ProjectilePrefab != null)
                Instantiate(Weapon.Stats.ProjectilePrefab, hitPoint, Quaternion.identity);
            return;
        }

        var info = target.GetComponentInParent<DamageableInfo>();

        CharacterType? characterType = null;
        MaterialType? materialType = null;

        if (info != null)
        {
            if (info.Kind == DamageableKind.Character)
                characterType = info.CharacterType;
            else if (info.Kind == DamageableKind.Surface)
                materialType = info.MaterialType;
        }

        GameObject effectPrefab = Weapon.Stats.ImpactEffects.GetEffect(characterType, materialType);

        if (effectPrefab == null)
            effectPrefab = Weapon.Stats.ImpactEffects.DefaultImpact;

        if (effectPrefab != null)
            Instantiate(effectPrefab, hitPoint, Quaternion.identity);
    }

    private void FireProjectile()
    {
        if (Weapon.Stats.ProjectilePrefab == null)
            return;

        Vector3 forward = ApplySpread(GetAimDirection()).normalized;
        Vector3 start = GetShotStart(forward);

        Quaternion rotation = RotationFromDirection(forward, Weapon.Stats.ProjectileVisualRotationOffset);
        GameObject projectile = Instantiate(Weapon.Stats.ProjectilePrefab, start, rotation);
        projectile.transform.SetPositionAndRotation(start, rotation);
        EnsureProjectileVisualPriority(projectile);

        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = forward * Weapon.Stats.ProjectileSpeed;
        }

        ProjectileDamage proj = projectile.GetComponent<ProjectileDamage>();
        if (proj != null)
        {
            proj.Init(
                owner: transform.root.gameObject,
                damage: Weapon.Stats.Damage,
                enemyLayers: Weapon.Stats.EnemyLayers,
                wallLayers: Weapon.Stats.WallLayers,
                maxPierceCount: Weapon.Stats.PierceCount,
                impactEffects: Weapon.Stats.ImpactEffects,
                lifetime: Weapon.Stats.ProjectileLifetime
            );
        }
    }

    private Vector3 GetAimDirection()
    {
        Vector3 direction = _aimOrigin != null ? _aimOrigin.right : transform.right;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.right;
        }

        direction.z = 0f;
        return direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.right;
    }

    private Vector3 GetShotStart(Vector3 direction)
    {
        Vector3 basePosition = _aimOrigin != null ? _aimOrigin.position : transform.position;
        basePosition.z = 0f;

        if (_muzzlePoint != null)
        {
            Vector3 muzzlePosition = _muzzlePoint.position;
            muzzlePosition.z = 0f;

            if (Vector2.Distance(basePosition, muzzlePosition) <= _maxValidMuzzleDistance)
                return muzzlePosition;
        }

        Vector3 fallback = basePosition + direction.normalized * _fallbackMuzzleDistance;
        fallback.z = 0f;
        return fallback;
    }

    private static Quaternion RotationFromDirection(Vector3 direction, float visualRotationOffset)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0f, 0f, angle + visualRotationOffset);
    }

    private static void EnsureProjectileVisualPriority(GameObject projectile)
    {
        if (projectile == null)
            return;

        foreach (SpriteRenderer renderer in projectile.GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.sortingOrder = Mathf.Max(renderer.sortingOrder, 30);
        }
    }

    private string GetWeaponDisplayName()
    {
        if (!HasValidWeapon())
            return "Unknown";

        if (!string.IsNullOrWhiteSpace(Weapon.Stats.Title))
            return Weapon.Stats.Title;

        return Weapon.Stats.name;
    }

    private void ApplyWeaponSpriteSorting()
    {
        if (_weaponSprite == null)
            return;

        if (!string.IsNullOrEmpty(_weaponSortingLayerName))
            _weaponSprite.sortingLayerName = _weaponSortingLayerName;

        _weaponSprite.sortingOrder = Mathf.Max(_weaponSprite.sortingOrder, _weaponSortingOrder);
    }

    private void DisableLegacyWeaponHud()
    {
        if (_weaponHUD == null)
            return;

        GameObject legacyHudObject = _weaponHUD.gameObject;
        _weaponHUD = null;

        if (legacyHudObject != null)
            legacyHudObject.SetActive(false);
    }

    private Vector3 ApplySpread(Vector3 direction)
    {
        float spreadAngle = Random.Range(-_recoil, _recoil);
        Quaternion rotation = Quaternion.AngleAxis(spreadAngle, Vector3.forward);
        return rotation * direction;
    }

    private void RecoilVisualization()
    {
        if (_aimOrigin == null)
            return;

        float distance = _debugRecoilDistance;
        Vector3 start = _aimOrigin.position;
        Vector3 forward = _aimOrigin.right;

        Debug.DrawLine(start, start + forward * distance, Color.white);

        Quaternion leftRot = Quaternion.AngleAxis(_recoil, Vector3.forward);
        Quaternion rightRot = Quaternion.AngleAxis(-_recoil, Vector3.forward);

        Vector3 leftDir = leftRot * forward;
        Vector3 rightDir = rightRot * forward;

        Debug.DrawLine(start, start + leftDir * distance, Color.red);
        Debug.DrawLine(start, start + rightDir * distance, Color.red);
    }

    public void SetWeapon(WeaponInstance weapon)
    {
        if (weapon == null || weapon.Stats == null)
        {
            Debug.LogError($"Cannot equip an invalid weapon on {name}.", this);
            return;
        }

        CancelReload();

        Weapon = weapon;

        _lastShotTime = 0f;
        _recoil = Weapon.Stats.MinRecoil;

        if (_weaponSprite && Weapon.Stats.WorldSprite != null)
            _weaponSprite.sprite = Weapon.Stats.WorldSprite;

        ApplyWeaponSpriteSorting();

        if (_crosshairController != null && Weapon.Stats.Crosshair != null)
        {
            _crosshairController.SetCrosshairSprite(Weapon.Stats.Crosshair);
            _crosshairController.SetReloading(false);
        }

        if (_weaponHUD != null)
        {
            if (Weapon.Stats.UISprite != null)
                _weaponHUD.SetWeaponInfo(Weapon.Stats.UISprite, Weapon.Stats.Title);

            _weaponHUD.SetReloading(false);
            _weaponHUD.SetReloadProgress(0f);
            RefreshAmmoHud();
        }

        if (_ammoUI != null)
        {
            _ammoUI.SetWeaponInfo(Weapon.Stats.UISprite, Weapon.Stats.Title);
            _ammoUI.SetReloading(false);
            _ammoUI.SetReloadProgress(0f);
            RefreshAmmoHud();
        }

        if (Weapon.CurrentAmmo <= 0)
            QueueAutoReload();
    }

    private void RefreshAmmoHud()
    {
        if (!HasValidWeapon())
            return;

        _weaponHUD?.SetWeaponAmmo(Weapon.CurrentAmmo, Weapon.ReserveAmmo);
        _ammoUI?.SetWeaponAmmo(Weapon.CurrentAmmo, Weapon.ReserveAmmo);
    }

    private void SetReloadingUi(bool isReloading)
    {
        _weaponHUD?.SetReloading(isReloading);
        _ammoUI?.SetReloading(isReloading);
    }

    private void SetReloadProgressUi(float progress)
    {
        _weaponHUD?.SetReloadProgress(progress);
        _ammoUI?.SetReloadProgress(progress);
    }
}
