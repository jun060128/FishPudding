using System;

namespace FishPudding.Save
{
    /// <summary>
    /// 单个存档槽的数据模型。修改字段时务必提升 <see cref="CurrentVersion"/>，
    /// 并在 <see cref="SaveDataMigrator"/> 中补充对应版本的迁移逻辑。
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 2;

        public int version = CurrentVersion;
        public long createdAtUtcTicks;
        public long lastSavedAtUtcTicks;
        public double playTimeSeconds;
        public PlayerSaveData player = new PlayerSaveData();
        public WeaponSaveData weapon = new WeaponSaveData();
        public FishSpawnerSaveData fish = new FishSpawnerSaveData();
    }
}
