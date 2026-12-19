using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 第一人称 HUD 的纯展示层：只负责把数据渲染到界面，不包含任何游戏逻辑。
    /// 数据由后续的 Presenter / Controller 调用 Set* 方法推送，保持与玩法系统解耦。
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Text _currencyText;
        [SerializeField] private Text _weaponText;

        [Header("Formats")]
        [SerializeField] private string _currencyFormat = "FISH  {0}";
        [SerializeField] private string _weaponFormat = "WEAPON  {0}";

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void SetCurrency(long amount)
        {
            if (_currencyText == null)
            {
                return;
            }

            _currencyText.text = string.Format(_currencyFormat, amount);
        }

        public void SetWeapon(string displayName)
        {
            if (_weaponText == null)
            {
                return;
            }

            _weaponText.text = string.Format(_weaponFormat, displayName);
        }
    }
}
