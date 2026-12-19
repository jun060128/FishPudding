using System;
using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 暂停菜单视图：只负责按钮展示与发出请求事件，不包含流程逻辑。
    /// </summary>
    public sealed class PauseMenuView : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;

        public event Action ResumeRequested;
        public event Action SettingsRequested;
        public event Action MainMenuRequested;

        private void Awake()
        {
            if (_resumeButton == null || _settingsButton == null || _mainMenuButton == null)
            {
                Debug.LogError($"[{nameof(PauseMenuView)}] Button references are not assigned.", this);
                return;
            }

            _resumeButton.onClick.AddListener(OnResumeClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
            _mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void OnDestroy()
        {
            if (_resumeButton != null)
            {
                _resumeButton.onClick.RemoveListener(OnResumeClicked);
            }

            if (_settingsButton != null)
            {
                _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            }

            if (_mainMenuButton != null)
            {
                _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private void OnResumeClicked()
        {
            ResumeRequested?.Invoke();
        }

        private void OnSettingsClicked()
        {
            SettingsRequested?.Invoke();
        }

        private void OnMainMenuClicked()
        {
            MainMenuRequested?.Invoke();
        }
    }
}
