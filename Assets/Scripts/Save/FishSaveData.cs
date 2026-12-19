using System;
using UnityEngine;

namespace FishPudding.Save
{
    /// <summary>
    /// 存档中单条鱼的状态。鱼种 id 使用 FishDefinition 资产名。
    /// </summary>
    [Serializable]
    public sealed class FishSaveData
    {
        public string definitionId = string.Empty;
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;
        public Vector3 target;
        public float retargetTimer;
    }
}
