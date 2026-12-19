using UnityEngine;

namespace FishPudding.Fish
{
    /// <summary>
    /// 鱼种的数据定义：目前只包含显示名与视图预制体。
    /// 新增鱼种时创建新的 Definition 资产，并加入 FishSpawner 的鱼种列表。
    /// </summary>
    [CreateAssetMenu(menuName = "FishPudding/Fish Definition", fileName = "NewFish")]
    public sealed class FishDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private GameObject _viewPrefab;

        /// <summary>鱼种名称。</summary>
        public string DisplayName => _displayName;

        /// <summary>鱼的外观预制体（纯展示，不包含逻辑脚本）。</summary>
        public GameObject ViewPrefab => _viewPrefab;
    }
}
