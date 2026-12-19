using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FishPudding.Weapons
{
    /// <summary>
    /// 武器选择与第一人称视图展示：只负责切换当前武器，并把对应视图挂在视角节点下。
    /// 不包含开火、弹药、后坐力或动画逻辑。
    /// </summary>
    public sealed class WeaponController : MonoBehaviour
    {
        private const string GameplayMapName = "Player";
        private const string Weapon1ActionName = "Weapon1";
        private const string Weapon2ActionName = "Weapon2";

        [Header("Weapons")]
        [SerializeField] private WeaponDefinition[] _weapons;
        [Tooltip("武器视图的父节点，通常为相机下的右手锚点。")]
        [SerializeField] private Transform _viewRoot;
        [SerializeField] private int _defaultIndex;

        [Header("Input")]
        [SerializeField] private InputActionAsset _actions;

        private InputAction _weapon1Action;
        private InputAction _weapon2Action;
        private GameObject _currentView;
        private int _currentIndex = -1;

        public event Action<WeaponDefinition> WeaponChanged;

        public WeaponDefinition CurrentWeapon
        {
            get
            {
                if (_weapons == null || _currentIndex < 0 || _currentIndex >= _weapons.Length)
                {
                    return null;
                }

                return _weapons[_currentIndex];
            }
        }

        private void Awake()
        {
            ResolveActions();

            if (_weapons == null || _weapons.Length == 0)
            {
                Debug.LogWarning($"[{nameof(WeaponController)}] No weapons assigned.", this);
                return;
            }

            SelectWeapon(Mathf.Clamp(_defaultIndex, 0, _weapons.Length - 1));
        }

        private void OnEnable()
        {
            _weapon1Action?.Enable();
            _weapon2Action?.Enable();
        }

        private void OnDisable()
        {
            _weapon1Action?.Disable();
            _weapon2Action?.Disable();
        }

        private void Update()
        {
            if (_weapon1Action != null && _weapon1Action.WasPressedThisFrame())
            {
                SelectWeapon(0);
            }

            if (_weapon2Action != null && _weapon2Action.WasPressedThisFrame())
            {
                SelectWeapon(1);
            }
        }

        /// <summary>选择武器槽位；索引对应 Inspector 中武器列表的顺序。</summary>
        public void SelectWeapon(int index)
        {
            if (_weapons == null || index < 0 || index >= _weapons.Length || _currentIndex == index)
            {
                return;
            }

            WeaponDefinition definition = _weapons[index];
            if (definition == null)
            {
                Debug.LogWarning($"[{nameof(WeaponController)}] Weapon slot {index} has no definition.", this);
                return;
            }

            _currentIndex = index;
            RebuildView(definition);
            WeaponChanged?.Invoke(definition);
        }

        /// <summary>当前武器的定义资产名，作为存档中的武器 id。</summary>
        public string CurrentWeaponId
        {
            get
            {
                WeaponDefinition weapon = CurrentWeapon;
                return weapon != null ? weapon.name : string.Empty;
            }
        }

        /// <summary>按定义资产名选择武器；成功后返回 true。</summary>
        public bool SelectWeaponById(string weaponId)
        {
            if (string.IsNullOrEmpty(weaponId) || _weapons == null)
            {
                return false;
            }

            for (int i = 0; i < _weapons.Length; i++)
            {
                if (_weapons[i] != null && _weapons[i].name == weaponId)
                {
                    SelectWeapon(i);
                    return true;
                }
            }

            return false;
        }

        /// <summary>选择默认武器（旧存档缺少武器数据或找不到存档武器时的回退）。</summary>
        public void SelectDefaultWeapon()
        {
            if (_weapons == null || _weapons.Length == 0)
            {
                return;
            }

            SelectWeapon(Mathf.Clamp(_defaultIndex, 0, _weapons.Length - 1));
        }

        private void RebuildView(WeaponDefinition definition)
        {
            if (_currentView != null)
            {
                _currentView.SetActive(false);
                Destroy(_currentView);
                _currentView = null;
            }

            if (_viewRoot == null)
            {
                Debug.LogError($"[{nameof(WeaponController)}] View root is not assigned.", this);
                return;
            }

            if (definition.ViewPrefab == null)
            {
                Debug.LogWarning($"[{nameof(WeaponController)}] Weapon '{definition.name}' has no view prefab.", this);
                return;
            }

            _currentView = Instantiate(definition.ViewPrefab, _viewRoot, false);
        }

        private void ResolveActions()
        {
            _weapon1Action = null;
            _weapon2Action = null;

            if (_actions == null)
            {
                Debug.LogError($"[{nameof(WeaponController)}] Input actions asset is not assigned.", this);
                return;
            }

            InputActionMap map = _actions.FindActionMap(GameplayMapName, throwIfNotFound: false);
            if (map == null)
            {
                Debug.LogError($"[{nameof(WeaponController)}] Action map '{GameplayMapName}' was not found.", this);
                return;
            }

            _weapon1Action = map.FindAction(Weapon1ActionName, throwIfNotFound: false);
            _weapon2Action = map.FindAction(Weapon2ActionName, throwIfNotFound: false);

            if (_weapon1Action == null || _weapon2Action == null)
            {
                Debug.LogError(
                    $"[{nameof(WeaponController)}] Actions '{GameplayMapName}/{Weapon1ActionName}' and " +
                    $"'{GameplayMapName}/{Weapon2ActionName}' must exist in the input actions asset.",
                    this);
            }
        }
    }
}
