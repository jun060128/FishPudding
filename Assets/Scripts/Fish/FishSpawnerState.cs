using System.Collections.Generic;

namespace FishPudding.Fish
{
    /// <summary>鱼群刷新器在运行时的可保存状态快照。</summary>
    public sealed class FishSpawnerState
    {
        public float SpawnTimer;
        public List<FishSpawnState> Fish = new List<FishSpawnState>();
    }
}
