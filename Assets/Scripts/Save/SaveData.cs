using System;

namespace FishPudding.Save
{
    /// <summary>
    /// 单个存档槽的数据模型。修改字段时务必提升 <see cref="CurrentVersion"/>，
    /// 并在读取时补充对应版本的迁移逻辑。
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public long createdAtUtcTicks;
        public long lastSavedAtUtcTicks;
        public double playTimeSeconds;
        public PlayerSaveData player = new PlayerSaveData();
    }
}
