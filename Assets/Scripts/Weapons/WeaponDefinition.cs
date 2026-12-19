using UnityEngine;

namespace FishPudding.Weapons
{
    /// <summary>
    /// 武器数据定义：目前只包含显示名与视图预制体。
    /// 新增武器时创建新的 Definition 资产，并加入 WeaponController 的武器列表。
    /// </summary>
    [CreateAssetMenu(menuName = "FishPudding/Weapon Definition", fileName = "NewWeapon")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private GameObject _viewPrefab;

        /// <summary>显示在 HUD 上的名称。</summary>
        public string DisplayName => _displayName;

        /// <summary>挂在视角节点下的武器视图预制体。</summary>
        public GameObject ViewPrefab => _viewPrefab;
    }
}
