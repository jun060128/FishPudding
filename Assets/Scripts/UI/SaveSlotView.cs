using System;
using FishPudding.Save;
using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 单个存档槽的展示与删除二次确认，不直接操作存档文件。
    /// </summary>
    public sealed class SaveSlotView : MonoBehaviour
    {
        private const float DeleteConfirmSeconds = 3f;

        [Header("Slot")]
        [SerializeField] private int _slotIndex;
        [SerializeField] private Text _titleText;
        [SerializeField] private Text _statusText;

        [Header("Buttons")]
        [SerializeField] private Button _selectButton;
        [SerializeField] private Button _deleteButton;
        [SerializeField] private Text _deleteButtonLabel;

        private bool _isConfirmingDelete;

        public int SlotIndex => _slotIndex;

        public event Action<SaveSlotView> Selected;
        public event Action<SaveSlotView> DeleteRequested;

        private void Awake()
        {
            if (_selectButton == null || _deleteButton == null)
            {
                Debug.LogError($"[{nameof(SaveSlotView)}] Button references are not assigned.", this);
                return;
            }

            _selectButton.onClick.AddListener(OnSelectClicked);
            _deleteButton.onClick.AddListener(OnDeleteClicked);
        }

        private void OnDestroy()
        {
            if (_selectButton != null)
            {
                _selectButton.onClick.RemoveListener(OnSelectClicked);
            }

            if (_deleteButton != null)
            {
                _deleteButton.onClick.RemoveListener(OnDeleteClicked);
            }
        }

        private void OnDisable()
        {
            CancelDeleteConfirmation();
        }

        public void Bind(SaveSlotInfo info)
        {
            if (info == null)
            {
                return;
            }

            CancelDeleteConfirmation();

            if (_titleText != null)
            {
                _titleText.text = "存档 " + (info.SlotIndex + 1);
            }

            if (_selectButton != null)
            {
                _selectButton.interactable = info.State != SaveSlotState.Corrupted;
            }

            if (_deleteButton != null)
            {
                _deleteButton.gameObject.SetActive(info.State != SaveSlotState.Empty);
            }

            if (_statusText != null)
            {
                _statusText.text = BuildStatusText(info);
            }
        }

        private static string BuildStatusText(SaveSlotInfo info)
        {
            switch (info.State)
            {
                case SaveSlotState.Valid:
                    return string.Format(
                        "上次保存 {0}   ·   游玩时间 {1}",
                        FormatLocalTime(info.LastSavedAtUtcTicks),
                        FormatPlayTime(info.PlayTimeSeconds));
                case SaveSlotState.Corrupted:
                    return "存档损坏 · 无法读取，删除后可重新使用";
                default:
                    return "空存档 · 点击开始新游戏";
            }
        }

        private static string FormatLocalTime(long utcTicks)
        {
            if (utcTicks <= 0)
            {
                return "--";
            }

            return new DateTime(utcTicks, DateTimeKind.Utc).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        }

        private static string FormatPlayTime(double seconds)
        {
            if (double.IsNaN(seconds) || seconds < 0d)
            {
                seconds = 0d;
            }

            TimeSpan time = TimeSpan.FromSeconds(seconds);
            return string.Format("{0:00}:{1:00}:{2:00}", (int)time.TotalHours, time.Minutes, time.Seconds);
        }

        private void OnSelectClicked()
        {
            if (_selectButton != null && _selectButton.interactable)
            {
                Selected?.Invoke(this);
            }
        }

        private void OnDeleteClicked()
        {
            if (!_isConfirmingDelete)
            {
                _isConfirmingDelete = true;
                SetDeleteLabel("确认删除");
                CancelInvoke();
                Invoke(nameof(CancelDeleteConfirmation), DeleteConfirmSeconds);
                return;
            }

            CancelDeleteConfirmation();
            DeleteRequested?.Invoke(this);
        }

        private void CancelDeleteConfirmation()
        {
            CancelInvoke();
            _isConfirmingDelete = false;
            SetDeleteLabel("删除");
        }

        private void SetDeleteLabel(string value)
        {
            if (_deleteButtonLabel != null)
            {
                _deleteButtonLabel.text = value;
            }
        }
    }
}
