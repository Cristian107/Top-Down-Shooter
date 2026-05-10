using UnityEngine;

[RequireComponent(typeof(WeaponController))]
public class WeaponSwitching : MonoBehaviour
{
    [SerializeField] private WeaponStats[] _weapons;

    private WeaponInstance[] _instances;
    private int _currentWeaponIndex = 0;

    private WeaponController _weaponController;

    private void Awake()
    {
        _weaponController = GetComponent<WeaponController>();

        if (_weapons == null || _weapons.Length == 0)
        {
            Debug.LogError($"No weapons are assigned on {name}.", this);
            enabled = false;
            return;
        }

        _instances = new WeaponInstance[_weapons.Length];
        for (int i = 0; i < _weapons.Length; i++)
        {
            if (_weapons[i] == null)
            {
                Debug.LogError($"Weapon slot {i} is empty on {name}.", this);
                enabled = false;
                return;
            }

            _instances[i] = new WeaponInstance(_weapons[i]);
        }
    }

    private void Start()
    {
        if (_instances == null || _instances.Length == 0) return;

        _weaponController.SetWeapon(_instances[_currentWeaponIndex]);
    }

    private void Update()
    {
        if (_instances == null || _instances.Length == 0) return;

        HandleKeyboardWeaponSelect();
        HandleMouseScrollWeaponSelect();
    }

    private void HandleKeyboardWeaponSelect()
    {
        for (int i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + i) || Input.GetKeyDown(KeyCode.Keypad0 + i))
            {
                int index = (i == 0) ? _weapons.Length - 1 : i - 1;
                if (index >= 0 && index < _instances.Length)
                {
                    _currentWeaponIndex = index;
                    _weaponController.SetWeapon(_instances[_currentWeaponIndex]);
                }
                break;
            }
        }
    }

    private void HandleMouseScrollWeaponSelect()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll > 0f)
        {
            _currentWeaponIndex = (_currentWeaponIndex + 1) % _instances.Length;
            _weaponController.SetWeapon(_instances[_currentWeaponIndex]);
        }
        else if (scroll < 0f)
        {
            _currentWeaponIndex = (_currentWeaponIndex - 1 + _instances.Length) % _instances.Length;
            _weaponController.SetWeapon(_instances[_currentWeaponIndex]);
        }
    }
}
