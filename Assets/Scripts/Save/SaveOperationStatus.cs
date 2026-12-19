namespace FishPudding.Save
{
    /// <summary>存档读取操作的结果状态。</summary>
    public enum SaveOperationStatus
    {
        Success,
        NotFound,
        Corrupted,
        UnsupportedVersion,
        IoError
    }
}
