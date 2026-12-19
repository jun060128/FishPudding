using System.Collections.Generic;

namespace FishPudding.Save
{
    /// <summary>
    /// 存档版本迁移入口。新增字段或改变结构时提升 SaveData.CurrentVersion，
    /// 并在这里按版本顺序把旧数据逐级升级到当前版本。
    /// </summary>
    public static class SaveDataMigrator
    {
        /// <summary>把读取到的数据迁移到当前版本并修正明显非法字段。</summary>
        public static bool TryMigrate(SaveData data, out SaveOperationStatus failureStatus)
        {
            failureStatus = SaveOperationStatus.Success;

            if (data == null)
            {
                failureStatus = SaveOperationStatus.Corrupted;
                return false;
            }

            if (data.version < 1 || data.version > SaveData.CurrentVersion)
            {
                failureStatus = SaveOperationStatus.UnsupportedVersion;
                return false;
            }

            if (data.version < 2)
            {
                // v1 -> v2：新增武器与鱼群数据；旧存档没有这些信息，使用默认值。
                data.weapon = new WeaponSaveData();
                data.fish = new FishSpawnerSaveData();
                data.version = 2;
            }

            if (data.version != SaveData.CurrentVersion)
            {
                failureStatus = SaveOperationStatus.UnsupportedVersion;
                return false;
            }

            Normalize(data);
            return true;
        }

        private static void Normalize(SaveData data)
        {
            if (data.player == null)
            {
                data.player = new PlayerSaveData();
            }

            if (data.weapon == null)
            {
                data.weapon = new WeaponSaveData();
            }

            if (data.weapon.equippedWeaponId == null)
            {
                data.weapon.equippedWeaponId = string.Empty;
            }

            if (data.fish == null)
            {
                data.fish = new FishSpawnerSaveData();
            }

            if (data.fish.fish == null)
            {
                data.fish.fish = new List<FishSaveData>();
            }

            data.fish.fish.RemoveAll(entry => entry == null);

            if (float.IsNaN(data.fish.spawnTimer) || float.IsInfinity(data.fish.spawnTimer) || data.fish.spawnTimer < 0f)
            {
                data.fish.spawnTimer = 0f;
            }

            if (double.IsNaN(data.playTimeSeconds) || double.IsInfinity(data.playTimeSeconds) || data.playTimeSeconds < 0d)
            {
                data.playTimeSeconds = 0d;
            }

            for (int i = 0; i < data.fish.fish.Count; i++)
            {
                FishSaveData fish = data.fish.fish[i];
                if (fish.definitionId == null)
                {
                    fish.definitionId = string.Empty;
                }

                if (float.IsNaN(fish.retargetTimer) || float.IsInfinity(fish.retargetTimer) || fish.retargetTimer < 0f)
                {
                    fish.retargetTimer = 0f;
                }
            }
        }
    }
}
