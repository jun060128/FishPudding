namespace FishPudding.Save
{
    /// <summary>展示存档槽所需的只读元数据。</summary>
    public sealed class SaveSlotInfo
    {
        public int SlotIndex { get; }
        public SaveSlotState State { get; }
        public long LastSavedAtUtcTicks { get; }
        public double PlayTimeSeconds { get; }

        public SaveSlotInfo(int slotIndex, SaveSlotState state, long lastSavedAtUtcTicks, double playTimeSeconds)
        {
            SlotIndex = slotIndex;
            State = state;
            LastSavedAtUtcTicks = lastSavedAtUtcTicks;
            PlayTimeSeconds = playTimeSeconds;
        }
    }
}
