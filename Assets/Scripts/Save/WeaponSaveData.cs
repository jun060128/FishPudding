using System;

namespace FishPudding.Save
{
    /// <summary>
    /// 存档中的武器状态。武器 id 使用 WeaponDefinition 资产名，便于资产顺序调整。
    /// </summary>
    [Serializable]
    public sealed class WeaponSaveData
    {
        public string equippedWeaponId = string.Empty;
    }
}
