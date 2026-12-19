using System;
using System.Collections.Generic;

namespace FishPudding.Save
{
    /// <summary>存档中鱼群刷新器与当前所有鱼的状态。</summary>
    [Serializable]
    public sealed class FishSpawnerSaveData
    {
        public float spawnTimer;
        public List<FishSaveData> fish = new List<FishSaveData>();
    }
}
