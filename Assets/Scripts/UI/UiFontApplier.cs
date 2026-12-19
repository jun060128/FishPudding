using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 运行时为界面文字应用支持中文的系统动态字体（优先微软雅黑）。
    /// 不把系统字体文件复制进工程，Windows 平台开箱可用。
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class UiFontApplier : MonoBehaviour
    {
        private static readonly string[] PreferredFonts = { "Microsoft YaHei", "SimHei", "Arial" };

        [SerializeField] private int _fontSize = 24;

        private Font _font;

        private void Awake()
        {
            _font = Font.CreateDynamicFontFromOSFont(PreferredFonts, Mathf.Max(1, _fontSize));
            if (_font == null)
            {
                Debug.LogWarning($"[{nameof(UiFontApplier)}] No suitable OS font found; UI text may not render.", this);
                return;
            }

            foreach (Text text in GetComponentsInChildren<Text>(true))
            {
                text.font = _font;
            }
        }
    }
}
