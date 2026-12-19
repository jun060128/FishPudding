using System;
using UnityEngine;

namespace FishPudding.Save
{
    /// <summary>玩家在存档中的位置与视角快照。</summary>
    [Serializable]
    public sealed class PlayerSaveData
    {
        public Vector3 position;
        public float yaw;
        public float pitch;

        public PlayerSaveData Clone()
        {
            return new PlayerSaveData
            {
                position = position,
                yaw = yaw,
                pitch = pitch
            };
        }
    }
}
