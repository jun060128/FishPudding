using UnityEngine;

namespace FishPudding.Fish
{
    /// <summary>单条鱼在运行时的可保存状态快照。</summary>
    public struct FishSpawnState
    {
        public string DefinitionId;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Target;
        public float RetargetTimer;
    }
}
