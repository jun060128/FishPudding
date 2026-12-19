using System;
using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 设置界面视图：展示并上报鼠标灵敏度与主音量，不直接修改玩家或音频系统。
    /// </summary>
    public sealed class SettingsView : MonoBehaviour
    {
        [Header("Sensitivity")]
        [SerializeField] private Slider _sensitivitySlider;
        [SerializeField] private Text _sensitivityValueText;

        [Header("Volume")]
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private Text _volumeValueText;

        [Header("Navigation")]
        [SerializeField] private Button _backButton;

        public event Action<float> SensitivityChanged;
        public event Action<float> VolumeChanged;
        public event Action BackRequested;

        private void Awake()
        {
            if (_sensitivitySlider == null || _volumeSlider == null || _backButton == null)
            {
                Debug.LogError($"[{nameof(SettingsView)}] Control references are not assigned.", this);
                return;
            }

            _sensitivitySlider.onValueChanged.AddListener(OnSensitivitySliderChanged);
            _volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
            _backButton.onClick.AddListener(OnBackClicked);
            RefreshValueTexts();
        }

        private void OnDestroy()
        {
            if (_sensitivitySlider != null)
            {
                _sensitivitySlider.onValueChanged.RemoveListener(OnSensitivitySliderChanged);
            }

            if (_volumeSlider != null)
            {
                _volumeSlider.onValueChanged.RemoveListener(OnVolumeSliderChanged);
            }

            if (_backButton != null)
            {
                _backButton.onClick.RemoveListener(OnBackClicked);
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        /// <summary>用外部数值初始化滑块，不触发变更事件。</summary>
        public void ShowValues(float sensitivity, float volume)
        {
            if (_sensitivitySlider != null)
            {
                _sensitivitySlider.SetValueWithoutNotify(
                    Mathf.Clamp(sensitivity, _sensitivitySlider.minValue, _sensitivitySlider.maxValue));
            }

            if (_volumeSlider != null)
            {
                _volumeSlider.SetValueWithoutNotify(
                    Mathf.Clamp(volume, _volumeSlider.minValue, _volumeSlider.maxValue));
            }

            RefreshValueTexts();
        }

        private void OnSensitivitySliderChanged(float value)
        {
            RefreshValueTexts();
            SensitivityChanged?.Invoke(value);
        }

        private void OnVolumeSliderChanged(float value)
        {
            RefreshValueTexts();
            VolumeChanged?.Invoke(value);
        }

        private void OnBackClicked()
        {
            BackRequested?.Invoke();
        }

        private void RefreshValueTexts()
        {
            if (_sensitivityValueText != null && _sensitivitySlider != null)
            {
                _sensitivityValueText.text = _sensitivitySlider.value.ToString("0.00");
            }

            if (_volumeValueText != null && _volumeSlider != null)
            {
                _volumeValueText.text = Mathf.RoundToInt(_volumeSlider.value * 100f) + "%";
            }
        }
    }
}
