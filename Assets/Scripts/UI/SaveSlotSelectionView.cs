using System;
using System.Collections.Generic;
using FishPudding.Save;
using UnityEngine;
using UnityEngine.UI;

namespace FishPudding.UI
{
    /// <summary>
    /// 存档选择界面视图：展示槽位列表，并上报选择、删除与返回请求。
    /// </summary>
    public sealed class SaveSlotSelectionView : MonoBehaviour
    {
        [Header("Slots")]
        [SerializeField] private SaveSlotView[] _slots;

        [Header("Navigation")]
        [SerializeField] private Button _backButton;

        public event Action<int> SlotSelected;
        public event Action<int> SlotDeleteRequested;
        public event Action BackRequested;

        private void Awake()
        {
            if (_backButton == null || _slots == null || _slots.Length == 0)
            {
                Debug.LogError($"[{nameof(SaveSlotSelectionView)}] References are not assigned.", this);
                return;
            }

            _backButton.onClick.AddListener(OnBackClicked);

            foreach (SaveSlotView slot in _slots)
            {
                if (slot == null)
                {
                    continue;
                }

                slot.Selected += OnSlotSelected;
                slot.DeleteRequested += OnSlotDeleteRequested;
            }
        }

        private void OnDestroy()
        {
            if (_backButton != null)
            {
                _backButton.onClick.RemoveListener(OnBackClicked);
            }

            if (_slots == null)
            {
                return;
            }

            foreach (SaveSlotView slot in _slots)
            {
                if (slot == null)
                {
                    continue;
                }

                slot.Selected -= OnSlotSelected;
                slot.DeleteRequested -= OnSlotDeleteRequested;
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        /// <summary>把最新的存档槽元数据刷新到界面。</summary>
        public void BindSlots(IReadOnlyList<SaveSlotInfo> slots)
        {
            if (_slots == null || slots == null)
            {
                return;
            }

            foreach (SaveSlotView slotView in _slots)
            {
                if (slotView == null)
                {
                    continue;
                }

                for (int i = 0; i < slots.Count; i++)
                {
                    SaveSlotInfo info = slots[i];
                    if (info != null && info.SlotIndex == slotView.SlotIndex)
                    {
                        slotView.Bind(info);
                        break;
                    }
                }
            }
        }

        private void OnSlotSelected(SaveSlotView view)
        {
            SlotSelected?.Invoke(view.SlotIndex);
        }

        private void OnSlotDeleteRequested(SaveSlotView view)
        {
            SlotDeleteRequested?.Invoke(view.SlotIndex);
        }

        private void OnBackClicked()
        {
            BackRequested?.Invoke();
        }
    }
}
