using System;
using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 主菜单视图：只负责按钮展示与发出请求事件，不包含流程逻辑。
    /// </summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _settingsButton;

        public event Action StartRequested;
        public event Action SettingsRequested;

        private void Awake()
        {
            if (_startButton == null || _settingsButton == null)
            {
                Debug.LogError($"[{nameof(MainMenuView)}] Button references are not assigned.", this);
                return;
            }

            _startButton.onClick.AddListener(OnStartClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        private void OnDestroy()
        {
            if (_startButton != null)
            {
                _startButton.onClick.RemoveListener(OnStartClicked);
            }

            if (_settingsButton != null)
            {
                _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private void OnStartClicked()
        {
            StartRequested?.Invoke();
        }

        private void OnSettingsClicked()
        {
            SettingsRequested?.Invoke();
        }
    }
}
