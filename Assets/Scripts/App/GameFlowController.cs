using System;
using System.IO;
using FishPudding.Player;
using FishPudding.Save;
using FishPudding.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FishPudding.App
{
    /// <summary>
    /// 全局流程协调者：管理主菜单、存档选择、游戏中、暂停与设置之间的切换。
    /// 负责鼠标锁定、时间缩放、玩家输入开关、设置持久化，以及存档的读写与自动保存。
    /// </summary>
    public sealed class GameFlowController : MonoBehaviour
    {
        private const string SensitivityPrefKey = "FishPudding.Settings.LookSensitivity";
        private const string VolumePrefKey = "FishPudding.Settings.MasterVolume";
        private const float DefaultSensitivity = 0.1f;
        private const float DefaultVolume = 0.8f;
        private const string SaveFolderName = "Saves";

        [Header("Gameplay")]
        [SerializeField] private PlayerInputReader _inputReader;
        [SerializeField] private PlayerLookController _lookController;

        [Header("UI")]
        [SerializeField] private HudView _hudView;
        [SerializeField] private MainMenuView _mainMenuView;
        [SerializeField] private SaveSlotSelectionView _saveSelectionView;
        [SerializeField] private SettingsView _settingsView;
        [SerializeField] private PauseMenuView _pauseMenuView;

        [Header("Saving")]
        [Tooltip("游戏进行中自动保存的间隔（秒）。")]
        [SerializeField, Min(1f)] private float _autoSaveIntervalSeconds = 30f;

        private GameFlowState _state = GameFlowState.MainMenu;
        private GameFlowState _settingsReturnState = GameFlowState.MainMenu;
        private float _lookSensitivity;
        private float _masterVolume;
        private SaveRepository _saveRepository;
        private SaveData _activeSave;
        private int _activeSlotIndex = -1;
        private PlayerSaveData _initialPlayerSnapshot;
        private float _autoSaveTimer;

        public GameFlowState State => _state;

        private void Awake()
        {
            try
            {
                _saveRepository = new SaveRepository(Path.Combine(Application.persistentDataPath, SaveFolderName));
            }
            catch (Exception e)
            {
                Debug.LogError($"[{nameof(GameFlowController)}] Failed to initialize save repository: {e.Message}");
                _saveRepository = null;
            }

            _lookSensitivity = Mathf.Max(0.0001f, PlayerPrefs.GetFloat(SensitivityPrefKey, DefaultSensitivity));
            _masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePrefKey, DefaultVolume));
            ApplySettings();
            SetState(GameFlowState.MainMenu);
        }

        private void Start()
        {
            _initialPlayerSnapshot = CapturePlayerSnapshot();
        }

        private void OnEnable()
        {
            if (_mainMenuView != null)
            {
                _mainMenuView.StartRequested += OnStartRequested;
                _mainMenuView.SettingsRequested += OnMainMenuSettingsRequested;
            }

            if (_saveSelectionView != null)
            {
                _saveSelectionView.SlotSelected += OnSlotSelected;
                _saveSelectionView.SlotDeleteRequested += OnSlotDeleteRequested;
                _saveSelectionView.BackRequested += OnSaveSelectionBackRequested;
            }

            if (_pauseMenuView != null)
            {
                _pauseMenuView.ResumeRequested += OnResumeRequested;
                _pauseMenuView.SettingsRequested += OnPauseSettingsRequested;
                _pauseMenuView.MainMenuRequested += OnMainMenuRequested;
            }

            if (_settingsView != null)
            {
                _settingsView.SensitivityChanged += OnSensitivityChanged;
                _settingsView.VolumeChanged += OnVolumeChanged;
                _settingsView.BackRequested += OnSettingsBackRequested;
            }
        }

        private void OnDisable()
        {
            if (_mainMenuView != null)
            {
                _mainMenuView.StartRequested -= OnStartRequested;
                _mainMenuView.SettingsRequested -= OnMainMenuSettingsRequested;
            }

            if (_saveSelectionView != null)
            {
                _saveSelectionView.SlotSelected -= OnSlotSelected;
                _saveSelectionView.SlotDeleteRequested -= OnSlotDeleteRequested;
                _saveSelectionView.BackRequested -= OnSaveSelectionBackRequested;
            }

            if (_pauseMenuView != null)
            {
                _pauseMenuView.ResumeRequested -= OnResumeRequested;
                _pauseMenuView.SettingsRequested -= OnPauseSettingsRequested;
                _pauseMenuView.MainMenuRequested -= OnMainMenuRequested;
            }

            if (_settingsView != null)
            {
                _settingsView.SensitivityChanged -= OnSensitivityChanged;
                _settingsView.VolumeChanged -= OnVolumeChanged;
                _settingsView.BackRequested -= OnSettingsBackRequested;
            }

            if (Application.isPlaying)
            {
                Time.timeScale = 1f;
                SetCursorLocked(false);
            }
        }

        private void Update()
        {
            UpdateAutoSave();

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            {
                return;
            }

            switch (_state)
            {
                case GameFlowState.Playing:
                    SetState(GameFlowState.Paused);
                    SaveActiveSession();
                    break;
                case GameFlowState.Paused:
                    SetState(GameFlowState.Playing);
                    break;
                case GameFlowState.Settings:
                    SetState(_settingsReturnState);
                    break;
                case GameFlowState.SaveSelection:
                    SetState(GameFlowState.MainMenu);
                    break;
            }
        }

        private void UpdateAutoSave()
        {
            if (_state != GameFlowState.Playing || _activeSave == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            _activeSave.playTimeSeconds += deltaTime;
            _autoSaveTimer += deltaTime;

            if (_autoSaveTimer >= _autoSaveIntervalSeconds)
            {
                _autoSaveTimer = 0f;
                SaveActiveSession();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (_state != GameFlowState.Playing)
            {
                return;
            }

            if (hasFocus)
            {
                SetCursorLocked(true);
            }
            else
            {
                SaveActiveSession();
            }
        }

        private void OnApplicationQuit()
        {
            SaveActiveSession();
            PlayerPrefs.Save();
        }

        private void SetState(GameFlowState state)
        {
            _state = state;

            bool isSaveSelection = state == GameFlowState.SaveSelection;
            bool isPlaying = state == GameFlowState.Playing;
            bool isPaused = state == GameFlowState.Paused;
            bool isSettings = state == GameFlowState.Settings;

            if (_inputReader != null)
            {
                _inputReader.enabled = isPlaying;
            }

            bool keepPaused = isPaused || (isSettings && _settingsReturnState == GameFlowState.Paused);
            Time.timeScale = keepPaused ? 0f : 1f;
            SetCursorLocked(isPlaying);

            if (_hudView != null)
            {
                _hudView.SetVisible(isPlaying);
            }

            if (_mainMenuView != null)
            {
                _mainMenuView.SetVisible(state == GameFlowState.MainMenu);
            }

            if (_pauseMenuView != null)
            {
                _pauseMenuView.SetVisible(isPaused);
            }

            if (_saveSelectionView != null)
            {
                if (isSaveSelection)
                {
                    RefreshSaveSelection();
                }

                _saveSelectionView.SetVisible(isSaveSelection);
            }

            if (_settingsView != null)
            {
                if (isSettings)
                {
                    _settingsView.ShowValues(_lookSensitivity, _masterVolume);
                }

                _settingsView.SetVisible(isSettings);
            }
        }

        private void OnStartRequested()
        {
            SetState(GameFlowState.SaveSelection);
        }

        private void OnSlotSelected(int slotIndex)
        {
            if (_saveRepository == null || !_saveRepository.IsValidSlotIndex(slotIndex))
            {
                return;
            }

            SaveLoadResult result = _saveRepository.Load(slotIndex);
            SaveData data;

            if (result.IsSuccess)
            {
                data = result.Data;
            }
            else if (result.Status == SaveOperationStatus.NotFound)
            {
                data = CreateNewSaveData();
                _saveRepository.Save(slotIndex, data);
            }
            else
            {
                Debug.LogWarning($"[{nameof(GameFlowController)}] Cannot load save slot {slotIndex}: {result.Status}");
                RefreshSaveSelection();
                return;
            }

            BeginSession(slotIndex, data);
        }

        private void OnSlotDeleteRequested(int slotIndex)
        {
            if (_saveRepository == null || !_saveRepository.IsValidSlotIndex(slotIndex))
            {
                return;
            }

            if (_saveRepository.Delete(slotIndex) && _activeSlotIndex == slotIndex)
            {
                ClearActiveSession();
            }

            RefreshSaveSelection();
        }

        private void OnSaveSelectionBackRequested()
        {
            SetState(GameFlowState.MainMenu);
        }

        private void RefreshSaveSelection()
        {
            if (_saveSelectionView != null && _saveRepository != null)
            {
                _saveSelectionView.BindSlots(_saveRepository.GetAllSlotInfos());
            }
        }

        private void BeginSession(int slotIndex, SaveData data)
        {
            _activeSlotIndex = slotIndex;
            _activeSave = data;
            _autoSaveTimer = 0f;
            ApplyPlayerSnapshot(data.player);
            SetState(GameFlowState.Playing);
        }

        private void SaveActiveSession()
        {
            if (_saveRepository == null || _activeSlotIndex < 0 || _activeSave == null)
            {
                return;
            }

            _activeSave.lastSavedAtUtcTicks = DateTime.UtcNow.Ticks;
            _activeSave.player = CapturePlayerSnapshot();
            _saveRepository.Save(_activeSlotIndex, _activeSave);
        }

        private void ClearActiveSession()
        {
            _activeSlotIndex = -1;
            _activeSave = null;
            _autoSaveTimer = 0f;
        }

        private SaveData CreateNewSaveData()
        {
            long now = DateTime.UtcNow.Ticks;
            PlayerSaveData snapshot = _initialPlayerSnapshot != null
                ? _initialPlayerSnapshot.Clone()
                : CapturePlayerSnapshot();

            return new SaveData
            {
                version = SaveData.CurrentVersion,
                createdAtUtcTicks = now,
                lastSavedAtUtcTicks = now,
                playTimeSeconds = 0d,
                player = snapshot
            };
        }

        private PlayerSaveData CapturePlayerSnapshot()
        {
            if (_lookController == null)
            {
                return new PlayerSaveData();
            }

            Transform playerRoot = _lookController.transform;
            return new PlayerSaveData
            {
                position = playerRoot.position,
                yaw = _lookController.Yaw,
                pitch = _lookController.Pitch
            };
        }

        private void ApplyPlayerSnapshot(PlayerSaveData snapshot)
        {
            if (snapshot == null || _lookController == null)
            {
                return;
            }

            _lookController.transform.position = snapshot.position;
            _lookController.RestoreView(snapshot.yaw, snapshot.pitch);
        }

        private void OnMainMenuSettingsRequested()
        {
            OpenSettings(GameFlowState.MainMenu);
        }

        private void OnPauseSettingsRequested()
        {
            OpenSettings(GameFlowState.Paused);
        }

        private void OpenSettings(GameFlowState returnState)
        {
            _settingsReturnState = returnState;
            SetState(GameFlowState.Settings);
        }

        private void OnSettingsBackRequested()
        {
            PlayerPrefs.Save();
            SetState(_settingsReturnState);
        }

        private void OnResumeRequested()
        {
            SetState(GameFlowState.Playing);
        }

        private void OnMainMenuRequested()
        {
            SaveActiveSession();
            ClearActiveSession();
            SetState(GameFlowState.MainMenu);
        }

        private void OnSensitivityChanged(float value)
        {
            _lookSensitivity = Mathf.Max(0.0001f, value);
            PlayerPrefs.SetFloat(SensitivityPrefKey, _lookSensitivity);
            ApplySettings();
        }

        private void OnVolumeChanged(float value)
        {
            _masterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumePrefKey, _masterVolume);
            ApplySettings();
        }

        private void ApplySettings()
        {
            AudioListener.volume = _masterVolume;
            if (_lookController != null)
            {
                _lookController.LookSensitivity = _lookSensitivity;
            }
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
