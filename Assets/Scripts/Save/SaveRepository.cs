using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace FishPudding.Save
{
    /// <summary>
    /// 存档文件仓库：负责槽位文件读写、原子替换、备份恢复与元数据查询。
    /// 不包含任何游戏进度逻辑，便于替换存储介质与单独测试。
    /// </summary>
    public sealed class SaveRepository
    {
        public const int SlotCount = 3;

        private const string SlotPrefix = "slot_";
        private const string SlotExtension = ".json";
        private const string TempExtension = ".tmp";
        private const string BackupExtension = ".bak";
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        private readonly string _rootDirectory;

        public string RootDirectory => _rootDirectory;

        public SaveRepository(string rootDirectory)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory))
            {
                throw new ArgumentException("Save root directory is required.", nameof(rootDirectory));
            }

            _rootDirectory = rootDirectory;
            Directory.CreateDirectory(_rootDirectory);
        }

        public bool IsValidSlotIndex(int slotIndex)
        {
            return slotIndex >= 0 && slotIndex < SlotCount;
        }

        public SaveSlotInfo GetSlotInfo(int slotIndex)
        {
            EnsureValidSlotIndex(slotIndex);

            if (!HasSaveFiles(slotIndex))
            {
                return new SaveSlotInfo(slotIndex, SaveSlotState.Empty, 0L, 0d);
            }

            SaveLoadResult result = Load(slotIndex);
            if (!result.IsSuccess)
            {
                return new SaveSlotInfo(slotIndex, SaveSlotState.Corrupted, 0L, 0d);
            }

            SaveData data = result.Data;
            return new SaveSlotInfo(slotIndex, SaveSlotState.Valid, data.lastSavedAtUtcTicks, data.playTimeSeconds);
        }

        public SaveSlotInfo[] GetAllSlotInfos()
        {
            var infos = new SaveSlotInfo[SlotCount];
            for (int i = 0; i < SlotCount; i++)
            {
                infos[i] = GetSlotInfo(i);
            }

            return infos;
        }

        public SaveLoadResult Load(int slotIndex)
        {
            EnsureValidSlotIndex(slotIndex);

            SaveLoadResult mainResult = ReadFile(GetSlotPath(slotIndex));
            if (mainResult.IsSuccess)
            {
                return mainResult;
            }

            if (mainResult.Status == SaveOperationStatus.NotFound)
            {
                // 主文件不存在时，尝试从备份恢复（例如主文件被意外删除）。
                return ReadFile(GetBackupPath(slotIndex));
            }

            SaveLoadResult backupResult = ReadFile(GetBackupPath(slotIndex));
            if (backupResult.IsSuccess)
            {
                Debug.LogWarning(
                    $"[{nameof(SaveRepository)}] Slot {slotIndex} primary save failed " +
                    $"({mainResult.Status}); loaded backup save.");
                return backupResult;
            }

            return mainResult;
        }

        public bool Save(int slotIndex, SaveData data)
        {
            EnsureValidSlotIndex(slotIndex);
            if (data == null)
            {
                Debug.LogError($"[{nameof(SaveRepository)}] Cannot save null data (slot {slotIndex}).");
                return false;
            }

            string mainPath = GetSlotPath(slotIndex);
            string tempPath = mainPath + TempExtension;
            string backupPath = GetBackupPath(slotIndex);

            try
            {
                Directory.CreateDirectory(_rootDirectory);
                data.version = SaveData.CurrentVersion;
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(tempPath, json, Utf8NoBom);

                if (File.Exists(mainPath))
                {
                    // 原子替换，并把旧存档保留为 .bak 备份。
                    File.Replace(tempPath, mainPath, backupPath, true);
                }
                else
                {
                    File.Move(tempPath, mainPath);
                }

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[{nameof(SaveRepository)}] Failed to save slot {slotIndex}: {e.Message}");
                TryDeleteFile(tempPath);
                return false;
            }
        }

        public bool Delete(int slotIndex)
        {
            EnsureValidSlotIndex(slotIndex);

            string mainPath = GetSlotPath(slotIndex);
            bool success = TryDeleteFile(mainPath);
            success &= TryDeleteFile(mainPath + TempExtension);
            success &= TryDeleteFile(GetBackupPath(slotIndex));
            return success;
        }

        private bool HasSaveFiles(int slotIndex)
        {
            return File.Exists(GetSlotPath(slotIndex)) || File.Exists(GetBackupPath(slotIndex));
        }

        private SaveLoadResult ReadFile(string path)
        {
            if (!File.Exists(path))
            {
                return new SaveLoadResult(SaveOperationStatus.NotFound);
            }

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new SaveLoadResult(SaveOperationStatus.Corrupted);
                }

                SaveData data = JsonUtility.FromJson<SaveData>(json);
                if (data == null)
                {
                    return new SaveLoadResult(SaveOperationStatus.Corrupted);
                }

                if (data.version != SaveData.CurrentVersion)
                {
                    return new SaveLoadResult(SaveOperationStatus.UnsupportedVersion);
                }

                if (data.player == null)
                {
                    data.player = new PlayerSaveData();
                }

                return new SaveLoadResult(SaveOperationStatus.Success, data);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[{nameof(SaveRepository)}] Failed to read save file '{path}': {e.Message}");
                return new SaveLoadResult(SaveOperationStatus.Corrupted);
            }
        }

        private static bool TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[{nameof(SaveRepository)}] Failed to delete '{path}': {e.Message}");
                return false;
            }
        }

        private string GetSlotPath(int slotIndex)
        {
            return Path.Combine(_rootDirectory, SlotPrefix + slotIndex + SlotExtension);
        }

        private string GetBackupPath(int slotIndex)
        {
            return GetSlotPath(slotIndex) + BackupExtension;
        }

        private void EnsureValidSlotIndex(int slotIndex)
        {
            if (!IsValidSlotIndex(slotIndex))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(slotIndex),
                    slotIndex,
                    $"Slot index must be in [0, {SlotCount - 1}].");
            }
        }
    }
}
