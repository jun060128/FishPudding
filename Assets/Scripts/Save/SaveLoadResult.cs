namespace FishPudding.Save
{
    /// <summary>一次存档读取的结果。</summary>
    public sealed class SaveLoadResult
    {
        public SaveOperationStatus Status { get; }
        public SaveData Data { get; }

        public bool IsSuccess => Status == SaveOperationStatus.Success && Data != null;

        public SaveLoadResult(SaveOperationStatus status, SaveData data = null)
        {
            Status = status;
            Data = data;
        }
    }
}
